using System.ComponentModel;

namespace EMMS
{
    /// <summary>
    /// A table of requests with the details of the selected request next to it.
    /// Every list screen of the application uses this control.
    /// </summary>
    public partial class RequestBrowserControl : UserControl
    {
        private const string NoSelectionText = "Select a request from the list to see its details.";

        private readonly List<string> hiddenProperties = new List<string>();

        /// <summary>
        /// Gets or sets the function that returns the details text of a request id.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Func<int, string>? DetailsProvider { get; set; }

        /// <summary>
        /// Gets or sets the message shown when the table has no rows.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string EmptyMessage
        {
            get => lblEmptyMessage.Text;
            set => lblEmptyMessage.Text = value;
        }

        /// <summary>
        /// Gets the selected row, or null when nothing is selected.
        /// </summary>
        [Browsable(false)]
        public RequestRow? SelectedRow => dgvRequests.CurrentRow?.DataBoundItem as RequestRow;

        public RequestBrowserControl()
        {
            InitializeComponent();
            SizeChanged += (sender, e) => LayoutBrowser();
            LayoutBrowser();
            txtDetails.Text = NoSelectionText;
        }

        /// <summary>
        /// Hides the columns that show the given <see cref="RequestRow"/> properties.
        /// </summary>
        public void HideColumns(params string[] propertyNames)
        {
            hiddenProperties.AddRange(propertyNames);
        }

        /// <summary>
        /// Shows the given rows (or the empty message when there are none).
        /// </summary>
        public void ShowRows(List<RequestRow> rows)
        {
            dgvRequests.DataSource = rows;
            UpdateColumnVisibility(rows);

            bool isEmpty = rows.Count == 0;
            lblEmptyMessage.Visible = isEmpty;
            if (isEmpty)
                lblEmptyMessage.BringToFront();
            else
                dgvRequests.BringToFront();

            ShowSelectedDetails();
        }

        /// <summary>
        /// Returns the selected row. When nothing is selected it warns the user and returns null.
        /// </summary>
        public RequestRow? RequireSelection()
        {
            RequestRow? row = SelectedRow;
            if (row == null)
                MessageDialog.ShowWarning(FindForm(), "Please select a request first.");

            return row;
        }

        private void UpdateColumnVisibility(List<RequestRow> rows)
        {
            foreach (DataGridViewColumn column in dgvRequests.Columns)
                column.Visible = !hiddenProperties.Contains(column.DataPropertyName);

            // The queue position only makes sense when the rows come from a queue.
            colPosition.Visible = colPosition.Visible && rows.Any(row => row.Position > 0);
        }

        private void ShowSelectedDetails()
        {
            RequestRow? row = SelectedRow;
            if (row == null || DetailsProvider == null)
            {
                txtDetails.Text = NoSelectionText;
                return;
            }

            txtDetails.Text = DetailsProvider(row.Id);
        }

        private void LayoutBrowser()
        {
            const int gap = 16;
            int detailsWidth = Math.Max(280, (ClientSize.Width - gap) * 32 / 100);
            int gridWidth = Math.Max(0, ClientSize.Width - gap - detailsWidth);
            int detailsX = gridWidth + gap;

            pnlGrid.Location = Point.Empty;
            pnlGrid.Size = new Size(gridWidth, ClientSize.Height);
            lblDetailsHeading.Location = new Point(detailsX, 2);
            txtDetails.Location = new Point(detailsX, 34);
            txtDetails.Size = new Size(detailsWidth, Math.Max(0, ClientSize.Height - 34));
        }

        private void dgvRequests_SelectionChanged(object? sender, EventArgs e) => ShowSelectedDetails();

        private void dgvRequests_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null || e.CellStyle == null)
                return;

            string propertyName = dgvRequests.Columns[e.ColumnIndex].DataPropertyName;

            if (propertyName == nameof(RequestRow.Status) && e.Value is RequestStatus status)
                ColorText(e.CellStyle, AppColors.ForStatus(status));
            else if (propertyName == nameof(RequestRow.Priority) && e.Value is Priority priority)
                ColorText(e.CellStyle, AppColors.ForPriority(priority));
        }

        private static void ColorText(DataGridViewCellStyle style, Color color)
        {
            style.ForeColor = color;
            style.SelectionForeColor = color;
            style.Font = AppFonts.BodyBold;
        }
    }
}
