using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD
{
    public class SlateTabControl : TabControl
    {
        private Color _backColor = Color.FromArgb(15, 23, 42);            // #0F172A الخلفية الرئيسية
        private Color _pageBackColor = Color.FromArgb(15, 23, 42);        // #0F172A خلفية الصفحات
        private Color _activeTabBackColor = Color.FromArgb(15, 23, 42);   // خلفية التبويب النشط
        private Color _inactiveTabBackColor = Color.FromArgb(22, 32, 52); // خلفية التبويب غير النشط
        private Color _hoverTabBackColor = Color.FromArgb(30, 41, 59);    // #1E293B لون الهوفر
        private Color _accentColor = Color.FromArgb(56, 189, 248);        // #38BDF8 الأزرق السماوي
        private Color _inactiveBorderColor = Color.FromArgb(51, 65, 85);  // #334155 حدود خافتة
        private Color _inactiveTextColor = Color.FromArgb(148, 163, 184); // #94A3B8 نص غير نشط
        private Color _disabledTextColor = Color.FromArgb(71, 85, 105);   // #475569 نص تبويب معطل

        private int _hoveredIndex = -1;

        public SlateTabControl()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            this.Padding = new Point(16, 8);
        }

        [Category("Slate Theme")]
        public Color ControlBackColor
        {
            get => _backColor;
            set { _backColor = value; Invalidate(); }
        }

        [Category("Slate Theme")]
        public Color PageBackColor
        {
            get => _pageBackColor;
            set { _pageBackColor = value; ApplyTabPagesTheme(); Invalidate(); }
        }

        [Category("Slate Theme")]
        public Color AccentColor
        {
            get => _accentColor;
            set { _accentColor = value; Invalidate(); }
        }

        [Category("Slate Theme")]
        public Color InactiveTabBackColor
        {
            get => _inactiveTabBackColor;
            set { _inactiveTabBackColor = value; Invalidate(); }
        }

        [Category("Slate Theme")]
        public Color HoverTabBackColor
        {
            get => _hoverTabBackColor;
            set { _hoverTabBackColor = value; Invalidate(); }
        }
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.Style |= 0x02000000; // WS_CLIPCHILDREN لمنع الرسم فوق الأدوات الداخلية
                return cp;
            }
        }
        private void ApplyTabPagesTheme()
        {
            foreach (TabPage page in this.TabPages)
            {
                page.UseVisualStyleBackColor = false;
                page.BackColor = _pageBackColor;
                page.ForeColor = Color.White;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ApplyTabPagesTheme();
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            if (e.Control is TabPage page)
            {
                page.UseVisualStyleBackColor = false;
                page.BackColor = _pageBackColor;
                page.ForeColor = Color.White;
            }
        }

        // منع فتح التبويب إذا كان Enabled = false (مفيد لتبويب LoginInfo)
        protected override void OnSelecting(TabControlCancelEventArgs e)
        {
            if (e.TabPage != null && !e.TabPage.Enabled)
            {
                e.Cancel = true;
                return;
            }
            base.OnSelecting(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int newHover = -1;

            for (int i = 0; i < this.TabCount; i++)
            {
                if (GetTabRect(i).Contains(e.Location))
                {
                    newHover = i;
                    break;
                }
            }

            if (newHover != _hoveredIndex)
            {
                _hoveredIndex = newHover;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoveredIndex != -1)
            {
                _hoveredIndex = -1;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // 1. رسم الخلفية مع استثناء مساحة الصفحة الداخلية حتى لا تغطي اليوزر كنترول
            if (this.TabCount > 0)
                g.SetClip(this.DisplayRectangle, System.Drawing.Drawing2D.CombineMode.Exclude);

            using (SolidBrush bgBrush = new SolidBrush(_backColor))
            {
                g.FillRectangle(bgBrush, this.ClientRectangle);
            }

            g.ResetClip();

            // في حال لم تُضف صفحات بعد في وضع التصميم
            if (this.TabCount == 0)
            {
                using (Pen borderPen = new Pen(_accentColor, 1))
                {
                    g.DrawRectangle(borderPen, 0, 0, this.Width - 1, this.Height - 1);
                }
                return;
            }

            // 2. رسم الإطار السماوي حول محتوى الصفحات
            Rectangle pageRect = this.DisplayRectangle;
            Rectangle borderRect = new Rectangle(
                pageRect.X - 1,
                pageRect.Y - 1,
                pageRect.Width + 1,
                pageRect.Height + 1);

            using (Pen accentPen = new Pen(_accentColor, 1))
            {
                g.DrawRectangle(accentPen, borderRect);
            }

            // 3. رسم التبويبات غير النشطة أولاً
            for (int i = 0; i < this.TabCount; i++)
            {
                if (i == this.SelectedIndex) continue;
                DrawTabHeader(g, i, borderRect, isSelected: false);
            }

            // 4. رسم التبويب النشط أخيراً ليظهر فوق الحدود بشكل نظيف ومتصل بالصفحة
            if (this.SelectedIndex >= 0 && this.SelectedIndex < this.TabCount)
            {
                DrawTabHeader(g, this.SelectedIndex, borderRect, isSelected: true);
            }
        }

        private void DrawTabHeader(Graphics g, int index, Rectangle borderRect, bool isSelected)
        {
            Rectangle tabRect = GetTabRect(index);
            if (tabRect.Width <= 0 || tabRect.Height <= 0)
                return;

            TabPage page = this.TabPages[index];
            bool isEnabled = page.Enabled;
            bool isHovered = (index == _hoveredIndex) && isEnabled;

            // محاذاة أول تبويب مع الإطار السماوي بدقة
            int left = (index == 0) ? borderRect.Left : tabRect.X;
            int width = tabRect.Right - left;
            int top = tabRect.Y;
            int bottom = borderRect.Top;
            int height = Math.Max(1, bottom - top);

            Rectangle drawRect = new Rectangle(left, top, width, height);

            if (isSelected)
            {
                FontStyle style = this.Font.FontFamily.IsStyleAvailable(FontStyle.Bold)
             ? FontStyle.Bold
             : this.Font.Style;

                using (Font activeFont = new Font(this.Font, style))
                {
                    TextRenderer.DrawText(
                        g,
                        page.Text,
                        activeFont,
                        drawRect,
                        _accentColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
                // دمج التبويب النشط مع الصفحة بإخفاء الخط السفلي
                using (SolidBrush activeBrush = new SolidBrush(_activeTabBackColor))
                {
                    g.FillRectangle(activeBrush, left + 1, top, width - 1, height + 2);
                }

                // شريط أزرق سماوي علوي بارز
                using (SolidBrush accentBrush = new SolidBrush(_accentColor))
                {
                    g.FillRectangle(accentBrush, left, top, width + 1, 3);
                }

                // حدود جانبية زرقاء سماوية متصلة بالإطار الرئيسي
                using (Pen accentPen = new Pen(_accentColor, 1))
                {
                    g.DrawLine(accentPen, left, top, left, bottom);
                    g.DrawLine(accentPen, left + width, top, left + width, bottom);
                }

                using (Font boldFont = new Font(this.Font, FontStyle.Bold))
                {
                    TextRenderer.DrawText(
                        g,
                        page.Text,
                        boldFont,
                        drawRect,
                        _accentColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
            }
            else
            {
                Color fillColor = !isEnabled
                    ? Color.FromArgb(18, 27, 46)
                    : (isHovered ? _hoverTabBackColor : _inactiveTabBackColor);

                Color textColor = !isEnabled
                    ? _disabledTextColor
                    : (isHovered ? Color.White : _inactiveTextColor);

                using (SolidBrush tabBrush = new SolidBrush(fillColor))
                {
                    g.FillRectangle(tabBrush, left + 1, top + 1, width - 1, height - 1);
                }

                using (Pen mutedPen = new Pen(_inactiveBorderColor, 1))
                {
                    g.DrawLine(mutedPen, left, top, left + width, top);
                    g.DrawLine(mutedPen, left, top, left, bottom - 1);
                    g.DrawLine(mutedPen, left + width, top, left + width, bottom - 1);
                }

                TextRenderer.DrawText(
                    g,
                    page.Text,
                    this.Font,
                    drawRect,
                    textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
        }
    }
}