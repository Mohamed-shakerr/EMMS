#nullable disable

namespace EMMS
{
    partial class InitialAdminSetupForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlForm = new RoundedPanel();
            lblFullName = new Label();
            txtFullName = new RoundedTextBox();
            lblUsername = new Label();
            txtUsername = new RoundedTextBox();
            lblPassword = new Label();
            txtPassword = new RoundedTextBox();
            lblConfirmPassword = new Label();
            txtConfirmPassword = new RoundedTextBox();
            btnCreate = new RoundedButton();
            btnCancel = new RoundedButton();
            pnlForm.SuspendLayout();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = AppFonts.PageTitle;
            lblTitle.ForeColor = AppColors.Navy;
            lblTitle.Location = new Point(32, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Create Administrator";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = AppFonts.Body;
            lblSubtitle.ForeColor = AppColors.Gray;
            lblSubtitle.Location = new Point(34, 68);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Set up the first staff account for this installation.";
            //
            // pnlForm
            //
            pnlForm.BackColor = Color.White;
            pnlForm.Location = new Point(32, 104);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(496, 310);
            pnlForm.Controls.Add(lblFullName);
            pnlForm.Controls.Add(txtFullName);
            pnlForm.Controls.Add(lblUsername);
            pnlForm.Controls.Add(txtUsername);
            pnlForm.Controls.Add(lblPassword);
            pnlForm.Controls.Add(txtPassword);
            pnlForm.Controls.Add(lblConfirmPassword);
            pnlForm.Controls.Add(txtConfirmPassword);
            //
            // lblFullName
            //
            lblFullName.AutoSize = true;
            lblFullName.Font = AppFonts.BodyBold;
            lblFullName.ForeColor = AppColors.Navy;
            lblFullName.Location = new Point(20, 12);
            lblFullName.Name = "lblFullName";
            lblFullName.Text = "Full name";
            //
            // txtFullName
            //
            txtFullName.Location = new Point(20, 34);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(456, 38);
            txtFullName.MaxLength = AccountRules.MaxFullNameLength;
            //
            // lblUsername
            //
            lblUsername.AutoSize = true;
            lblUsername.Font = AppFonts.BodyBold;
            lblUsername.ForeColor = AppColors.Navy;
            lblUsername.Location = new Point(20, 82);
            lblUsername.Name = "lblUsername";
            lblUsername.Text = "Username";
            //
            // txtUsername
            //
            txtUsername.Location = new Point(20, 104);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(456, 38);
            txtUsername.MaxLength = AccountRules.MaxUsernameLength;
            //
            // lblPassword
            //
            lblPassword.AutoSize = true;
            lblPassword.Font = AppFonts.BodyBold;
            lblPassword.ForeColor = AppColors.Navy;
            lblPassword.Location = new Point(20, 152);
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Password (12 characters minimum)";
            //
            // txtPassword
            //
            txtPassword.Location = new Point(20, 174);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(456, 38);
            txtPassword.MaxLength = AccountRules.MaxPasswordLength;
            txtPassword.UseSystemPasswordChar = true;
            //
            // lblConfirmPassword
            //
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = AppFonts.BodyBold;
            lblConfirmPassword.ForeColor = AppColors.Navy;
            lblConfirmPassword.Location = new Point(20, 222);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Text = "Confirm password";
            //
            // txtConfirmPassword
            //
            txtConfirmPassword.Location = new Point(20, 244);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(456, 38);
            txtConfirmPassword.MaxLength = AccountRules.MaxPasswordLength;
            txtConfirmPassword.UseSystemPasswordChar = true;
            //
            // btnCreate
            //
            btnCreate.Location = new Point(32, 438);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(220, 44);
            btnCreate.Text = "Create Account";
            btnCreate.Click += btnCreate_Click;
            UiStyles.StylePrimaryButton(btnCreate);
            //
            // btnCancel
            //
            btnCancel.Location = new Point(268, 438);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(140, 44);
            btnCancel.Text = "Cancel";
            btnCancel.Click += btnCancel_Click;
            UiStyles.StyleSecondaryButton(btnCancel);
            //
            // InitialAdminSetupForm
            //
            AcceptButton = btnCreate;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = AppColors.Background;
            CancelButton = btnCancel;
            ClientSize = new Size(560, 510);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(pnlForm);
            Controls.Add(btnCreate);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "InitialAdminSetupForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Administrator Setup";
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblSubtitle;
        private RoundedPanel pnlForm;
        private Label lblFullName;
        private RoundedTextBox txtFullName;
        private Label lblUsername;
        private RoundedTextBox txtUsername;
        private Label lblPassword;
        private RoundedTextBox txtPassword;
        private Label lblConfirmPassword;
        private RoundedTextBox txtConfirmPassword;
        private RoundedButton btnCreate;
        private RoundedButton btnCancel;
    }
}
