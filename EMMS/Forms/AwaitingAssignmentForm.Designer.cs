#nullable disable

namespace EMMS
{
    partial class AwaitingAssignmentForm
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
            requestBrowser = new RequestBrowserControl();
            btnAssign = new RoundedButton();
            btnRefresh = new RoundedButton();
            btnClose = new RoundedButton();
            SuspendLayout();
           
            lblTitle.AutoSize = true;
            lblTitle.Font = AppFonts.PageTitle;
            lblTitle.ForeColor = AppColors.Navy;
            lblTitle.Location = new Point(24, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Awaiting Assignment";
            
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = AppFonts.Body;
            lblSubtitle.ForeColor = AppColors.Gray;
            lblSubtitle.Location = new Point(24, 62);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Approved requests that need a technician";
            
            requestBrowser.Location = new Point(24, 92);
            requestBrowser.Name = "requestBrowser";
            requestBrowser.Size = new Size(1152, 500);
            
            btnAssign.Location = new Point(24, 608);
            btnAssign.Name = "btnAssign";
            btnAssign.Size = new Size(200, 42);
            btnAssign.Text = "Assign Technician";
            btnAssign.Click += btnAssign_Click;
            UiStyles.StylePrimaryButton(btnAssign);
           
            btnRefresh.Location = new Point(240, 608);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(140, 42);
            btnRefresh.Text = "Refresh";
            btnRefresh.Click += btnRefresh_Click;
            UiStyles.StyleNavyButton(btnRefresh);
           
            btnClose.Location = new Point(1036, 608);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(140, 42);
            btnClose.Text = "Close";
            btnClose.Click += btnClose_Click;
            UiStyles.StyleSecondaryButton(btnClose);
         
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = AppColors.Background;
            CancelButton = btnClose;
            ClientSize = new Size(1200, 660);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(requestBrowser);
            Controls.Add(btnAssign);
            Controls.Add(btnRefresh);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AwaitingAssignmentForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Awaiting Assignment";
            ResumeLayout(false);
            PerformLayout();
        }

        

        private Label lblTitle;
        private Label lblSubtitle;
        private RequestBrowserControl requestBrowser;
        private RoundedButton btnAssign;
        private RoundedButton btnRefresh;
        private RoundedButton btnClose;
    }
}
