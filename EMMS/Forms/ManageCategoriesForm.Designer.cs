#nullable disable

namespace EMMS
{
    partial class ManageCategoriesForm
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
            pnlList = new RoundedPanel();
            colCategory = new DataGridViewTextBoxColumn();
            dgvCategories = new DataGridView();
            pnlAdd = new RoundedPanel();
            txtCategory = new RoundedTextBox();
            btnAddCategory = new RoundedButton();
            btnClose = new RoundedButton();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            pnlAdd.SuspendLayout();
            pnlList.SuspendLayout();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = AppFonts.PageTitle;
            lblTitle.ForeColor = AppColors.Navy;
            lblTitle.Location = new Point(40, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Manage Categories";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = AppFonts.Body;
            lblSubtitle.ForeColor = AppColors.Gray;
            lblSubtitle.Location = new Point(40, 70);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Categories users can choose when they report a problem";
            //
            // pnlList
            //
            pnlList.BackColor = Color.White;
            pnlList.Location = new Point(40, 105);
            pnlList.Name = "pnlList";
            pnlList.Size = new Size(500, 270);
            pnlList.Padding = new Padding(8);
            pnlList.Controls.Add(dgvCategories);
            //
            // colCategory
            //
            colCategory.FillWeight = 100F;
            colCategory.HeaderText = "Category";
            colCategory.Name = "colCategory";
            //
            // dgvCategories
            //
            dgvCategories.Columns.AddRange(new DataGridViewColumn[] { colCategory });
            dgvCategories.Dock = DockStyle.Fill;
            dgvCategories.Name = "dgvCategories";
            UiStyles.StyleGrid(dgvCategories);
            //
            // pnlAdd
            //
            pnlAdd.BackColor = Color.White;
            pnlAdd.Location = new Point(40, 390);
            pnlAdd.Name = "pnlAdd";
            pnlAdd.Size = new Size(500, 70);
            pnlAdd.Controls.Add(txtCategory);
            pnlAdd.Controls.Add(btnAddCategory);
            //
            // txtCategory
            //
            txtCategory.Location = new Point(15, 15);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(340, 40);
            txtCategory.PlaceholderText = "New category name";
            txtCategory.MaxLength = CategoryService.MaxLength;
            //
            // btnAddCategory
            //
            btnAddCategory.Location = new Point(370, 15);
            btnAddCategory.Name = "btnAddCategory";
            btnAddCategory.Size = new Size(115, 40);
            btnAddCategory.Text = "Add";
            btnAddCategory.Click += btnAddCategory_Click;
            UiStyles.StylePrimaryButton(btnAddCategory);
            //
            // btnClose
            //
            btnClose.Location = new Point(395, 480);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(145, 44);
            btnClose.Text = "Close";
            btnClose.Click += btnClose_Click;
            UiStyles.StyleSecondaryButton(btnClose);
            //
            // ManageCategoriesForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = AppColors.Background;
            CancelButton = btnClose;
            ClientSize = new Size(580, 545);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(pnlList);
            Controls.Add(pnlAdd);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ManageCategoriesForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Manage Categories";
            pnlAdd.ResumeLayout(false);
            pnlAdd.PerformLayout();
            pnlList.ResumeLayout(false);
            pnlList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private RoundedPanel pnlList;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridView dgvCategories;
        private RoundedPanel pnlAdd;
        private RoundedTextBox txtCategory;
        private RoundedButton btnAddCategory;
        private RoundedButton btnClose;
    }
}
