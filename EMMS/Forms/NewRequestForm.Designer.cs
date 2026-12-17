#nullable disable

namespace EMMS
{
    partial class NewRequestForm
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
            pnlForm = new RoundedPanel();
            lblFullName = new Label();
            txtFullName = new RoundedTextBox();
            lblRequesterType = new Label();
            cboRequesterType = new RoundedComboBox();
            lblContact = new Label();
            txtContact = new RoundedTextBox();
            lblRequestTitle = new Label();
            txtRequestTitle = new RoundedTextBox();
            lblDescription = new Label();
            txtDescription = new RoundedTextBox();
            lblCategory = new Label();
            cboCategory = new RoundedComboBox();
            lblPriority = new Label();
            cboPriority = new RoundedComboBox();
            lblBuilding = new Label();
            cboBuilding = new RoundedComboBox();
            lblRoom = new Label();
            txtRoom = new RoundedTextBox();
            btnSubmit = new RoundedButton();
            btnClear = new RoundedButton();
            btnClose = new RoundedButton();
            pnlForm.SuspendLayout();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = AppFonts.PageTitle;
            lblTitle.ForeColor = AppColors.Navy;
            lblTitle.Location = new Point(40, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Report a Problem";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = AppFonts.Body;
            lblSubtitle.ForeColor = AppColors.Gray;
            lblSubtitle.Location = new Point(40, 70);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "No account is needed. Tell us who you are and what is wrong.";
            //
            // pnlForm
            //
            pnlForm.BackColor = Color.White;
            pnlForm.Location = new Point(40, 105);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(500, 446);
            pnlForm.Controls.Add(lblFullName);
            pnlForm.Controls.Add(txtFullName);
            pnlForm.Controls.Add(lblRequesterType);
            pnlForm.Controls.Add(cboRequesterType);
            pnlForm.Controls.Add(lblContact);
            pnlForm.Controls.Add(txtContact);
            pnlForm.Controls.Add(lblRequestTitle);
            pnlForm.Controls.Add(txtRequestTitle);
            pnlForm.Controls.Add(lblDescription);
            pnlForm.Controls.Add(txtDescription);
            pnlForm.Controls.Add(lblCategory);
            pnlForm.Controls.Add(cboCategory);
            pnlForm.Controls.Add(lblPriority);
            pnlForm.Controls.Add(cboPriority);
            pnlForm.Controls.Add(lblBuilding);
            pnlForm.Controls.Add(cboBuilding);
            pnlForm.Controls.Add(lblRoom);
            pnlForm.Controls.Add(txtRoom);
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
            txtFullName.Location = new Point(20, 32);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(460, 36);
            txtFullName.MaxLength = RequestRules.MaxNameLength;
            //
            // lblRequesterType
            //
            lblRequesterType.AutoSize = true;
            lblRequesterType.Font = AppFonts.BodyBold;
            lblRequesterType.ForeColor = AppColors.Navy;
            lblRequesterType.Location = new Point(20, 78);
            lblRequesterType.Name = "lblRequesterType";
            lblRequesterType.Text = "I am a";
            //
            // cboRequesterType
            //
            cboRequesterType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRequesterType.Location = new Point(20, 98);
            cboRequesterType.Name = "cboRequesterType";
            cboRequesterType.Size = new Size(220, 36);
            //
            // lblContact
            //
            lblContact.AutoSize = true;
            lblContact.Font = AppFonts.BodyBold;
            lblContact.ForeColor = AppColors.Navy;
            lblContact.Location = new Point(260, 78);
            lblContact.Name = "lblContact";
            lblContact.Text = "University ID or phone";
            //
            // txtContact
            //
            txtContact.Location = new Point(260, 98);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(220, 36);
            txtContact.MaxLength = RequestRules.MaxContactLength;
            //
            // lblRequestTitle
            //
            lblRequestTitle.AutoSize = true;
            lblRequestTitle.Font = AppFonts.BodyBold;
            lblRequestTitle.ForeColor = AppColors.Navy;
            lblRequestTitle.Location = new Point(20, 144);
            lblRequestTitle.Name = "lblRequestTitle";
            lblRequestTitle.Text = "Problem title";
            //
            // txtRequestTitle
            //
            txtRequestTitle.Location = new Point(20, 164);
            txtRequestTitle.Name = "txtRequestTitle";
            txtRequestTitle.Size = new Size(460, 36);
            txtRequestTitle.MaxLength = RequestRules.MaxTitleLength;
            //
            // lblDescription
            //
            lblDescription.AutoSize = true;
            lblDescription.Font = AppFonts.BodyBold;
            lblDescription.ForeColor = AppColors.Navy;
            lblDescription.Location = new Point(20, 210);
            lblDescription.Name = "lblDescription";
            lblDescription.Text = "Description";
            //
            // txtDescription
            //
            txtDescription.Location = new Point(20, 230);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(460, 64);
            txtDescription.MaxLength = RequestRules.MaxDescriptionLength;
            txtDescription.Multiline = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;
            //
            // lblCategory
            //
            lblCategory.AutoSize = true;
            lblCategory.Font = AppFonts.BodyBold;
            lblCategory.ForeColor = AppColors.Navy;
            lblCategory.Location = new Point(20, 304);
            lblCategory.Name = "lblCategory";
            lblCategory.Text = "Category";
            //
            // cboCategory
            //
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Location = new Point(20, 324);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(220, 36);
            //
            // lblPriority
            //
            lblPriority.AutoSize = true;
            lblPriority.Font = AppFonts.BodyBold;
            lblPriority.ForeColor = AppColors.Navy;
            lblPriority.Location = new Point(260, 304);
            lblPriority.Name = "lblPriority";
            lblPriority.Text = "Priority";
            //
            // cboPriority
            //
            cboPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPriority.Location = new Point(260, 324);
            cboPriority.Name = "cboPriority";
            cboPriority.Size = new Size(220, 36);
            //
            // lblBuilding
            //
            lblBuilding.AutoSize = true;
            lblBuilding.Font = AppFonts.BodyBold;
            lblBuilding.ForeColor = AppColors.Navy;
            lblBuilding.Location = new Point(20, 370);
            lblBuilding.Name = "lblBuilding";
            lblBuilding.Text = "Building";
            //
            // cboBuilding
            //
            cboBuilding.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBuilding.Location = new Point(20, 390);
            cboBuilding.Name = "cboBuilding";
            cboBuilding.Size = new Size(220, 36);
            //
            // lblRoom
            //
            lblRoom.AutoSize = true;
            lblRoom.Font = AppFonts.BodyBold;
            lblRoom.ForeColor = AppColors.Navy;
            lblRoom.Location = new Point(260, 370);
            lblRoom.Name = "lblRoom";
            lblRoom.Text = "Room";
            //
            // txtRoom
            //
            txtRoom.Location = new Point(260, 390);
            txtRoom.Name = "txtRoom";
            txtRoom.Size = new Size(220, 36);
            txtRoom.MaxLength = RequestRules.MaxRoomLength;
            //
            // btnSubmit
            //
            btnSubmit.Location = new Point(40, 568);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(180, 44);
            btnSubmit.Text = "Submit Request";
            btnSubmit.Click += btnSubmit_Click;
            UiStyles.StylePrimaryButton(btnSubmit);
            //
            // btnClear
            //
            btnClear.Location = new Point(235, 568);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(145, 44);
            btnClear.Text = "Clear";
            btnClear.Click += btnClear_Click;
            UiStyles.StyleSecondaryButton(btnClear);
            //
            // btnClose
            //
            btnClose.Location = new Point(395, 568);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(145, 44);
            btnClose.Text = "Close";
            btnClose.Click += btnClose_Click;
            UiStyles.StyleSecondaryButton(btnClose);
            //
            // NewRequestForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = AppColors.Background;
            CancelButton = btnClose;
            ClientSize = new Size(580, 632);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(pnlForm);
            Controls.Add(btnSubmit);
            Controls.Add(btnClear);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "NewRequestForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Report a Problem";
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private RoundedPanel pnlForm;
        private Label lblFullName;
        private RoundedTextBox txtFullName;
        private Label lblRequesterType;
        private RoundedComboBox cboRequesterType;
        private Label lblContact;
        private RoundedTextBox txtContact;
        private Label lblRequestTitle;
        private RoundedTextBox txtRequestTitle;
        private Label lblDescription;
        private RoundedTextBox txtDescription;
        private Label lblCategory;
        private RoundedComboBox cboCategory;
        private Label lblPriority;
        private RoundedComboBox cboPriority;
        private Label lblBuilding;
        private RoundedComboBox cboBuilding;
        private Label lblRoom;
        private RoundedTextBox txtRoom;
        private RoundedButton btnSubmit;
        private RoundedButton btnClear;
        private RoundedButton btnClose;
    }
}
