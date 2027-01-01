using System;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD
{
    public class SlateLabel : Label
    {
        private bool underline = false;
        private Color underlineColor = Color.FromArgb(56, 189, 248);
        private int underlineThickness = 3;

        public SlateLabel()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);

            BackColor = Color.Transparent;
            ForeColor = Color.FromArgb(56, 189, 248);
            Font = new Font("Alexandria", 28F, FontStyle.Bold);
            AutoSize = true;
            TextAlign = ContentAlignment.MiddleLeft;
            UseMnemonic = false;
        }

        public bool Underline
        {
            get { return underline; }
            set { underline = value; Invalidate(); }
        }

        public Color UnderlineColor
        {
            get { return underlineColor; }
            set { underlineColor = value; Invalidate(); }
        }

        public int UnderlineThickness
        {
            get { return underlineThickness; }
            set { underlineThickness = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (underline)
            {
                using (SolidBrush b = new SolidBrush(underlineColor))
                {
                    e.Graphics.FillRectangle(b, 0, Height - underlineThickness, Width, underlineThickness);
                }
            }
        }
    }
}
