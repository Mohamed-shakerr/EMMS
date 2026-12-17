#nullable disable

namespace EMMS
{
    partial class AllRequestsForm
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
            pnlFilters = new RoundedPanel();
            txtSearch = new RoundedTextBox();
            cboStatus = new RoundedComboBox();
            cboBuilding = new RoundedComboBox();
            btnClearFilters = new RoundedButton();
            requestBrowser = new RequestBrowserControl();
            btnRefresh = new RoundedButton();
            btnClose = new RoundedButton();
            pnlFilters.SuspendLayout();
            SuspendLayout();
            
            lblTitle.AutoSize = true;
            lblTitle.Font = AppFonts.PageTitle;
            lblTitle.ForeColor = AppColors.Navy;
            lblTitle.Location = new Point(24, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "All Requests";
           
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = AppFonts.Body;
            lblSubtitle.ForeColor = AppColors.Gray;
            lblSubtitle.Location = new Point(24, 62);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Search and filter every request";
            
            pnlFilters.BackColor = Color.White;
            pnlFilters.Location = new Point(24, 92);
            pnlFilters.Name = "pnlFilters";
            pnlFilters.Size = new Size(1152, 56);
            pnlFilters.Controls.Add(txtSearch);
            pnlFilters.Controls.Add(cboStatus);
            pnlFilters.Controls.Add(cboBuilding);
            pnlFilters.Controls.Add(btnClearFilters);
           
            txtSearch.Location = new Point(12, 8);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(550, 40);
            txtSearch.PlaceholderText = "Search by ID, title, location or person...";
            txtSearch.TextChanged += txtSearch_TextChanged;
            
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Location = new Point(576, 8);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(190, 40);
            cboStatus.SelectedIndexChanged += cboStatus_SelectedIndexChanged;
            
            cboBuilding.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBuilding.Location = new Point(780, 8);
            cboBuilding.Name = "cboBuilding";
            cboBuilding.Size = new Size(210, 40);
            cboBuilding.SelectedIndexChanged += cboBuilding_SelectedIndexChanged;
           
            btnClearFilters.Location = new Point(1016, 8);
            btnClearFilters.Name = "btnClearFilters";
            btnClearFilters.Size = new Size(110, 40);
            btnClearFilters.Text = "Clear";
            btnClearFilters.Click += btnClearFilters_Click;
            UiStyles.StyleSecondaryButton(btnClearFilters);
            
            requestBrowser.Location = new Point(24, 156);
            requestBrowser.Name = "requestBrowser";
            requestBrowser.Size = new Size(1152, 436);

            btnRefresh.Location = new Point(24, 608);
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
            Controls.Add(pnlFilters);
            Controls.Add(requestBrowser);
            Controls.Add(btnRefresh);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AllRequestsForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "All Requests";
            pnlFilters.ResumeLayout(false);
            pnlFilters.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblSubtitle;
        private RoundedPanel pnlFilters;
        private RoundedTextBox txtSearch;
        private RoundedComboBox cboStatus;
        private RoundedComboBox cboBuilding;
        private RoundedButton btnClearFilters;
        private RequestBrowserControl requestBrowser;
        private RoundedButton btnRefresh;
        private RoundedButton btnClose;
    }
}
