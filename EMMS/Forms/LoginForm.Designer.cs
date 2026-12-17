#nullable disable

namespace EMMS
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlSidebarHost = new Panel();
            pnlSidebar = new RoundedPanel();
            pnlLogo = new RoundedPanel();
            picLogo = new PictureBox();
            lblAppTitle = new Label();
            lblAppSubtitle = new Label();
            lblUniversity = new Label();
            lblAppYear = new Label();
            pnlMain = new Panel();
            lblLoginTitle = new Label();
            lblLoginSubtitle = new Label();
            btnReportProblem = new RoundedButton();
            btnTrackRequests = new RoundedButton();
            pnlDivider = new Panel();
            btnStaffLogin = new RoundedButton();
            lblStaffHeading = new Label();
            pnlLoginForm = new Panel();
            lblUsernameLabel = new Label();
            txtUsername = new RoundedTextBox();
            lblPasswordLabel = new Label();
            txtPassword = new RoundedTextBox();
            chkShowPassword = new CheckBox();
            btnLogin = new RoundedButton();
            btnBack = new RoundedButton();
            pnlSidebarHost.SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlMain.SuspendLayout();
            pnlLoginForm.SuspendLayout();
            SuspendLayout();
            //
            // pnlSidebarHost
            //
            pnlSidebarHost.BackColor = Color.White;
            pnlSidebarHost.Controls.Add(pnlSidebar);
            pnlSidebarHost.Dock = DockStyle.Left;
            pnlSidebarHost.Name = "pnlSidebarHost";
            pnlSidebarHost.Padding = new Padding(16);
            pnlSidebarHost.Size = new Size(420, 600);
            //
            // pnlSidebar
            //
            pnlSidebar.BackColor = AppColors.Crimson;
            pnlSidebar.Controls.Add(pnlLogo);
            pnlSidebar.Controls.Add(lblAppYear);
            pnlSidebar.Controls.Add(lblUniversity);
            pnlSidebar.Controls.Add(lblAppSubtitle);
            pnlSidebar.Controls.Add(lblAppTitle);
            pnlSidebar.CornerRadius = 26;
            pnlSidebar.Dock = DockStyle.Fill;
            pnlSidebar.Name = "pnlSidebar";
            //
            // pnlLogo
            //
            pnlLogo.BackColor = Color.White;
            pnlLogo.Controls.Add(picLogo);
            pnlLogo.Location = new Point(32, 40);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Padding = new Padding(12);
            pnlLogo.Size = new Size(324, 100);
            pnlLogo.Visible = false;
            //
            // picLogo
            //
            picLogo.Dock = DockStyle.Fill;
            picLogo.Name = "picLogo";
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabStop = false;
            //
            // lblAppTitle
            //
            lblAppTitle.AutoSize = true;
            lblAppTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblAppTitle.ForeColor = Color.White;
            lblAppTitle.Location = new Point(28, 190);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Text = "NMU EMMS";
            //
            // lblAppSubtitle
            //
            lblAppSubtitle.AutoSize = true;
            lblAppSubtitle.Font = new Font("Segoe UI", 13F);
            lblAppSubtitle.ForeColor = AppColors.LoginSubtitle;
            lblAppSubtitle.Location = new Point(32, 255);
            lblAppSubtitle.Name = "lblAppSubtitle";
            lblAppSubtitle.Text = "Emergency Maintenance\nManagement System";
            //
            // lblUniversity
            //
            lblUniversity.AutoSize = true;
            lblUniversity.Font = AppFonts.Input;
            lblUniversity.ForeColor = AppColors.LoginSubtitle;
            lblUniversity.Location = new Point(32, 325);
            lblUniversity.Name = "lblUniversity";
            lblUniversity.Text = "New Mansoura University";
            //
            // lblAppYear
            //
            lblAppYear.AutoSize = true;
            lblAppYear.Font = AppFonts.Body;
            lblAppYear.ForeColor = AppColors.LoginFootnote;
            lblAppYear.Location = new Point(32, 520);
            lblAppYear.Name = "lblAppYear";
            lblAppYear.Text = "\u00A9 2026";
            //
            // pnlMain
            //
            pnlMain.BackColor = Color.White;
            pnlMain.Controls.Add(pnlLoginForm);
            pnlMain.Controls.Add(lblStaffHeading);
            pnlMain.Controls.Add(btnBack);
            pnlMain.Controls.Add(btnStaffLogin);
            pnlMain.Controls.Add(pnlDivider);
            pnlMain.Controls.Add(btnTrackRequests);
            pnlMain.Controls.Add(btnReportProblem);
            pnlMain.Controls.Add(lblLoginSubtitle);
            pnlMain.Controls.Add(lblLoginTitle);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Name = "pnlMain";
            //
            // lblLoginTitle
            //
            lblLoginTitle.AutoSize = true;
            lblLoginTitle.Font = AppFonts.LoginTitle;
            lblLoginTitle.ForeColor = AppColors.Navy;
            lblLoginTitle.Location = new Point(56, 28);
            lblLoginTitle.Name = "lblLoginTitle";
            lblLoginTitle.Text = "Welcome";
            //
            // lblLoginSubtitle
            //
            lblLoginSubtitle.AutoSize = true;
            lblLoginSubtitle.Font = AppFonts.Input;
            lblLoginSubtitle.ForeColor = AppColors.Gray;
            lblLoginSubtitle.Location = new Point(56, 96);
            lblLoginSubtitle.Name = "lblLoginSubtitle";
            lblLoginSubtitle.Text = "Report a maintenance problem. No account is needed.";
            //
            // btnReportProblem
            //
            btnReportProblem.Location = new Point(60, 140);
            btnReportProblem.Name = "btnReportProblem";
            btnReportProblem.Size = new Size(440, 52);
            btnReportProblem.Text = "Report a Problem";
            btnReportProblem.Click += btnReportProblem_Click;
            UiStyles.StylePrimaryButton(btnReportProblem);
            btnReportProblem.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            //
            // btnTrackRequests
            //
            btnTrackRequests.Location = new Point(60, 202);
            btnTrackRequests.Name = "btnTrackRequests";
            btnTrackRequests.Size = new Size(440, 46);
            btnTrackRequests.Text = "Track My Requests";
            btnTrackRequests.Click += btnTrackRequests_Click;
            UiStyles.StyleNavyButton(btnTrackRequests);
            //
            // pnlDivider
            //
            pnlDivider.BackColor = Color.FromArgb(232, 234, 237);
            pnlDivider.Location = new Point(60, 270);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(440, 1);
            //
            // btnStaffLogin
            //
            btnStaffLogin.Location = new Point(60, 284);
            btnStaffLogin.Name = "btnStaffLogin";
            btnStaffLogin.Size = new Size(440, 46);
            btnStaffLogin.Text = "Staff Login";
            btnStaffLogin.Click += btnStaffLogin_Click;
            UiStyles.StyleSecondaryButton(btnStaffLogin);
            //
            // lblStaffHeading
            //
            lblStaffHeading.AutoSize = true;
            lblStaffHeading.Font = AppFonts.Heading;
            lblStaffHeading.ForeColor = AppColors.Navy;
            lblStaffHeading.Location = new Point(60, 284);
            lblStaffHeading.Name = "lblStaffHeading";
            lblStaffHeading.Text = "Administrators and technicians";
            lblStaffHeading.Visible = false;
            //
            // pnlLoginForm
            //
            pnlLoginForm.BackColor = Color.White;
            pnlLoginForm.Controls.Add(btnLogin);
            pnlLoginForm.Controls.Add(chkShowPassword);
            pnlLoginForm.Controls.Add(txtPassword);
            pnlLoginForm.Controls.Add(lblPasswordLabel);
            pnlLoginForm.Controls.Add(txtUsername);
            pnlLoginForm.Controls.Add(lblUsernameLabel);
            pnlLoginForm.Location = new Point(60, 316);
            pnlLoginForm.Name = "pnlLoginForm";
            pnlLoginForm.Size = new Size(440, 250);
            pnlLoginForm.Visible = false;
            //
            // lblUsernameLabel
            //
            lblUsernameLabel.AutoSize = true;
            lblUsernameLabel.Font = AppFonts.BodyBold;
            lblUsernameLabel.ForeColor = AppColors.Navy;
            lblUsernameLabel.Location = new Point(0, 0);
            lblUsernameLabel.Name = "lblUsernameLabel";
            lblUsernameLabel.Text = "Username";
            //
            // txtUsername
            //
            txtUsername.Font = AppFonts.InputLarge;
            txtUsername.Location = new Point(0, 22);
            txtUsername.MaxLength = 50;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(440, 44);
            txtUsername.KeyDown += txtUsername_KeyDown;
            //
            // lblPasswordLabel
            //
            lblPasswordLabel.AutoSize = true;
            lblPasswordLabel.Font = AppFonts.BodyBold;
            lblPasswordLabel.ForeColor = AppColors.Navy;
            lblPasswordLabel.Location = new Point(0, 78);
            lblPasswordLabel.Name = "lblPasswordLabel";
            lblPasswordLabel.Text = "Password";
            //
            // txtPassword
            //
            txtPassword.Font = AppFonts.InputLarge;
            txtPassword.Location = new Point(0, 100);
            txtPassword.MaxLength = 100;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(440, 44);
            txtPassword.UseSystemPasswordChar = true;
            //
            // chkShowPassword
            //
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = AppFonts.Body;
            chkShowPassword.ForeColor = AppColors.Gray;
            chkShowPassword.Location = new Point(0, 154);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Text = "Show Password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            //
            // btnLogin
            //
            btnLogin.Location = new Point(0, 194);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(440, 48);
            btnLogin.Text = "Sign In";
            btnLogin.Click += btnLogin_Click;
            UiStyles.StyleNavyButton(btnLogin);
            btnLogin.Font = AppFonts.ButtonPrimary;
            //
            // btnBack
            //
            btnBack.Location = new Point(60, 570);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(120, 26);
            btnBack.Text = "Back";
            btnBack.Click += btnBack_Click;
            UiStyles.StyleSecondaryButton(btnBack);
            btnBack.Font = AppFonts.Small;
            btnBack.Visible = false;
            //
            // LoginForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1000, 600);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebarHost);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NMU EMMS";
            pnlSidebarHost.ResumeLayout(false);
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            pnlLoginForm.ResumeLayout(false);
            pnlLoginForm.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebarHost;
        private RoundedPanel pnlSidebar;
        private RoundedPanel pnlLogo;
        private PictureBox picLogo;
        private Label lblAppTitle;
        private Label lblAppSubtitle;
        private Label lblUniversity;
        private Label lblAppYear;
        private Panel pnlMain;
        private Label lblLoginTitle;
        private Label lblLoginSubtitle;
        private RoundedButton btnReportProblem;
        private RoundedButton btnTrackRequests;
        private Panel pnlDivider;
        private RoundedButton btnStaffLogin;
        private Label lblStaffHeading;
        private Panel pnlLoginForm;
        private Label lblUsernameLabel;
        private RoundedTextBox txtUsername;
        private Label lblPasswordLabel;
        private RoundedTextBox txtPassword;
        private CheckBox chkShowPassword;
        private RoundedButton btnLogin;
        private RoundedButton btnBack;
    }
}
