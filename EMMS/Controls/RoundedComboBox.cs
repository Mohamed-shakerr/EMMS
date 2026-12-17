using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace EMMS
{
    public class RoundedComboBox : UserControl
    {
        private const int BorderSize = 1;

        private readonly ComboBox comboBox = new ComboBox();
        private readonly Panel clipPanel = new Panel();
        private int cornerRadius = 10;

        public RoundedComboBox()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.Font = AppFonts.Input;
            comboBox.ForeColor = AppColors.Navy;
            comboBox.SelectedIndexChanged += (sender, e) => SelectedIndexChanged?.Invoke(this, e);

            clipPanel.Controls.Add(comboBox);
            Controls.Add(clipPanel);

            Padding = new Padding(12, 0, 8, 0);
            BackColor = AppColors.Field;
        }

        public event EventHandler? SelectedIndexChanged;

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
                comboBox.BackColor = value;
                clipPanel.BackColor = value;
            }
        }

        public override Font Font
        {
            get => comboBox.Font;
            set
            {
                comboBox.Font = value;
                PerformLayout();
            }
        }

        [AllowNull]
        public override string Text
        {
            get => comboBox.Text;
            set => comboBox.Text = value ?? string.Empty;
        }

        [Browsable(false)]
        public ComboBox.ObjectCollection Items => comboBox.Items;

        [Browsable(false)]
        public int SelectedIndex
        {
            get => comboBox.SelectedIndex;
            set => comboBox.SelectedIndex = value;
        }

        [Browsable(false)]
        public object? SelectedItem
        {
            get => comboBox.SelectedItem;
            set => comboBox.SelectedItem = value;
        }

        public ComboBoxStyle DropDownStyle
        {
            get => comboBox.DropDownStyle;
            set => comboBox.DropDownStyle = value;
        }

        public int MaxLength
        {
            get => comboBox.MaxLength;
            set => comboBox.MaxLength = value;
        }

        public AutoCompleteMode AutoCompleteMode
        {
            get => comboBox.AutoCompleteMode;
            set => comboBox.AutoCompleteMode = value;
        }

        public AutoCompleteSource AutoCompleteSource
        {
            get => comboBox.AutoCompleteSource;
            set => comboBox.AutoCompleteSource = value;
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);

            int clipHeight = Math.Max(1, comboBox.Height - BorderSize * 2);
            clipPanel.Bounds = new Rectangle(
                Padding.Left,
                (Height - clipHeight) / 2,
                Math.Max(1, Width - Padding.Horizontal),
                clipHeight);

            comboBox.Bounds = new Rectangle(-BorderSize, -BorderSize, clipPanel.Width + BorderSize * 2, comboBox.Height);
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
