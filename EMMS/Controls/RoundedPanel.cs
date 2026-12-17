using System.ComponentModel;

namespace EMMS
{
    public class RoundedPanel : Panel
    {
        private int cornerRadius = 14;

        public RoundedPanel()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
        }

        [DefaultValue(14)]
        public int CornerRadius
        {
            get => cornerRadius;
            set
            {
                cornerRadius = value;
                Invalidate();
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            RoundedGraphics.FillRounded(this, e.Graphics, cornerRadius, BackColor);
            base.OnPaint(e);
        }
    }
}
