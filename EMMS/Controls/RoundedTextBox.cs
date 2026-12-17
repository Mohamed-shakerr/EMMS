using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace EMMS
{
  
    public class RoundedTextBox : UserControl
    {
        private readonly TextBox textBox = new TextBox();
        private int cornerRadius = 10;

        public RoundedTextBox()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            textBox.BorderStyle = BorderStyle.None;
            textBox.Font = AppFonts.Input;
            textBox.ForeColor = AppColors.Navy;
            textBox.TextChanged += (sender, e) => OnTextChanged(e);
            Controls.Add(textBox);

            Padding = new Padding(14, 8, 14, 8);
            BackColor = AppColors.Field;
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

        public override Color BackColor
        {
            get => base.BackColor;
            set
            {
                base.BackColor = value;
                textBox.BackColor = value;
            }
        }

        public override Font Font
        {
            get => textBox.Font;
            set
            {
                textBox.Font = value;
                PerformLayout();
            }
        }

        [AllowNull]
        public override string Text
        {
            get => textBox.Text;
            set => textBox.Text = value ?? string.Empty;
        }

        public string PlaceholderText
        {
            get => textBox.PlaceholderText;
            set => textBox.PlaceholderText = value;
        }

        public int MaxLength
        {
            get => textBox.MaxLength;
            set => textBox.MaxLength = value;
        }

        public bool UseSystemPasswordChar
        {
            get => textBox.UseSystemPasswordChar;
            set => textBox.UseSystemPasswordChar = value;
        }

        public bool Multiline
        {
            get => textBox.Multiline;
            set
            {
                textBox.Multiline = value;
                PerformLayout();
            }
        }

        public bool ReadOnly
        {
            get => textBox.ReadOnly;
            set => textBox.ReadOnly = value;
        }

        public ScrollBars ScrollBars
        {
            get => textBox.ScrollBars;
            set => textBox.ScrollBars = value;
        }

        public new event KeyEventHandler? KeyDown
        {
            add => textBox.KeyDown += value;
            remove => textBox.KeyDown -= value;
        }

        public void Clear()
        {
            textBox.Clear();
        }

        public new bool Focus()
        {
            return textBox.Focus();
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);

            Rectangle inner = new Rectangle(Padding.Left, Padding.Top, Width - Padding.Horizontal, Height - Padding.Vertical);
            if (textBox.Multiline)
            {
                textBox.Bounds = inner;
                return;
            }

            textBox.Width = inner.Width;
            textBox.Location = new Point(inner.Left, (Height - textBox.Height) / 2);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            textBox.Focus();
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
