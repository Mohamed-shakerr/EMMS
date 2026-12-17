namespace EMMS
{
    /// <summary>
    /// The technician's task queue. Only the task at the front of the queue can be started or completed.
    /// </summary>
    public partial class TaskQueueForm : Form
    {
        private readonly RequestService requestService;
        private readonly int technicianId;

        public TaskQueueForm(RequestService requests, UserService users)
        {
            InitializeComponent();
            requestService = requests;
            technicianId = Session.CurrentUser.Id;

            requestBrowser.DetailsProvider = requestId =>
                RequestFormatter.Describe(requestService.GetById(requestId), users);
            requestBrowser.HideColumns(
                nameof(RequestRow.Requester),
                nameof(RequestRow.Technician),
                nameof(RequestRow.Created));
            requestBrowser.EmptyMessage = "Your task queue is empty.\nThe administrator will assign tasks to you.";

            LoadTasks();
        }

        private void LoadTasks()
        {
            requestBrowser.ShowRows(requestService.GetTechnicianTasks(technicianId));
            lblCurrentTask.Text = DescribeCurrentTask(requestService.GetCurrentTask(technicianId));
        }

        private static string DescribeCurrentTask(MaintenanceRequest? task)
        {
            if (task == null)
                return "Your task queue is empty.";

            string nextStep = task.Status == RequestStatus.Assigned
                ? "Press \"Start Task\" to begin."
                : "In progress. Press \"Complete Task\" when it is finished.";

            return $"Current task: #{task.Id} | {task.Priority} | {task.Building} {task.Room} | {task.Title}  -  {nextStep}";
        }

        private void btnStart_Click(object? sender, EventArgs e)
        {
            RequestRow? row = requestBrowser.RequireSelection();
            if (row == null)
                return;

            MessageDialog.ShowResult(this, requestService.StartTask(technicianId, row.Id));
            LoadTasks();
        }

        private void btnComplete_Click(object? sender, EventArgs e)
        {
            RequestRow? row = requestBrowser.RequireSelection();
            if (row == null)
                return;

            if (string.IsNullOrWhiteSpace(txtNote.Text))
            {
                MessageDialog.ShowWarning(this, "Please write a completion note first.");
                txtNote.Focus();
                return;
            }

            if (!MessageDialog.Confirm(this, $"Mark task #{row.Id} \"{row.Title}\" as completed?"))
                return;

            Result result = requestService.CompleteTask(technicianId, row.Id, txtNote.Text);
            MessageDialog.ShowResult(this, result);
            if (result.Ok)
                txtNote.Clear();

            LoadTasks();
        }

        private void btnRefresh_Click(object? sender, EventArgs e) => LoadTasks();

        private void btnClose_Click(object? sender, EventArgs e) => Close();
    }
}
