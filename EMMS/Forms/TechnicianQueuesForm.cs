namespace EMMS
{
    /// <summary>
    /// Shows the task queue of every technician (administrator view, read only).
    /// </summary>
    public partial class TechnicianQueuesForm : Form
    {
        private readonly RequestService requestService;

        public TechnicianQueuesForm(RequestService requests, UserService users)
        {
            InitializeComponent();
            requestService = requests;

            requestBrowser.DetailsProvider = requestId =>
                RequestFormatter.Describe(requestService.GetById(requestId), users);
            requestBrowser.HideColumns(
                nameof(RequestRow.Requester),
                nameof(RequestRow.Created));
            requestBrowser.EmptyMessage = "No tasks are currently assigned to technicians.";

            LoadQueues();
        }

        private void LoadQueues()
        {
            requestBrowser.ShowRows(requestService.GetAllTechnicianQueues());
        }

        private void btnRefresh_Click(object? sender, EventArgs e) => LoadQueues();

        private void btnClose_Click(object? sender, EventArgs e) => Close();
    }
}
