namespace EMMS
{
    public partial class AllRequestsForm : Form
    {
        private const string AllStatusesText = "All statuses";
        private const string AllBuildingsText = "All buildings";

        private readonly RequestService requestService;

        public AllRequestsForm(RequestService requests, UserService users, BuildingService buildings,
                               string? initialBuilding = null)
        {
            InitializeComponent();
            requestService = requests;

            requestBrowser.DetailsProvider = requestId =>
                RequestFormatter.Describe(requestService.GetById(requestId), users);
            requestBrowser.HideColumns(
                nameof(RequestRow.Position),
                nameof(RequestRow.Requester),
                nameof(RequestRow.Technician),
                nameof(RequestRow.Created));
            requestBrowser.EmptyMessage = "No requests match your search.";

            FillFilters(buildings, initialBuilding);
            LoadRequests();
        }

        private void FillFilters(BuildingService buildings, string? initialBuilding)
        {
            cboStatus.Items.Add(AllStatusesText);
            foreach (RequestStatus status in Enum.GetValues<RequestStatus>())
                cboStatus.Items.Add(status);

            cboBuilding.Items.Add(AllBuildingsText);
            cboBuilding.Items.AddRange(buildings.GetAll().ToArray());

            cboStatus.SelectedIndex = 0;
            cboBuilding.SelectedIndex = 0;
            if (initialBuilding != null && cboBuilding.Items.Contains(initialBuilding))
                cboBuilding.SelectedItem = initialBuilding;
        }

        private void LoadRequests()
        {
            RequestStatus? status = cboStatus.SelectedItem is RequestStatus selected ? selected : null;
            string? building = cboBuilding.SelectedIndex > 0 ? cboBuilding.Text : null;

            requestBrowser.ShowRows(requestService.Search(txtSearch.Text, status, building));
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e) => LoadRequests();

        private void cboStatus_SelectedIndexChanged(object? sender, EventArgs e) => LoadRequests();

        private void cboBuilding_SelectedIndexChanged(object? sender, EventArgs e) => LoadRequests();

        private void btnClearFilters_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            cboStatus.SelectedIndex = 0;
            cboBuilding.SelectedIndex = 0;
        }

        private void btnRefresh_Click(object? sender, EventArgs e) => LoadRequests();

        private void btnClose_Click(object? sender, EventArgs e) => Close();
    }
}
