namespace EMMS
{
    /// <summary>
    /// Lets a person follow the requests they reported, without logging in.
    /// The requests are found with the university id or phone number typed when reporting.
    /// </summary>
    public partial class TrackRequestsForm : Form
    {
        private const string EnterContactMessage = "Enter your university ID or phone number, then press Search.";
        private const string NothingFoundMessage = "No requests were found for this ID or phone number.";

        private readonly RequestService requestService;

        public TrackRequestsForm(RequestService requests, UserService users)
        {
            InitializeComponent();
            requestService = requests;

            requestBrowser.DetailsProvider = requestId =>
                RequestFormatter.Describe(requestService.GetById(requestId), users);
            requestBrowser.HideColumns(nameof(RequestRow.Requester), nameof(RequestRow.Position));

            ShowRows(new List<RequestRow>(), EnterContactMessage);
        }

        private void ShowRows(List<RequestRow> rows, string emptyMessage)
        {
            requestBrowser.EmptyMessage = emptyMessage;
            requestBrowser.ShowRows(rows);
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtContact.Text))
            {
                MessageDialog.ShowWarning(this, "Please enter your university ID or phone number.");
                txtContact.Focus();
                return;
            }

            ShowRows(requestService.GetForRequester(txtContact.Text), NothingFoundMessage);
        }

        private void btnClose_Click(object? sender, EventArgs e) => Close();
    }
}
