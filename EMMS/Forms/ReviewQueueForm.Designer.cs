#nullable disable

namespace EMMS
{
    partial class ReviewQueueForm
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
            pnlBanner = new RoundedPanel();
            lblNextRequest = new Label();
            requestBrowser = new RequestBrowserControl();
            pnlActions = new RoundedPanel();
            lblNote = new Label();
            txtNote = new RoundedTextBox();
            btnApprove = new RoundedButton();
            btnReject = new RoundedButton();
            btnRefresh = new RoundedButton();
            btnClose = new RoundedButton();
            pnlActions.SuspendLayout();
            pnlBanner.SuspendLayout();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = AppFonts.PageTitle;
            lblTitle.ForeColor = AppColors.Navy;
            lblTitle.Location = new Point(24, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Review Queue";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = AppFonts.Body;
            lblSubtitle.ForeColor = AppColors.Gray;
            lblSubtitle.Location = new Point(24, 62);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Pending requests, most urgent first";
            //
            // pnlBanner
            //
            pnlBanner.BackColor = Color.White;
            pnlBanner.Location = new Point(24, 92);
            pnlBanner.Name = "pnlBanner";
            pnlBanner.Size = new Size(1152, 44);
            pnlBanner.Controls.Add(lblNextRequest);
            //
            // lblNextRequest
            //
            lblNextRequest.AutoSize = true;
            lblNextRequest.Font = AppFonts.BodyBold;
            lblNextRequest.ForeColor = AppColors.Crimson;
            lblNextRequest.Location = new Point(18, 11);
            lblNextRequest.Name = "lblNextRequest";
            lblNextRequest.Text = "";
            //
            // requestBrowser
            //
            requestBrowser.Location = new Point(24, 144);
            requestBrowser.Name = "requestBrowser";
            requestBrowser.Size = new Size(1152, 340);
            //
            // pnlActions
            //
            pnlActions.BackColor = Color.White;
            pnlActions.Location = new Point(24, 492);
            pnlActions.Name = "pnlActions";
            pnlActions.Size = new Size(1152, 92);
            pnlActions.Controls.Add(lblNote);
            pnlActions.Controls.Add(txtNote);
            pnlActions.Controls.Add(btnApprove);
            pnlActions.Controls.Add(btnReject);
            //
            // lblNote
            //
            lblNote.AutoSize = true;
            lblNote.Font = AppFonts.BodyBold;
            lblNote.ForeColor = AppColors.Navy;
            lblNote.Location = new Point(18, 8);
            lblNote.Name = "lblNote";
            lblNote.Text = "Note (required when rejecting)";
            //
            // txtNote
            //
            txtNote.Location = new Point(18, 32);
            txtNote.Name = "txtNote";
            txtNote.Size = new Size(790, 40);
            txtNote.MaxLength = RequestRules.MaxNoteLength;
            //
            // btnApprove
            //
            btnApprove.Location = new Point(835, 24);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(135, 44);
            btnApprove.Text = "Approve";
            btnApprove.Click += btnApprove_Click;
            UiStyles.StyleSuccessButton(btnApprove);
            //
            // btnReject
            //
            btnReject.Location = new Point(986, 24);
            btnReject.Name = "btnReject";
            btnReject.Size = new Size(135, 44);
            btnReject.Text = "Reject";
            btnReject.Click += btnReject_Click;
            UiStyles.StylePrimaryButton(btnReject);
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
            // ReviewQueueForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = AppColors.Background;
            CancelButton = btnClose;
            ClientSize = new Size(1200, 660);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(pnlBanner);
            Controls.Add(requestBrowser);
            Controls.Add(pnlActions);
            Controls.Add(btnRefresh);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ReviewQueueForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Review Queue";
            pnlActions.ResumeLayout(false);
            pnlActions.PerformLayout();
            pnlBanner.ResumeLayout(false);
            pnlBanner.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private RoundedPanel pnlBanner;
        private Label lblNextRequest;
        private RequestBrowserControl requestBrowser;
        private RoundedPanel pnlActions;
        private Label lblNote;
        private RoundedTextBox txtNote;
        private RoundedButton btnApprove;
        private RoundedButton btnReject;
        private RoundedButton btnRefresh;
        private RoundedButton btnClose;
    }
}
