namespace EMMS
{
    /// <summary>
    /// The administrator sees every account (administrators and technicians), adds new ones and deletes old ones.
    /// </summary>
    public partial class ManageUsersForm : Form
    {
        private const string AdministratorText = "Administrator";
        private const string TechnicianText = "Technician";

        private readonly UserService userService;
        private readonly RequestService requestService;

        public ManageUsersForm(UserService users, RequestService requests, CategoryService categories)
        {
            InitializeComponent();
            userService = users;
            requestService = requests;

            cboRole.Items.Add(TechnicianText);
            cboRole.Items.Add(AdministratorText);
            cboRole.SelectedIndex = 0;

            cboSpecialty.Items.AddRange(categories.GetAll().ToArray());
            cboSpecialty.SelectedIndex = cboSpecialty.Items.Count > 0 ? 0 : -1;

            LoadUsers();
        }

        private Role SelectedRole => cboRole.Text == AdministratorText ? Role.Admin : Role.Technician;

        private void LoadUsers()
        {
            dgvUsers.DataSource = userService.GetAllUsers()
                .Select(user => new UserRow
                {
                    Id = user.Id,
                    Role = user.Role,
                    FullName = user.FullName,
                    Username = user.Username,
                    RoleText = user.Role == Role.Admin ? AdministratorText : TechnicianText,
                    Specialty = user.Specialty,
                    ActiveTasks = user.Role == Role.Technician ? requestService.GetActiveTaskCount(user.Id) : 0
                })
                .ToList();
        }

        private void cboRole_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Only technicians have a specialty.
            bool isTechnician = SelectedRole == Role.Technician;
            lblSpecialty.Visible = isTechnician;
            cboSpecialty.Visible = isTechnician;
        }

        private void btnAddUser_Click(object? sender, EventArgs e)
        {
            Result result = userService.AddUser(
                txtFullName.Text, txtUsername.Text, txtPassword.Text, SelectedRole, cboSpecialty.Text);

            if (!result.Ok)
            {
                MessageDialog.ShowWarning(this, result.Message, "Account Not Added");
                return;
            }

            MessageDialog.ShowInfo(this, result.Message, "Account Added");
            ClearInputs();
            LoadUsers();
        }

        private void btnDeleteUser_Click(object? sender, EventArgs e)
        {
            UserRow? row = dgvUsers.CurrentRow?.DataBoundItem as UserRow;
            if (row == null)
            {
                MessageDialog.ShowWarning(this, "Please select an account first.");
                return;
            }

            if (!MessageDialog.Confirm(this, $"Delete the account of {row.FullName} ({row.Username})?\n\nThis cannot be undone.", "Confirm Delete"))
                return;

            Result result = userService.DeleteUser(row.Id, Session.CurrentUser.Id, row.ActiveTasks > 0);
            MessageDialog.ShowResult(this, result);

            if (!result.Ok)
                return;

            requestService.RemoveTechnician(row.Id);
            LoadUsers();
        }

        private void ClearInputs()
        {
            txtFullName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtFullName.Focus();
        }

        private void btnClose_Click(object? sender, EventArgs e) => Close();
    }
}
