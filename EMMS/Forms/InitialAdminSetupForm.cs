namespace EMMS
{
    public partial class InitialAdminSetupForm : Form
    {
        private readonly AppServices services;

        public InitialAdminSetupForm(AppServices appServices)
        {
            InitializeComponent();
            services = appServices;
        }

        private void btnCreate_Click(object? sender, EventArgs e)
        {
            if (txtPassword.Text.Length < 12)
            {
                MessageDialog.ShowWarning(this, "Use a password with at least 12 characters.");
                txtPassword.Focus();
                return;
            }

            if (!string.Equals(txtPassword.Text, txtConfirmPassword.Text, StringComparison.Ordinal))
            {
                MessageDialog.ShowWarning(this, "The passwords do not match.");
                txtConfirmPassword.Clear();
                txtConfirmPassword.Focus();
                return;
            }

            Result result = services.Users.AddInitialAdmin(txtFullName.Text, txtUsername.Text, txtPassword.Text);
            if (!result.Ok)
            {
                MessageDialog.ShowWarning(this, result.Message, "Administrator Setup");
                return;
            }

            Result login = services.Auth.Login(txtUsername.Text, txtPassword.Text);
            if (!login.Ok)
            {
                MessageDialog.ShowError(
                    this,
                    "The administrator was created, but automatic sign-in failed. Return to the staff login screen and sign in.",
                    "Administrator Setup");
                return;
            }

            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
