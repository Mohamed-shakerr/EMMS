namespace EMMS
{
    /// <summary>
    /// The first screen. Anyone can report a problem or follow their requests without logging in.
    /// Only administrators and technicians type a username and password.
    /// The form closes with <see cref="DialogResult.OK"/> when a login worked.
    /// </summary>
    public partial class LoginForm : Form
    {
        private readonly AppServices services;
        private readonly Control[] welcomeControls;
        private readonly Point[] welcomePositions;
        private readonly Control[] staffControls;
        private readonly Point[] staffPositions;
        private bool staffLoginMode;

        public LoginForm(AppServices appServices)
        {
            InitializeComponent();
            services = appServices;
            welcomeControls = new Control[]
            {
                lblLoginTitle, lblLoginSubtitle, btnReportProblem, btnTrackRequests, pnlDivider, btnStaffLogin
            };
            welcomePositions = welcomeControls.Select(control => control.Location).ToArray();
            staffControls = new Control[] { lblStaffHeading, pnlLoginForm, btnBack };
            staffPositions = staffControls.Select(control => control.Location).ToArray();
            pnlMain.Resize += pnlMain_Resize;

            if (!services.Users.GetAllUsers().Any(user => user.Role == Role.Admin))
                btnStaffLogin.Text = "Create Administrator Account";

            LayoutMainContent();
            ShowLogo();
        }

        private void pnlMain_Resize(object? sender, EventArgs e) => LayoutMainContent();

        private void LayoutMainContent()
        {
            Control[] controls = staffLoginMode ? staffControls : welcomeControls;
            Point[] positions = staffLoginMode ? staffPositions : welcomePositions;
            int top = positions.Min(position => position.Y);
            int bottom = positions
                .Select((position, index) => position.Y + controls[index].Height)
                .Max();
            int offset = (pnlMain.ClientSize.Height - (bottom - top)) / 2 - top;

            for (int index = 0; index < controls.Length; index++)
            {
                controls[index].Location = new Point(
                    positions[index].X,
                    positions[index].Y + offset);
            }
        }

        private void ShowLogo()
        {
            Image? logo = BrandLogo.TryLoad();
            if (logo == null)
                return;

            picLogo.Image = logo;
            pnlLogo.Visible = true;
        }

        private void btnReportProblem_Click(object? sender, EventArgs e)
        {
            using (NewRequestForm form = new NewRequestForm(services.Requests, services.Categories, services.Buildings))
            {
                form.ShowDialog(this);
            }
        }

        private void btnTrackRequests_Click(object? sender, EventArgs e)
        {
            using (TrackRequestsForm form = new TrackRequestsForm(services.Requests, services.Users))
            {
                form.ShowDialog(this);
            }
        }

        private void btnStaffLogin_Click(object? sender, EventArgs e)
        {
            if (!services.Users.GetAllUsers().Any(user => user.Role == Role.Admin))
            {
                using (InitialAdminSetupForm setup = new InitialAdminSetupForm(services))
                {
                    if (setup.ShowDialog(this) == DialogResult.OK)
                        DialogResult = DialogResult.OK;
                }
                return;
            }

            staffLoginMode = true;
            foreach (Control control in welcomeControls)
                control.Visible = false;

            foreach (Control control in staffControls)
                control.Visible = true;

            LayoutMainContent();
            AcceptButton = btnLogin;
            txtUsername.Focus();
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();

            foreach (Control control in staffControls)
                control.Visible = false;

            foreach (Control control in welcomeControls)
                control.Visible = true;

            staffLoginMode = false;
            LayoutMainContent();
            AcceptButton = null;
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            if (!HasRequiredInput())
                return;

            Result result = services.Auth.Login(txtUsername.Text, txtPassword.Text);
            if (!result.Ok)
            {
                MessageDialog.ShowError(this, result.Message, "Authentication Failed");
                txtPassword.Clear();
                txtUsername.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
        }

        private bool HasRequiredInput()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageDialog.ShowWarning(this, "Please enter your username.");
                txtUsername.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageDialog.ShowWarning(this, "Please enter your password.");
                txtPassword.Focus();
                return false;
            }

            return true;
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void txtUsername_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            txtPassword.Focus();
            e.SuppressKeyPress = true;
        }
    }
}
