using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DVLD
{
    public class SlateCheckBox : Control
    {
        private const int BoxSize = 18;
        private const int Gap = 10;

        private readonly Color boxBorder = Color.FromArgb(100, 116, 139);
        private readonly Color accent = Color.FromArgb(56, 189, 248);
        private readonly Color boxFill = Color.FromArgb(30, 41, 59);

        private bool isChecked = false;
        private bool isHovered = false;

        public event EventHandler CheckedChanged;

        public SlateCheckBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.Selectable, true);

            BackColor = Color.FromArgb(15, 23, 42);
            ForeColor = Color.FromArgb(226, 232, 240);
            Font = new Font("Alexandria", 12F, FontStyle.Bold);
            Size = new Size(220, 32);
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        public bool Checked
        {
            get { return isChecked; }
            set
            {
                if (isChecked == value) return;
                isChecked = value;
                Invalidate();
                if (CheckedChanged != null) CheckedChanged(this, EventArgs.Empty);
            }
        }

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            if (Parent != null && BackColor != Parent.BackColor)
            {
                BackColor = Parent.BackColor;
                Invalidate();
            }
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Focus();
            Checked = !Checked;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Space)
            {
                Checked = !Checked;
                e.Handled = true;
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            isHovered = false;
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (BackColor != Color.Transparent)
                g.Clear(BackColor);

            int boxTop = (Height - BoxSize) / 2;
            Rectangle box = new Rectangle(1, boxTop, BoxSize, BoxSize);

            using (SolidBrush fill = new SolidBrush(boxFill))
                g.FillRectangle(fill, box);

            Color borderColor = isHovered || Focused ? accent : boxBorder;
            using (Pen pen = new Pen(borderColor, 2))
                g.DrawRectangle(pen, box);

            if (isChecked)
            {
                using (Pen tick = new Pen(accent, 2.5f))
                {
                    tick.StartCap = LineCap.Round;
                    tick.EndCap = LineCap.Round;
                    Point p1 = new Point(box.Left + 4, box.Top + BoxSize / 2);
                    Point p2 = new Point(box.Left + 7, box.Top + BoxSize - 5);
                    Point p3 = new Point(box.Right - 4, box.Top + 4);
                    g.DrawLines(tick, new Point[] { p1, p2, p3 });
                }
            }

            Rectangle textRect = new Rectangle(BoxSize + Gap + 2, 0, Width - BoxSize - Gap - 4, Height);
            TextRenderer.DrawText(g, Text, Font, textRect, ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }
    }
}
