using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DVLD
{
    public class SlateProgressBar : Control
    {
        private int minimum = 0;
        private int maximum = 100;
        private int current = 0;
        private int cornerRadius = 6;

        private Color progressColor = Color.FromArgb(56, 189, 248);
        private Color trackColor = Color.FromArgb(30, 41, 59);
        private Color trackBorder = Color.FromArgb(51, 65, 85);

        public SlateProgressBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            BackColor = Color.FromArgb(15, 23, 42);
            Size = new Size(600, 14);
        }

        public int Minimum
        {
            get { return minimum; }
            set { minimum = value; if (current < minimum) current = minimum; Invalidate(); }
        }

        public int Maximum
        {
            get { return maximum; }
            set { maximum = value; if (current > maximum) current = maximum; Invalidate(); }
        }

        public int Value
        {
            get { return current; }
            set
            {
                int v = value;
                if (v < minimum) v = minimum;
                if (v > maximum) v = maximum;
                if (v == current) return;
                current = v;
                Invalidate();
            }
        }

        public Color ProgressColor
        {
            get { return progressColor; }
            set { progressColor = value; Invalidate(); }
        }

        public Color TrackColor
        {
            get { return trackColor; }
            set { trackColor = value; Invalidate(); }
        }

        public Color TrackBorderColor
        {
            get { return trackBorder; }
            set { trackBorder = value; Invalidate(); }
        }

        public int CornerRadius
        {
            get { return cornerRadius; }
            set { cornerRadius = value; Invalidate(); }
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

        private static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            if (radius <= 0)
            {
                path.AddRectangle(r);
                path.CloseFigure();
                return path;
            }

            int d = radius * 2;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;

            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (BackColor != Color.Transparent)
                g.Clear(BackColor);

            Rectangle track = new Rectangle(0, 0, Width - 1, Height - 1);

            using (GraphicsPath path = RoundRect(track, cornerRadius))
            {
                using (SolidBrush b = new SolidBrush(trackColor))
                    g.FillPath(b, path);

                using (Pen p = new Pen(trackBorder, 1))
                    g.DrawPath(p, path);
            }

            int range = maximum - minimum;
            if (range <= 0) return;

            double ratio = (double)(current - minimum) / range;
            if (ratio <= 0) return;
            if (ratio > 1) ratio = 1;

            int w = (int)Math.Round(Width * ratio);
            if (w < cornerRadius * 2) w = cornerRadius * 2;
            if (w > Width) w = Width;

            Rectangle fill = new Rectangle(0, 0, w - 1, Height - 1);

            using (GraphicsPath path = RoundRect(fill, cornerRadius))
            using (SolidBrush b = new SolidBrush(progressColor))
                g.FillPath(b, path);
        }
    }
}
