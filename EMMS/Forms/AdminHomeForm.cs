namespace EMMS
{
    public class AdminHomeForm : HomeFormBase
    {
        private readonly AppServices services;
        private readonly BuildingDashboardControl dashboard = new BuildingDashboardControl();

        public AdminHomeForm(AppServices appServices)
        {
            services = appServices;

            Text = "NMU EMMS - Administrator";
            ReplaceContent(dashboard);
            dashboard.BuildingSelected += (sender, building) =>
                ShowDialogAndRefresh(new AllRequestsForm(services.Requests, services.Users, services.Buildings, building));

            AddNavigationButton("Review Queue", (sender, e) => ShowDialogAndRefresh(new ReviewQueueForm(services.Requests, services.Users)));
            AddNavigationButton("Awaiting Assignment", (sender, e) => ShowDialogAndRefresh(new AwaitingAssignmentForm(services.Requests, services.Users)));
            AddNavigationButton("All Requests", (sender, e) => ShowDialogAndRefresh(new AllRequestsForm(services.Requests, services.Users, services.Buildings)));
            AddNavigationButton("Technician Queues", (sender, e) => ShowDialogAndRefresh(new TechnicianQueuesForm(services.Requests, services.Users)));
            AddNavigationButton("Manage Users", (sender, e) => ShowDialogAndRefresh(new ManageUsersForm(services.Users, services.Requests, services.Categories)));
            AddNavigationButton("Manage Categories", (sender, e) => ShowDialogAndRefresh(new ManageCategoriesForm(services.Categories)));
            AddNavigationButton("Undo Last Action", (sender, e) => UndoLastAction());
        }

        protected override IReadOnlyList<HomeStatistic> GetStatistics()
        {
            RequestService requests = services.Requests;

            return new[]
            {
                new HomeStatistic(
                    $"Pending review: {requests.CountByStatus(RequestStatus.Pending)}",
                    AppColors.Warning),
                new HomeStatistic(
                    $"Awaiting assignment: {requests.CountByStatus(RequestStatus.Approved)}",
                    AppColors.Navy),
                new HomeStatistic(
                    $"In progress: {requests.CountByStatus(RequestStatus.Assigned, RequestStatus.InProgress)}",
                    AppColors.Success)
            };
        }

        protected override void RefreshContent()
        {
            List<BuildingSummary> summaries = services.Requests.GetBuildingSummaries(services.Buildings.GetAll());
            dashboard.ShowSummaries(summaries, GetStatistics());
        }

        private void UndoLastAction()
        {
            string? nextUndo = services.Requests.PeekUndoDescription();
            if (nextUndo == null)
            {
                MessageDialog.ShowInfo(this, "There is nothing to undo.");
                return;
            }

            if (!MessageDialog.Confirm(this, $"Undo the last action?\n\n{nextUndo}", "Confirm Undo"))
                return;

            MessageDialog.ShowResult(this, services.Requests.UndoLast());
            RefreshStatistics();
        }
    }
}
