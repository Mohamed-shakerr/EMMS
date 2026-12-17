#nullable disable

namespace EMMS
{
    partial class TechnicianQueuesForm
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
            requestBrowser = new RequestBrowserControl();
            btnRefresh = new RoundedButton();
            btnClose = new RoundedButton();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = AppFonts.PageTitle;
            lblTitle.ForeColor = AppColors.Navy;
            lblTitle.Location = new Point(24, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Technician Queues";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = AppFonts.Body;
            lblSubtitle.ForeColor = AppColors.Gray;
            lblSubtitle.Location = new Point(24, 62);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Tasks of each technician, in the order they will be served";
            //
            // requestBrowser
            //
            requestBrowser.Location = new Point(24, 92);
            requestBrowser.Name = "requestBrowser";
            requestBrowser.Size = new Size(1152, 500);
            //
            // btnRefresh
            //
            btnRefresh.Location = new Point(24, 608);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(140, 42);
            btnRefresh.Text = "Refresh";
            btnRefresh.Click += btnRefresh_Click;
            UiStyles.StyleNavyButton(btnRefresh);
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
            // TechnicianQueuesForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = AppColors.Background;
            CancelButton = btnClose;
            ClientSize = new Size(1200, 660);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(requestBrowser);
            Controls.Add(btnRefresh);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TechnicianQueuesForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Technician Queues";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private RequestBrowserControl requestBrowser;
        private RoundedButton btnRefresh;
        private RoundedButton btnClose;
    }
}
