using System.Drawing.Drawing2D;

namespace EMMS
{
    internal static class RoundedGraphics
    {
        public static GraphicsPath CreatePath(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));

            if (diameter <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            Rectangle arc = new Rectangle(bounds.Location, new Size(diameter, diameter));
            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static Color GetBackdropColor(Control? control)
        {
            Control? current = control;
            while (current != null)
            {
                if (current.BackColor.A == 255)
                    return current.BackColor;

                current = current.Parent;
            }
            return AppColors.Background;
        }

        public static void FillRounded(Control control, Graphics graphics, int radius, Color fill)
        {
            Rectangle bounds = new Rectangle(0, 0, control.Width - 1, control.Height - 1);
            graphics.Clear(GetBackdropColor(control.Parent));
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = CreatePath(bounds, radius))
            using (SolidBrush brush = new SolidBrush(fill))
            {
                graphics.FillPath(brush, path);
            }
        }
    }
}
