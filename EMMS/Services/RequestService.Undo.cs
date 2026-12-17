namespace EMMS
{
    public partial class RequestService
    {
        private const string HistoryUnchangedText = "The undo history was not changed.";

        public string? PeekUndoDescription()
        {
            return undoHistory.Peek()?.Description;
        }

        public Result UndoLast()
        {
            AdminAction? action = undoHistory.Peek();                
            if (action == null)
                return Result.Fail("There is nothing to undo.");

            Result<MaintenanceRequest> safety = CheckUndoIsSafe(action);
            if (!safety.Ok)
                return safety;

            MaintenanceRequest request = safety.Value;
            MaintenanceRequest backup = request.Clone();

            action.RestorePreviousState(request);
            FixStructuresAfterUndo(action, request);

            Result result = SaveOrRollback(request.Id, backup, "Undone: " + action.Description);
            if (result.Ok)
                undoHistory.Pop();                                

            return result;
        }

        private Result<MaintenanceRequest> CheckUndoIsSafe(AdminAction action)
        {
            MaintenanceRequest? request = FindRequest(action.RequestId);
            if (request == null)
                return Result<MaintenanceRequest>.Fail($"Cannot undo: the request no longer exists. {HistoryUnchangedText}");

            if (!action.MatchesResultingState(request))
                return Result<MaintenanceRequest>.Fail(
                    $"Cannot undo \"{action.Description}\" because the request has changed since "
                  + $"(it is now {request.Status}). {HistoryUnchangedText}");

            if (action.ActionType == AdminActionType.Reject && activeKeys.Contains(request))
                return Result<MaintenanceRequest>.Fail(
                    "Cannot undo the rejection because a newer active request for the same category, "
                  + $"building and room exists. {HistoryUnchangedText}");

            return Result<MaintenanceRequest>.Success(request);
        }

        private void FixStructuresAfterUndo(AdminAction action, MaintenanceRequest request)
        {
            switch (action.ActionType)
            {
                case AdminActionType.Approve:
                    RebuildReviewQueue();                            
                    break;

                case AdminActionType.Reject:
                    RebuildReviewQueue();
                    activeKeys.Add(request);                         
                    break;

                case AdminActionType.Assign:
                    if (action.ResultingTechnicianId is int technicianId)
                        RebuildTechnicianQueue(technicianId);
                    break;
            }
        }
    }
}
