#nullable disable

namespace EMMS
{
    partial class TrackRequestsForm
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
            pnlSearch = new RoundedPanel();
            txtContact = new RoundedTextBox();
            btnSearch = new RoundedButton();
            requestBrowser = new RequestBrowserControl();
            btnClose = new RoundedButton();
            pnlSearch.SuspendLayout();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = AppFonts.PageTitle;
            lblTitle.ForeColor = AppColors.Navy;
            lblTitle.Location = new Point(24, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Track My Requests";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = AppFonts.Body;
            lblSubtitle.ForeColor = AppColors.Gray;
            lblSubtitle.Location = new Point(24, 62);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Enter the university ID or phone number you used when you reported the problem";
            //
            // pnlSearch
            //
            pnlSearch.BackColor = Color.White;
            pnlSearch.Location = new Point(24, 92);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(1152, 56);
            pnlSearch.Controls.Add(txtContact);
            pnlSearch.Controls.Add(btnSearch);
            //
            // txtContact
            //
            txtContact.Location = new Point(12, 8);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(960, 40);
            txtContact.PlaceholderText = "University ID or phone number";
            txtContact.MaxLength = RequestRules.MaxContactLength;
            //
            // btnSearch
            //
            btnSearch.Location = new Point(988, 8);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(140, 40);
            btnSearch.Text = "Search";
            btnSearch.Click += btnSearch_Click;
            UiStyles.StylePrimaryButton(btnSearch);
            //
            // requestBrowser
            //
            requestBrowser.Location = new Point(24, 156);
            requestBrowser.Name = "requestBrowser";
            requestBrowser.Size = new Size(1152, 436);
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
            // TrackRequestsForm
            //
            AcceptButton = btnSearch;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = AppColors.Background;
            CancelButton = btnClose;
            ClientSize = new Size(1200, 660);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(pnlSearch);
            Controls.Add(requestBrowser);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TrackRequestsForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Track My Requests";
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private RoundedPanel pnlSearch;
        private RoundedTextBox txtContact;
        private RoundedButton btnSearch;
        private RequestBrowserControl requestBrowser;
        private RoundedButton btnClose;
    }
}
