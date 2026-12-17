namespace EMMS
{
    public partial class BuildingDashboardControl : UserControl
    {
        private readonly Label[] statisticLabels;

        public event EventHandler<string>? BuildingSelected;

        public BuildingDashboardControl()
        {
            InitializeComponent();
            statisticLabels = new[] { lblStatistic1, lblStatistic2, lblStatistic3 };
            pnlStats.SizeChanged += (sender, e) => LayoutStatistics();
            LayoutStatistics();
        }

        public void ShowSummaries(IReadOnlyList<BuildingSummary> summaries, IReadOnlyList<HomeStatistic> overall)
        {
            ShowOverall(overall);
            ShowCards(summaries);
        }

        private void ShowOverall(IReadOnlyList<HomeStatistic> overall)
        {
            for (int index = 0; index < statisticLabels.Length; index++)
            {
                bool hasStatistic = index < overall.Count;
                statisticLabels[index].Text = hasStatistic ? overall[index].Text : string.Empty;

                if (hasStatistic)
                    statisticLabels[index].ForeColor = overall[index].Color;
            }

            LayoutStatistics();
        }

        private void LayoutStatistics()
        {
            const int horizontalPadding = 24;
            int columnWidth = Math.Max(0, pnlStats.ClientSize.Width - horizontalPadding * 2)
                / statisticLabels.Length;

            for (int index = 0; index < statisticLabels.Length; index++)
            {
                statisticLabels[index].Location = new Point(
                    horizontalPadding + index * columnWidth,
                    16);
            }
        }

        private void ShowCards(IReadOnlyList<BuildingSummary> summaries)
        {
            // Every row is as tall as a card plus its bottom margin, so all cards
            // keep the same height and their numbers and captions stay visible.
            int rowHeight = BuildingCard.PreferredHeight + 12;

            tlpBuildings.SuspendLayout();

            foreach (Control oldCard in tlpBuildings.Controls.Cast<Control>().ToList())
            {
                tlpBuildings.Controls.Remove(oldCard);
                oldCard.Dispose();
            }

            int rowCount = Math.Max(1, (summaries.Count + 2) / 3);
            tlpBuildings.RowCount = rowCount;
            tlpBuildings.RowStyles.Clear();

            for (int row = 0; row < rowCount; row++)
                tlpBuildings.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeight));

            for (int index = 0; index < summaries.Count; index++)
            {
                BuildingSummary summary = summaries[index];
                BuildingCard card = new BuildingCard(summary)
                {
                    Dock = DockStyle.Top,
                    Margin = new Padding(0, 0, 16, 12)
                };
                card.Clicked += (sender, e) => BuildingSelected?.Invoke(this, summary.Building);
                tlpBuildings.Controls.Add(card, index % 3, index / 3);
            }

            tlpBuildings.ResumeLayout(true);
        }
    }
}
