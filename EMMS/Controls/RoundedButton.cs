using System.ComponentModel;

namespace EMMS
{
    public class RoundedButton : Button
    {
        private const float HoverDarkness = 0.1F;
        private const float PressedDarkness = 0.2F;

        private int cornerRadius = 10;
        private bool isHovered;
        private bool isPressed;

        public RoundedButton()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            Cursor = Cursors.Hand;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
        }

        [DefaultValue(10)]
        public int CornerRadius
        {
            get => cornerRadius;
            set
            {
                cornerRadius = value;
                Invalidate();
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color HoverColor { get; set; } = Color.Empty;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color PressedColor { get; set; } = Color.Empty;

        protected override void OnMouseEnter(EventArgs e)
        {
            isHovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            isHovered = false;
            isPressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            isPressed = true;
            Invalidate();
            base.OnMouseDown(mevent);
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            isPressed = false;
            Invalidate();
            base.OnMouseUp(mevent);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            RoundedGraphics.FillRounded(this, e.Graphics, cornerRadius, GetCurrentFillColor());

            Rectangle textBounds = new Rectangle(Padding.Left, 0, Width - Padding.Horizontal, Height);
            Color textColor = Enabled ? ForeColor : AppColors.Gray;
            TextRenderer.DrawText(e.Graphics, Text, Font, textBounds, textColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis |
                (TextAlign == ContentAlignment.MiddleLeft ? TextFormatFlags.Left : TextFormatFlags.HorizontalCenter));
        }

        private Color GetCurrentFillColor()
        {
            if (!Enabled)
                return AppColors.Disabled;

            if (isPressed)
                return PressedColor.IsEmpty ? ControlPaint.Dark(BackColor, PressedDarkness) : PressedColor;

            if (isHovered)
                return HoverColor.IsEmpty ? ControlPaint.Dark(BackColor, HoverDarkness) : HoverColor;

            return BackColor;
        }

    }
}
