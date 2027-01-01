using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DVLD
{
    public class SlateEyeButton : Control
    {
        private bool isHovered = false;
        private bool isRevealed = false;

        private readonly Color normalColor = Color.FromArgb(100, 116, 139);
        private readonly Color accent = Color.FromArgb(56, 189, 248);

        public event EventHandler RevealedChanged;

        public SlateEyeButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            BackColor = Color.FromArgb(30, 41, 59);
            Size = new Size(36, 36);
            Cursor = Cursors.Hand;
            TabStop = false;
        }

        public bool Revealed
        {
            get { return isRevealed; }
            set
            {
                if (isRevealed == value) return;
                isRevealed = value;
                Invalidate();
                if (RevealedChanged != null) RevealedChanged(this, EventArgs.Empty);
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
            Revealed = !Revealed;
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

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (BackColor != Color.Transparent)
                g.Clear(BackColor);

            Color c = isHovered ? accent : normalColor;

            int cx = Width / 2;
            int cy = Height / 2;
            int w = 24;
            int h = 13;

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddBezier(cx - w / 2, cy, cx - w / 4, cy - h, cx + w / 4, cy - h, cx + w / 2, cy);
                path.AddBezier(cx + w / 2, cy, cx + w / 4, cy + h, cx - w / 4, cy + h, cx - w / 2, cy);
                path.CloseFigure();

                using (Pen pen = new Pen(c, 2))
                    g.DrawPath(pen, path);
            }

            using (SolidBrush brush = new SolidBrush(c))
                g.FillEllipse(brush, cx - 4, cy - 4, 8, 8);

            if (isRevealed)
            {
                using (Pen slash = new Pen(c, 2))
                {
                    slash.StartCap = LineCap.Round;
                    slash.EndCap = LineCap.Round;
                    g.DrawLine(slash, cx - 12, cy + 10, cx + 12, cy - 10);
                }
            }
        }
    }
}
