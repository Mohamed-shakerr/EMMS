#nullable disable

namespace EMMS
{
    partial class RequestBrowserControl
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            pnlGrid = new RoundedPanel();
            dgvRequests = new DataGridView();
            colPosition = new DataGridViewTextBoxColumn();
            colId = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colLocation = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colPriority = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colRequester = new DataGridViewTextBoxColumn();
            colTechnician = new DataGridViewTextBoxColumn();
            colCreated = new DataGridViewTextBoxColumn();
            lblEmptyMessage = new Label();
            lblDetailsHeading = new Label();
            txtDetails = new RoundedTextBox();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            SuspendLayout();
            //
            // pnlGrid
            //
            pnlGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlGrid.BackColor = Color.White;
            pnlGrid.Padding = new Padding(8);
            pnlGrid.Controls.Add(dgvRequests);
            pnlGrid.Controls.Add(lblEmptyMessage);
            pnlGrid.Location = new Point(0, 0);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Size = new Size(740, 500);
            //
            // dgvRequests
            //
            dgvRequests.Columns.AddRange(new DataGridViewColumn[] {
                colPosition, colId, colTitle, colLocation, colCategory,
                colPriority, colStatus, colRequester, colTechnician, colCreated });
            dgvRequests.Dock = DockStyle.Fill;
            dgvRequests.Name = "dgvRequests";
            dgvRequests.CellFormatting += dgvRequests_CellFormatting;
            dgvRequests.SelectionChanged += dgvRequests_SelectionChanged;
            UiStyles.StyleGrid(dgvRequests);
            //
            // columns
            //
            colPosition.DataPropertyName = "Position";
            colPosition.FillWeight = 22F;
            colPosition.HeaderText = "#";
            colPosition.Name = "colPosition";
            colId.DataPropertyName = "Id";
            colId.FillWeight = 24F;
            colId.HeaderText = "ID";
            colId.Name = "colId";
            colTitle.DataPropertyName = "Title";
            colTitle.FillWeight = 130F;
            colTitle.HeaderText = "Title";
            colTitle.Name = "colTitle";
            colLocation.DataPropertyName = "Location";
            colLocation.FillWeight = 95F;
            colLocation.HeaderText = "Location";
            colLocation.Name = "colLocation";
            colCategory.DataPropertyName = "Category";
            colCategory.FillWeight = 85F;
            colCategory.HeaderText = "Category";
            colCategory.Name = "colCategory";
            colPriority.DataPropertyName = "Priority";
            colPriority.FillWeight = 65F;
            colPriority.HeaderText = "Priority";
            colPriority.Name = "colPriority";
            colStatus.DataPropertyName = "Status";
            colStatus.FillWeight = 70F;
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colRequester.DataPropertyName = "Requester";
            colRequester.FillWeight = 75F;
            colRequester.HeaderText = "Requester";
            colRequester.Name = "colRequester";
            colTechnician.DataPropertyName = "Technician";
            colTechnician.FillWeight = 75F;
            colTechnician.HeaderText = "Technician";
            colTechnician.Name = "colTechnician";
            colCreated.DataPropertyName = "Created";
            colCreated.FillWeight = 85F;
            colCreated.HeaderText = "Created";
            colCreated.Name = "colCreated";
            //
            // lblEmptyMessage
            //
            lblEmptyMessage.BackColor = Color.White;
            lblEmptyMessage.Dock = DockStyle.Fill;
            lblEmptyMessage.Font = AppFonts.Input;
            lblEmptyMessage.ForeColor = AppColors.Gray;
            lblEmptyMessage.Name = "lblEmptyMessage";
            lblEmptyMessage.Text = "Nothing to show.";
            lblEmptyMessage.TextAlign = ContentAlignment.MiddleCenter;
            lblEmptyMessage.Visible = false;
            //
            // lblDetailsHeading
            //
            lblDetailsHeading.AutoSize = true;
            lblDetailsHeading.Font = AppFonts.Heading;
            lblDetailsHeading.ForeColor = AppColors.Navy;
            lblDetailsHeading.Location = new Point(760, 2);
            lblDetailsHeading.Name = "lblDetailsHeading";
            lblDetailsHeading.Text = "Request details";
            //
            // txtDetails
            //
            txtDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtDetails.BackColor = Color.White;
            txtDetails.Font = AppFonts.Input;
            txtDetails.Location = new Point(760, 34);
            txtDetails.Multiline = true;
            txtDetails.Name = "txtDetails";
            txtDetails.ReadOnly = true;
            txtDetails.ScrollBars = ScrollBars.Vertical;
            txtDetails.Size = new Size(392, 466);
            //
            // RequestBrowserControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(txtDetails);
            Controls.Add(lblDetailsHeading);
            Controls.Add(pnlGrid);
            Name = "RequestBrowserControl";
            Size = new Size(1152, 500);
            pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RoundedPanel pnlGrid;
        private DataGridView dgvRequests;
        private DataGridViewTextBoxColumn colPosition;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colLocation;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colPriority;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colRequester;
        private DataGridViewTextBoxColumn colTechnician;
        private DataGridViewTextBoxColumn colCreated;
        private Label lblEmptyMessage;
        private Label lblDetailsHeading;
        private RoundedTextBox txtDetails;
    }
}
