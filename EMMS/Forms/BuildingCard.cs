namespace EMMS
{
    public class BuildingCard : RoundedPanel
    {
        /// <summary>
        /// The fixed height of a building card. The card never grows or shrinks,
        /// so the numbers and their captions are never cut off.
        /// </summary>
        public const int PreferredHeight = 150;

        private const int ContentLeft = 18;
        private const int ContentTop = 14;
        private const int ColumnGap = 10;
        private const int BadgeWidth = 104;
        private const int ValueTop = 52;
        private const int ValueHeight = 34;
        private const int TitleValueGap = 16;
        private const int CaptionGap = 4;
        private const int CaptionHeight = 20;

        private readonly Label buildingName;
        private readonly Label? emergencyBadge;
        private readonly Label[] statisticValues = new Label[3];
        private readonly Label[] statisticCaptions = new Label[3];

        public event EventHandler? Clicked;

        public BuildingCard(BuildingSummary summary)
        {
            BackColor = Color.White;
            CornerRadius = 16;
            Cursor = Cursors.Hand;
            Margin = new Padding(0, 0, 16, 12);
            MinimumSize = new Size(240, PreferredHeight);
            Size = new Size(316, PreferredHeight);

            buildingName = AddName(summary.Building);
            emergencyBadge = AddEmergencyBadge(summary.Emergencies);
            AddStatistic(summary.Pending, "Pending", AppColors.Warning, 0);
            AddStatistic(summary.InProgress, "In progress", AppColors.Navy, 1);
            AddStatistic(summary.Completed, "Completed", AppColors.Success, 2);

            SizeChanged += (sender, e) => LayoutContents();
            LayoutContents();

            Click += RaiseClicked;
            foreach (Control child in Controls)
            {
                child.Cursor = Cursors.Hand;
                child.Click += RaiseClicked;
            }
        }

        private Label AddName(string building)
        {
            Label label = new Label
            {
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = AppColors.Navy,
                Location = new Point(ContentLeft, ContentTop),
                Size = new Size(180, 26),
                Text = building,
                TextAlign = ContentAlignment.MiddleLeft
            };
            Controls.Add(label);
            return label;
        }

        private Label? AddEmergencyBadge(int emergencies)
        {
            if (emergencies == 0)
                return null;

            Label label = new Label
            {
                AutoSize = false,
                Font = AppFonts.BodyBold,
                ForeColor = AppColors.Danger,
                Location = new Point(196, ContentTop),
                Size = new Size(BadgeWidth, 26),
                Text = $"{emergencies} emergency",
                TextAlign = ContentAlignment.MiddleRight
            };
            Controls.Add(label);
            return label;
        }

        private void AddStatistic(int value, string caption, Color color, int column)
        {
            Label valueLabel = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = color,
                Location = new Point(ContentLeft + column * 100, ValueTop),
                Size = new Size(92, ValueHeight),
                Text = value.ToString(),
                TextAlign = ContentAlignment.MiddleLeft
            };
            statisticValues[column] = valueLabel;
            Controls.Add(valueLabel);

            Label captionLabel = new Label
            {
                AutoEllipsis = true,
                AutoSize = false,
                Font = AppFonts.Body,
                ForeColor = AppColors.Gray,
                Location = new Point(ContentLeft + column * 100, ValueTop + ValueHeight + CaptionGap),
                Size = new Size(92, CaptionHeight),
                Text = caption,
                TextAlign = ContentAlignment.MiddleLeft
            };
            statisticCaptions[column] = captionLabel;
            Controls.Add(captionLabel);
        }

        private void LayoutContents()
        {
            int contentWidth = Math.Max(0, ClientSize.Width - ContentLeft * 2);
            int columnWidth = Math.Max(0, (contentWidth - ColumnGap * (statisticValues.Length - 1)) / statisticValues.Length);
            int titleHeight = buildingName.Font.Height + 2;
            int valueHeight = statisticValues[0].Font.Height + 2;
            int captionHeight = statisticCaptions[0].Font.Height + 2;
            int contentHeight = titleHeight + valueHeight + captionHeight + TitleValueGap + CaptionGap;
            int remainingHeight = Math.Max(0, ClientSize.Height - contentHeight);
            int titleTop = Math.Min(ContentTop, remainingHeight / 2);
            int titleValueGap = Math.Min(TitleValueGap, remainingHeight - titleTop);
            int valueTop = titleTop + titleHeight + titleValueGap;
            int captionTop = valueTop + valueHeight + CaptionGap;
            int nameWidth = emergencyBadge == null
                ? contentWidth
                : Math.Max(0, contentWidth - BadgeWidth - 8);

            buildingName.Location = new Point(ContentLeft, titleTop);
            buildingName.Size = new Size(nameWidth, titleHeight);

            if (emergencyBadge != null)
            {
                emergencyBadge.Location = new Point(ClientSize.Width - ContentLeft - BadgeWidth, titleTop);
                emergencyBadge.Height = titleHeight;
            }

            for (int column = 0; column < statisticValues.Length; column++)
            {
                int left = ContentLeft + column * (columnWidth + ColumnGap);
                statisticValues[column].Location = new Point(left, valueTop);
                statisticValues[column].Size = new Size(columnWidth, valueHeight);
                statisticCaptions[column].Location = new Point(left, captionTop);
                statisticCaptions[column].Size = new Size(columnWidth, captionHeight);
            }
        }

        private void RaiseClicked(object? sender, EventArgs e)
        {
            Clicked?.Invoke(this, EventArgs.Empty);
        }
    }
}
