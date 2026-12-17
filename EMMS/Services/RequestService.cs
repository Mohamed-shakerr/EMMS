namespace EMMS
{
    public partial class RequestService
    {
        private const string FileName = "requests.json";

        private readonly UserService userService;

        private readonly HashMap<int, MaintenanceRequest> requestsById =
            new HashMap<int, MaintenanceRequest>();

        private readonly ReviewQueue reviewQueue = new ReviewQueue();                        
        private readonly TechnicianTaskQueues technicianQueues = new TechnicianTaskQueues(); 
        private readonly UndoHistory undoHistory = new UndoHistory();                      
        private readonly ActiveRequestKeys activeKeys = new ActiveRequestKeys();             

        public RequestService(UserService users)
        {
            userService = users;

            foreach (MaintenanceRequest request in LoadOrSeed())
                requestsById[request.Id] = request;

            RebuildAllStructures();
        }

        private static List<MaintenanceRequest> LoadOrSeed()
        {
            List<MaintenanceRequest>? stored = JsonStorage.Load<MaintenanceRequest>(FileName);
            if (stored != null)
                return stored;

            List<MaintenanceRequest> seed = SeedData.CreateRequests();
            JsonStorage.Save(FileName, seed);
            return seed;
        }

        private MaintenanceRequest? FindRequest(int requestId)
        {
            return requestsById.TryGetValue(requestId, out MaintenanceRequest? request) ? request : null;
        }


        private void RebuildAllStructures()
        {
            RebuildReviewQueue();

            technicianQueues.Clear();
            foreach (User technician in userService.GetTechnicians())
                RebuildTechnicianQueue(technician.Id);

            activeKeys.Rebuild(requestsById.Values.Where(request => request.Status.IsActive()));
        }

        private void RebuildReviewQueue()
        {
            reviewQueue.Rebuild(requestsById.Values.Where(request => request.Status == RequestStatus.Pending));
        }

        private void RebuildTechnicianQueue(int technicianId)
        {
            technicianQueues.Rebuild(
                technicianId,
                requestsById.Values.Where(request => IsTaskOf(request, technicianId)));
        }


        private static bool IsTaskOf(MaintenanceRequest request, int technicianId)
        {
            return request.Status.IsOnTechnicianQueue()
                && request.AssignedTechnicianId == technicianId;
        }

        private bool IsPending(int requestId)
        {
            MaintenanceRequest? request = FindRequest(requestId);
            return request != null && request.Status == RequestStatus.Pending;
        }

        private bool IsTaskOf(int technicianId, int requestId)
        {
            MaintenanceRequest? request = FindRequest(requestId);
            return request != null && IsTaskOf(request, technicianId);
        }

        private Result<MaintenanceRequest> FindRequestInStatus(int requestId, RequestStatus requiredStatus, string actionText)
        {
            MaintenanceRequest? request = FindRequest(requestId);
            if (request == null)
                return Result<MaintenanceRequest>.Fail("Request not found.");

            if (request.Status != requiredStatus)
                return Result<MaintenanceRequest>.Fail(
                    $"Only {requiredStatus} requests can be {actionText}. This request is {request.Status}.");

            return Result<MaintenanceRequest>.Success(request);
        }

        private Result SaveOrRollback(int requestId, MaintenanceRequest? backup, string successMessage)
        {
            try
            {
                JsonStorage.Save(FileName, requestsById.Values.OrderBy(request => request.Id).ToList());
                return Result.Success(successMessage);
            }
            catch (Exception exception)
            {
                if (backup == null)
                    requestsById.Remove(requestId);
                else
                    requestsById[requestId] = backup;

                RebuildAllStructures();
                return Result.Fail("The change could not be saved, so it was cancelled. " + exception.Message);
            }
        }
    }
}
