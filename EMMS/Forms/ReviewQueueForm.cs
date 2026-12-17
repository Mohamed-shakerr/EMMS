namespace EMMS
{
    /// <summary>
    /// The administrator reviews pending requests, most urgent first, and approves or rejects them.
    /// </summary>
    public partial class ReviewQueueForm : Form
    {
        private readonly RequestService requestService;

        public ReviewQueueForm(RequestService requests, UserService users)
        {
            InitializeComponent();
            requestService = requests;

            requestBrowser.DetailsProvider = requestId =>
                RequestFormatter.Describe(requestService.GetById(requestId), users);
            requestBrowser.HideColumns(
                nameof(RequestRow.Requester),
                nameof(RequestRow.Technician),
                nameof(RequestRow.Created));
            requestBrowser.EmptyMessage = "No pending requests.\nNew requests will appear here, most urgent first.";

            LoadRequests();
        }

        private void LoadRequests()
        {
            requestBrowser.ShowRows(requestService.GetPendingReview());

            MaintenanceRequest? next = requestService.PeekNextPending();
            lblNextRequest.Text = next == null
                ? "No pending requests."
                : $"Next to review: #{next.Id} | {next.Priority} | {next.Building} {next.Room} | {next.Category} | {next.Title}";
        }

        private void btnApprove_Click(object? sender, EventArgs e)
        {
            RequestRow? row = requestBrowser.RequireSelection();
            if (row == null)
                return;

            if (!MessageDialog.Confirm(this, $"Approve request #{row.Id} \"{row.Title}\"?"))
                return;

            FinishAction(requestService.Approve(row.Id, txtNote.Text));
        }

        private void btnReject_Click(object? sender, EventArgs e)
        {
            RequestRow? row = requestBrowser.RequireSelection();
            if (row == null)
                return;

            if (string.IsNullOrWhiteSpace(txtNote.Text))
            {
                MessageDialog.ShowWarning(this, "Please write the reason for the rejection in the note box.");
                txtNote.Focus();
                return;
            }

            if (!MessageDialog.Confirm(this, $"Reject request #{row.Id} \"{row.Title}\"?"))
                return;

            FinishAction(requestService.Reject(row.Id, txtNote.Text));
        }

        private void FinishAction(Result result)
        {
            MessageDialog.ShowResult(this, result);
            if (result.Ok)
                txtNote.Clear();

            LoadRequests();
        }

        private void btnRefresh_Click(object? sender, EventArgs e) => LoadRequests();

        private void btnClose_Click(object? sender, EventArgs e) => Close();
    }
}
