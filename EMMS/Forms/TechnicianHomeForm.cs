namespace EMMS
{
    /// <summary>
    /// Home screen of technicians.
    /// </summary>
    public class TechnicianHomeForm : HomeFormBase
    {
        private readonly RequestService requestService;

        public TechnicianHomeForm(AppServices services)
        {
            requestService = services.Requests;

            Text = "NMU EMMS - Technician";
            AddNavigationButton("My Task Queue", (sender, e) => ShowDialogAndRefresh(new TaskQueueForm(services.Requests, services.Users)));
        }

        protected override IReadOnlyList<HomeStatistic> GetStatistics()
        {
            int technicianId = Session.CurrentUser.Id;

            return new[]
            {
                new HomeStatistic(
                    $"Waiting: {requestService.CountForTechnician(technicianId, RequestStatus.Assigned)}",
                    AppColors.Warning),
                new HomeStatistic(
                    $"In progress: {requestService.CountForTechnician(technicianId, RequestStatus.InProgress)}",
                    AppColors.Navy),
                new HomeStatistic(
                    $"Completed: {requestService.CountForTechnician(technicianId, RequestStatus.Completed)}",
                    AppColors.Success)
            };
        }

        protected override string GetExtraInfo()
        {
            MaintenanceRequest? currentTask = requestService.GetCurrentTask(Session.CurrentUser.Id);
            return currentTask == null
                ? "Your task queue is empty."
                : $"Current task: #{currentTask.Id} - {currentTask.Title}";
        }
    }
}
