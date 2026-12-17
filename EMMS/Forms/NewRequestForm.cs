namespace EMMS
{
    /// <summary>
    /// Anyone (student, teaching assistant, doctor, staff) reports a maintenance problem
    /// without logging in. The university id or phone number is used later to follow the request.
    /// </summary>
    public partial class NewRequestForm : Form
    {
        private static readonly RequesterType[] RequesterTypes = Enum.GetValues<RequesterType>();

        private readonly RequestService requestService;

        public NewRequestForm(RequestService requests, CategoryService categories, BuildingService buildings)
        {
            InitializeComponent();
            requestService = requests;

            FillLists(categories, buildings);
            ResetFields();
        }

        private void FillLists(CategoryService categories, BuildingService buildings)
        {
            foreach (RequesterType type in RequesterTypes)
                cboRequesterType.Items.Add(type.ToDisplayText());

            cboCategory.Items.AddRange(categories.GetAll().ToArray());
            cboBuilding.Items.AddRange(buildings.GetAll().ToArray());

            foreach (Priority priority in Enum.GetValues<Priority>())
                cboPriority.Items.Add(priority);
        }

        private void ResetFields()
        {
            txtFullName.Clear();
            txtContact.Clear();
            txtRequestTitle.Clear();
            txtDescription.Clear();
            txtRoom.Clear();
            cboRequesterType.SelectedIndex = 0;
            cboCategory.SelectedIndex = cboCategory.Items.Count > 0 ? 0 : -1;
            cboBuilding.SelectedIndex = cboBuilding.Items.Count > 0 ? 0 : -1;
            cboPriority.SelectedItem = Priority.Medium;
            txtFullName.Focus();
        }

        private RequesterInfo ReadRequester()
        {
            return new RequesterInfo
            {
                Name = txtFullName.Text,
                Type = RequesterTypes[cboRequesterType.SelectedIndex],
                Contact = txtContact.Text
            };
        }

        private void btnSubmit_Click(object? sender, EventArgs e)
        {
            Priority priority = cboPriority.SelectedItem is Priority selected ? selected : Priority.Medium;

            Result result = requestService.Submit(
                ReadRequester(),
                txtRequestTitle.Text,
                txtDescription.Text,
                cboCategory.Text,
                cboBuilding.Text,
                txtRoom.Text,
                priority);

            if (!result.Ok)
            {
                MessageDialog.ShowWarning(this, result.Message, "Submission Failed");
                return;
            }

            MessageDialog.ShowInfo(
                this,
                $"{result.Message}\n\nTo follow it, choose \"Track My Requests\" on the first screen " +
                $"and enter: {txtContact.Text.Trim()}",
                "Request Submitted");
            DialogResult = DialogResult.OK;
        }

        private void btnClear_Click(object? sender, EventArgs e) => ResetFields();

        private void btnClose_Click(object? sender, EventArgs e) => Close();
    }
}
