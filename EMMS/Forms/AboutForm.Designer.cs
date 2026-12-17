#nullable disable

namespace EMMS
{
    partial class AboutForm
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
            pnlInfo = new RoundedPanel();
            lblUniversity = new Label();
            lblFaculty = new Label();
            lblCourse = new Label();
            pnlSeparator = new Panel();
            lblDevelopedBy = new Label();
            lblTeam = new Label();
            lblTech = new Label();
            lblCopyright = new Label();
            btnClose = new RoundedButton();
            pnlInfo.SuspendLayout();
            SuspendLayout();
            
            lblTitle.AutoSize = true;
            lblTitle.Font = AppFonts.PageTitle;
            lblTitle.ForeColor = AppColors.Navy;
            lblTitle.Location = new Point(40, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "NMU EMMS";
           
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = AppFonts.Body;
            lblSubtitle.ForeColor = AppColors.Gray;
            lblSubtitle.Location = new Point(40, 70);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Emergency Maintenance Management System";
            
            pnlInfo.BackColor = Color.White;
            pnlInfo.Location = new Point(40, 108);
            pnlInfo.Name = "pnlInfo";
            pnlInfo.Size = new Size(440, 370);
            pnlInfo.Controls.Add(lblUniversity);
            pnlInfo.Controls.Add(lblFaculty);
            pnlInfo.Controls.Add(lblCourse);
            pnlInfo.Controls.Add(pnlSeparator);
            pnlInfo.Controls.Add(lblDevelopedBy);
            pnlInfo.Controls.Add(lblTeam);
            pnlInfo.Controls.Add(lblTech);
            pnlInfo.Controls.Add(lblCopyright);
           
            lblUniversity.AutoSize = true;
            lblUniversity.Font = AppFonts.Heading;
            lblUniversity.ForeColor = AppColors.Navy;
            lblUniversity.Location = new Point(20, 20);
            lblUniversity.Name = "lblUniversity";
            lblUniversity.Text = "New Mansoura University";
           
            lblFaculty.AutoSize = true;
            lblFaculty.Font = AppFonts.Body;
            lblFaculty.ForeColor = AppColors.Gray;
            lblFaculty.Location = new Point(20, 48);
            lblFaculty.Name = "lblFaculty";
            lblFaculty.Text = "Faculty of Computer Science and Engineering";
            
            lblCourse.AutoSize = true;
            lblCourse.Font = AppFonts.Body;
            lblCourse.ForeColor = AppColors.Gray;
            lblCourse.Location = new Point(20, 74);
            lblCourse.Name = "lblCourse";
            lblCourse.Text = "Data Structures (CSE111) - Practical Project";
           
            pnlSeparator.BackColor = Color.FromArgb(232, 234, 237);
            pnlSeparator.Location = new Point(20, 108);
            pnlSeparator.Name = "pnlSeparator";
            pnlSeparator.Size = new Size(400, 1);
            
            lblDevelopedBy.AutoSize = true;
            lblDevelopedBy.Font = AppFonts.Heading;
            lblDevelopedBy.ForeColor = AppColors.Navy;
            lblDevelopedBy.Location = new Point(20, 126);
            lblDevelopedBy.Name = "lblDevelopedBy";
            lblDevelopedBy.Text = "Developed by";
           
            lblTeam.AutoSize = true;
            lblTeam.Font = AppFonts.Input;
            lblTeam.ForeColor = AppColors.Navy;
            lblTeam.Location = new Point(20, 158);
            lblTeam.Name = "lblTeam";
            lblTeam.Text = "";
            lblTeam.MaximumSize = new Size(400, 0);
           
            lblTech.AutoSize = true;
            lblTech.Font = AppFonts.Small;
            lblTech.ForeColor = AppColors.Gray;
            lblTech.Location = new Point(20, 286);
            lblTech.Name = "lblTech";
            lblTech.Text = "Built with C# .NET 8 | Windows Forms | JSON files";
            
            lblCopyright.AutoSize = true;
            lblCopyright.Font = AppFonts.Small;
            lblCopyright.ForeColor = AppColors.Gray;
            lblCopyright.Location = new Point(20, 310);
            lblCopyright.Name = "lblCopyright";
            lblCopyright.Text = "\u00A9 2026 New Mansoura University. All rights reserved.";
           
            btnClose.Location = new Point(300, 500);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(180, 46);
            btnClose.Text = "Close";
            btnClose.Click += btnClose_Click;
            UiStyles.StylePrimaryButton(btnClose);
           
            AcceptButton = btnClose;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = AppColors.Background;
            CancelButton = btnClose;
            ClientSize = new Size(520, 580);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(pnlInfo);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AboutForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "About";
            pnlInfo.ResumeLayout(false);
            pnlInfo.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblSubtitle;
        private RoundedPanel pnlInfo;
        private Label lblUniversity;
        private Label lblFaculty;
        private Label lblCourse;
        private Panel pnlSeparator;
        private Label lblDevelopedBy;
        private Label lblTeam;
        private Label lblTech;
        private Label lblCopyright;
        private RoundedButton btnClose;
    }
}
