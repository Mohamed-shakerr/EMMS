namespace EMMS
{
    /// <summary>
    /// The administrator sees the problem categories and adds new ones.
    /// </summary>
    public partial class ManageCategoriesForm : Form
    {
        private readonly CategoryService categoryService;

        public ManageCategoriesForm(CategoryService categories)
        {
            InitializeComponent();
            categoryService = categories;

            LoadCategories();
        }

        private void LoadCategories()
        {
            dgvCategories.Rows.Clear();
            foreach (string name in categoryService.GetAll())
                dgvCategories.Rows.Add(name);
        }

        private void btnAddCategory_Click(object? sender, EventArgs e)
        {
            Result result = categoryService.Add(txtCategory.Text);
            MessageDialog.ShowResult(this, result);

            if (!result.Ok)
                return;

            txtCategory.Clear();
            LoadCategories();
        }

        private void btnClose_Click(object? sender, EventArgs e) => Close();
    }
}
