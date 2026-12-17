namespace EMMS
{
    public class AdminAction
    {
        private readonly RequestStatus previousStatus;
        private readonly int? previousTechnicianId;
        private readonly DateTime? previousAssignedAt;
        private readonly string previousAdminNote;
        private readonly DateTime previousUpdatedAt;

        private RequestStatus resultingStatus;

        public AdminActionType ActionType { get; }

        public int RequestId { get; }

        public string Description { get; }

        public int? ResultingTechnicianId { get; private set; }

        public AdminAction(AdminActionType actionType, MaintenanceRequest request, string description)
        {
            ActionType = actionType;
            RequestId = request.Id;
            Description = description;

            previousStatus = request.Status;
            previousTechnicianId = request.AssignedTechnicianId;
            previousAssignedAt = request.AssignedAt;
            previousAdminNote = request.AdminNote;
            previousUpdatedAt = request.UpdatedAt;
        }

        public void RecordResult(MaintenanceRequest request)
        {
            resultingStatus = request.Status;
            ResultingTechnicianId = request.AssignedTechnicianId;
        }

        public bool MatchesResultingState(MaintenanceRequest request)
        {
            return request.Status == resultingStatus
                && request.AssignedTechnicianId == ResultingTechnicianId;
        }

        public void RestorePreviousState(MaintenanceRequest request)
        {
            request.Status = previousStatus;
            request.AssignedTechnicianId = previousTechnicianId;
            request.AssignedAt = previousAssignedAt;
            request.AdminNote = previousAdminNote;
            request.UpdatedAt = previousUpdatedAt;
        }
    }
}
