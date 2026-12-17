#nullable disable

namespace EMMS
{
    partial class ManageUsersForm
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
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlGridCard = new RoundedPanel();
            colFullName = new DataGridViewTextBoxColumn();
            colUsername = new DataGridViewTextBoxColumn();
            colRole = new DataGridViewTextBoxColumn();
            colSpecialty = new DataGridViewTextBoxColumn();
            colActiveTasks = new DataGridViewTextBoxColumn();
            dgvUsers = new DataGridView();
            pnlAddCard = new RoundedPanel();
            lblAddHeading = new Label();
            lblFullName = new Label();
            txtFullName = new RoundedTextBox();
            lblUsername = new Label();
            txtUsername = new RoundedTextBox();
            lblPassword = new Label();
            txtPassword = new RoundedTextBox();
            lblRole = new Label();
            cboRole = new RoundedComboBox();
            lblSpecialty = new Label();
            cboSpecialty = new RoundedComboBox();
            btnAddUser = new RoundedButton();
            btnDeleteUser = new RoundedButton();
            btnClose = new RoundedButton();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            pnlAddCard.SuspendLayout();
            pnlGridCard.SuspendLayout();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = AppFonts.PageTitle;
            lblTitle.ForeColor = AppColors.Navy;
            lblTitle.Location = new Point(24, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Manage Users";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = AppFonts.Body;
            lblSubtitle.ForeColor = AppColors.Gray;
            lblSubtitle.Location = new Point(24, 62);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Add or delete administrator and technician accounts";
            //
            // pnlGridCard
            //
            pnlGridCard.BackColor = Color.White;
            pnlGridCard.Location = new Point(24, 92);
            pnlGridCard.Name = "pnlGridCard";
            pnlGridCard.Size = new Size(740, 500);
            pnlGridCard.Padding = new Padding(8);
            pnlGridCard.Controls.Add(dgvUsers);
            //
            // colFullName
            //
            colFullName.DataPropertyName = "FullName";
            colFullName.FillWeight = 100F;
            colFullName.HeaderText = "Name";
            colFullName.Name = "colFullName";
            //
            // colUsername
            //
            colUsername.DataPropertyName = "Username";
            colUsername.FillWeight = 80F;
            colUsername.HeaderText = "Username";
            colUsername.Name = "colUsername";
            //
            // colRole
            //
            colRole.DataPropertyName = "RoleText";
            colRole.FillWeight = 75F;
            colRole.HeaderText = "Role";
            colRole.Name = "colRole";
            //
            // colSpecialty
            //
            colSpecialty.DataPropertyName = "Specialty";
            colSpecialty.FillWeight = 90F;
            colSpecialty.HeaderText = "Specialty";
            colSpecialty.Name = "colSpecialty";
            //
            // colActiveTasks
            //
            colActiveTasks.DataPropertyName = "ActiveTasks";
            colActiveTasks.FillWeight = 55F;
            colActiveTasks.HeaderText = "Active tasks";
            colActiveTasks.Name = "colActiveTasks";
            //
            // dgvUsers
            //
            dgvUsers.Columns.AddRange(new DataGridViewColumn[] { colFullName, colUsername, colRole, colSpecialty, colActiveTasks });
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.Name = "dgvUsers";
            UiStyles.StyleGrid(dgvUsers);
            //
            // pnlAddCard
            //
            pnlAddCard.BackColor = Color.White;
            pnlAddCard.Location = new Point(784, 92);
            pnlAddCard.Name = "pnlAddCard";
            pnlAddCard.Size = new Size(392, 500);
            pnlAddCard.Controls.Add(lblAddHeading);
            pnlAddCard.Controls.Add(lblFullName);
            pnlAddCard.Controls.Add(txtFullName);
            pnlAddCard.Controls.Add(lblUsername);
            pnlAddCard.Controls.Add(txtUsername);
            pnlAddCard.Controls.Add(lblPassword);
            pnlAddCard.Controls.Add(txtPassword);
            pnlAddCard.Controls.Add(lblRole);
            pnlAddCard.Controls.Add(cboRole);
            pnlAddCard.Controls.Add(lblSpecialty);
            pnlAddCard.Controls.Add(cboSpecialty);
            pnlAddCard.Controls.Add(btnAddUser);
            //
            // lblAddHeading
            //
            lblAddHeading.AutoSize = true;
            lblAddHeading.Font = AppFonts.Heading;
            lblAddHeading.ForeColor = AppColors.Navy;
            lblAddHeading.Location = new Point(20, 16);
            lblAddHeading.Name = "lblAddHeading";
            lblAddHeading.Text = "Add an account";
            //
            // lblFullName
            //
            lblFullName.AutoSize = true;
            lblFullName.Font = AppFonts.BodyBold;
            lblFullName.ForeColor = AppColors.Navy;
            lblFullName.Location = new Point(20, 60);
            lblFullName.Name = "lblFullName";
            lblFullName.Text = "Full name";
            //
            // txtFullName
            //
            txtFullName.Location = new Point(20, 82);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(352, 40);
            txtFullName.MaxLength = AccountRules.MaxFullNameLength;
            //
            // lblUsername
            //
            lblUsername.AutoSize = true;
            lblUsername.Font = AppFonts.BodyBold;
            lblUsername.ForeColor = AppColors.Navy;
            lblUsername.Location = new Point(20, 134);
            lblUsername.Name = "lblUsername";
            lblUsername.Text = "Username";
            //
            // txtUsername
            //
            txtUsername.Location = new Point(20, 156);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(352, 40);
            txtUsername.MaxLength = AccountRules.MaxUsernameLength;
            //
            // lblPassword
            //
            lblPassword.AutoSize = true;
            lblPassword.Font = AppFonts.BodyBold;
            lblPassword.ForeColor = AppColors.Navy;
            lblPassword.Location = new Point(20, 208);
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Password";
            //
            // txtPassword
            //
            txtPassword.Location = new Point(20, 230);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(352, 40);
            txtPassword.MaxLength = AccountRules.MaxPasswordLength;
            txtPassword.UseSystemPasswordChar = true;
            //
            // lblRole
            //
            lblRole.AutoSize = true;
            lblRole.Font = AppFonts.BodyBold;
            lblRole.ForeColor = AppColors.Navy;
            lblRole.Location = new Point(20, 282);
            lblRole.Name = "lblRole";
            lblRole.Text = "Role";
            //
            // cboRole
            //
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Location = new Point(20, 304);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(352, 40);
            cboRole.SelectedIndexChanged += cboRole_SelectedIndexChanged;
            //
            // lblSpecialty
            //
            lblSpecialty.AutoSize = true;
            lblSpecialty.Font = AppFonts.BodyBold;
            lblSpecialty.ForeColor = AppColors.Navy;
            lblSpecialty.Location = new Point(20, 356);
            lblSpecialty.Name = "lblSpecialty";
            lblSpecialty.Text = "Specialty";
            //
            // cboSpecialty
            //
            cboSpecialty.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSpecialty.Location = new Point(20, 378);
            cboSpecialty.Name = "cboSpecialty";
            cboSpecialty.Size = new Size(352, 40);
            //
            // btnAddUser
            //
            btnAddUser.Location = new Point(20, 438);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(352, 48);
            btnAddUser.Text = "Add Account";
            btnAddUser.Click += btnAddUser_Click;
            UiStyles.StyleSuccessButton(btnAddUser);
            //
            // btnDeleteUser
            //
            btnDeleteUser.Location = new Point(24, 608);
            btnDeleteUser.Name = "btnDeleteUser";
            btnDeleteUser.Size = new Size(230, 42);
            btnDeleteUser.Text = "Delete Selected Account";
            btnDeleteUser.Click += btnDeleteUser_Click;
            UiStyles.StylePrimaryButton(btnDeleteUser);
            //
            // btnClose
            //
            btnClose.Location = new Point(1036, 608);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(140, 42);
            btnClose.Text = "Close";
            btnClose.Click += btnClose_Click;
            UiStyles.StyleSecondaryButton(btnClose);
            //
            // ManageUsersForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = AppColors.Background;
            CancelButton = btnClose;
            ClientSize = new Size(1200, 660);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(pnlGridCard);
            Controls.Add(pnlAddCard);
            Controls.Add(btnDeleteUser);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ManageUsersForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Manage Users";
            pnlAddCard.ResumeLayout(false);
            pnlAddCard.PerformLayout();
            pnlGridCard.ResumeLayout(false);
            pnlGridCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private RoundedPanel pnlGridCard;
        private DataGridViewTextBoxColumn colFullName;
        private DataGridViewTextBoxColumn colUsername;
        private DataGridViewTextBoxColumn colRole;
        private DataGridViewTextBoxColumn colSpecialty;
        private DataGridViewTextBoxColumn colActiveTasks;
        private DataGridView dgvUsers;
        private RoundedPanel pnlAddCard;
        private Label lblAddHeading;
        private Label lblFullName;
        private RoundedTextBox txtFullName;
        private Label lblUsername;
        private RoundedTextBox txtUsername;
        private Label lblPassword;
        private RoundedTextBox txtPassword;
        private Label lblRole;
        private RoundedComboBox cboRole;
        private Label lblSpecialty;
        private RoundedComboBox cboSpecialty;
        private RoundedButton btnAddUser;
        private RoundedButton btnDeleteUser;
        private RoundedButton btnClose;
    }
}
