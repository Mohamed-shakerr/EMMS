namespace EMMS
{
    public static class UiStyles
    {
        private const int ButtonCornerRadius = 10;
        private const int NavCornerRadius = 12;
        private const int NavButtonHeight = 54;
        private const int GridHeaderHeight = 38;
        private const int GridRowHeight = 34;

        public static void StylePrimaryButton(RoundedButton button)
        {
            StyleButton(button, AppColors.Crimson, AppFonts.ButtonPrimary);
        }

        public static void StyleSecondaryButton(RoundedButton button)
        {
            StyleButton(button, AppColors.Gray, AppFonts.ButtonSecondary);
        }

        public static void StyleNavyButton(RoundedButton button)
        {
            StyleButton(button, AppColors.Navy, AppFonts.ButtonSecondary);
        }

        public static void StyleSuccessButton(RoundedButton button)
        {
            StyleButton(button, AppColors.Success, AppFonts.ButtonPrimary);
        }

        public static void StyleNavButton(RoundedButton button)
        {
            button.BackColor = AppColors.Navy;
            button.CornerRadius = NavCornerRadius;
            button.Font = AppFonts.Nav;
            button.ForeColor = Color.White;
            button.HoverColor = AppColors.NavHover;
            button.Margin = new Padding(0, 0, 0, 6);
            button.Padding = new Padding(18, 0, 0, 0);
            button.PressedColor = AppColors.NavPressed;
            button.Size = new Size(252, NavButtonHeight);
            button.TextAlign = ContentAlignment.MiddleLeft;
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoGenerateColumns = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = AppColors.Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersHeight = GridHeaderHeight;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = Color.FromArgb(235, 237, 240);
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = GridRowHeight;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = AppColors.Navy,
                ForeColor = Color.White,
                Font = AppFonts.BodyBold,
                SelectionBackColor = AppColors.Navy,
                SelectionForeColor = Color.White,
                Padding = new Padding(6, 0, 6, 0)
            };
            grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = AppColors.Surface,
                ForeColor = AppColors.Navy,
                Font = AppFonts.Body,
                SelectionBackColor = AppColors.Selection,
                SelectionForeColor = AppColors.Navy,
                Padding = new Padding(6, 0, 6, 0)
            };
            grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = AppColors.RowAlternate
            };
        }

        private static void StyleButton(RoundedButton button, Color backColor, Font font)
        {
            button.BackColor = backColor;
            button.CornerRadius = ButtonCornerRadius;
            button.Font = font;
            button.ForeColor = Color.White;
        }
    }
}
