#nullable disable

namespace EMMS
{
    partial class AssignTechnicianForm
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


        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlForm = new RoundedPanel();
            lblTechnician = new Label();
            cboTechnician = new RoundedComboBox();
            lblHint = new Label();
            btnAssign = new RoundedButton();
            btnCancel = new RoundedButton();
            pnlForm.SuspendLayout();
            SuspendLayout();
           
            lblTitle.AutoSize = true;
            lblTitle.Font = AppFonts.PageTitle;
            lblTitle.ForeColor = AppColors.Navy;
            lblTitle.Location = new Point(40, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Assign Technician";
            
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = AppFonts.Body;
            lblSubtitle.ForeColor = AppColors.Gray;
            lblSubtitle.Location = new Point(40, 70);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Choose the technician for this request";
            lblSubtitle.MaximumSize = new Size(500, 0);
           
            pnlForm.BackColor = Color.White;
            pnlForm.Location = new Point(40, 130);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(500, 130);
            pnlForm.Controls.Add(lblTechnician);
            pnlForm.Controls.Add(cboTechnician);
            pnlForm.Controls.Add(lblHint);
            
            lblTechnician.AutoSize = true;
            lblTechnician.Font = AppFonts.BodyBold;
            lblTechnician.ForeColor = AppColors.Navy;
            lblTechnician.Location = new Point(20, 18);
            lblTechnician.Name = "lblTechnician";
            lblTechnician.Text = "Technician";
           
            cboTechnician.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTechnician.Location = new Point(20, 42);
            cboTechnician.Name = "cboTechnician";
            cboTechnician.Size = new Size(460, 40);
           
            lblHint.AutoSize = true;
            lblHint.Font = AppFonts.Small;
            lblHint.ForeColor = AppColors.Gray;
            lblHint.Location = new Point(20, 98);
            lblHint.Name = "lblHint";
            lblHint.Text = "The request joins the end of this technician's task queue.";
            
            btnAssign.Location = new Point(195, 290);
            btnAssign.Name = "btnAssign";
            btnAssign.Size = new Size(180, 46);
            btnAssign.Text = "Assign";
            btnAssign.Click += btnAssign_Click;
            UiStyles.StylePrimaryButton(btnAssign);
           
            btnCancel.Location = new Point(390, 290);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(145, 46);
            btnCancel.Text = "Cancel";
            btnCancel.Click += btnCancel_Click;
            UiStyles.StyleSecondaryButton(btnCancel);
           
            AcceptButton = btnAssign;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = AppColors.Background;
            CancelButton = btnCancel;
            ClientSize = new Size(580, 360);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(pnlForm);
            Controls.Add(btnAssign);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AssignTechnicianForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Assign Technician";
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }


        private Label lblTitle;
        private Label lblSubtitle;
        private RoundedPanel pnlForm;
        private Label lblTechnician;
        private RoundedComboBox cboTechnician;
        private Label lblHint;
        private RoundedButton btnAssign;
        private RoundedButton btnCancel;
    }
}
