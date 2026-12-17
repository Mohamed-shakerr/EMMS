namespace EMMS
{
    public partial class AssignTechnicianForm : Form
    {
        private readonly RequestService requestService;
        private readonly int requestId;

        public AssignTechnicianForm(RequestService requests, UserService users, int id)
        {
            InitializeComponent();
            requestService = requests;
            requestId = id;

            ShowRequestSummary();
            LoadTechnicians(users);
        }

        private void ShowRequestSummary()
        {
            MaintenanceRequest? request = requestService.GetById(requestId);
            if (request == null)
                return;

            lblSubtitle.Text = $"Request #{request.Id} - {request.Title}\n" +
                               $"{request.Building} - {request.Room} | {request.Category} | {request.Priority}";
        }

        private void LoadTechnicians(UserService users)
        {
            foreach (User technician in users.GetTechnicians())
            {
                int activeTasks = requestService.GetActiveTaskCount(technician.Id);
                cboTechnician.Items.Add(new TechnicianItem(
                    technician.Id,
                    $"{technician.FullName} ({technician.Specialty}) - {activeTasks} active task(s)"));
            }

            if (cboTechnician.Items.Count > 0)
                cboTechnician.SelectedIndex = 0;
        }

        private void btnAssign_Click(object? sender, EventArgs e)
        {
            if (cboTechnician.SelectedItem is not TechnicianItem technician)
            {
                MessageDialog.ShowWarning(this, "Please choose a technician.");
                return;
            }

            Result result = requestService.Assign(requestId, technician.Id);
            MessageDialog.ShowResult(this, result);

            if (result.Ok)
                DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object? sender, EventArgs e) => DialogResult = DialogResult.Cancel;

        private class TechnicianItem
        {
            private readonly string text;

            public TechnicianItem(int id, string text)
            {
                Id = id;
                this.text = text;
            }

            public int Id { get; }

            public override string ToString()
            {
                return text;
            }
        }
    }
}
