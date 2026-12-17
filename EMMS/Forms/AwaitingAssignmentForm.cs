namespace EMMS
{
    public partial class AwaitingAssignmentForm : Form
    {
        private readonly RequestService requestService;
        private readonly UserService userService;

        public AwaitingAssignmentForm(RequestService requests, UserService users)
        {
            InitializeComponent();
            requestService = requests;
            userService = users;

            requestBrowser.DetailsProvider = requestId =>
                RequestFormatter.Describe(requestService.GetById(requestId), userService);
            requestBrowser.HideColumns(
                nameof(RequestRow.Position),
                nameof(RequestRow.Requester),
                nameof(RequestRow.Technician),
                nameof(RequestRow.Created));
            requestBrowser.EmptyMessage = "No approved requests are waiting for a technician.";

            LoadRequests();
        }

        private void LoadRequests()
        {
            requestBrowser.ShowRows(requestService.GetApproved());
        }

        private void btnAssign_Click(object? sender, EventArgs e)
        {
            RequestRow? row = requestBrowser.RequireSelection();
            if (row == null)
                return;

            using (AssignTechnicianForm assignForm = new AssignTechnicianForm(requestService, userService, row.Id))
            {
                assignForm.ShowDialog(this);
            }

            LoadRequests();
        }

        private void btnRefresh_Click(object? sender, EventArgs e) => LoadRequests();

        private void btnClose_Click(object? sender, EventArgs e) => Close();
    }
}
