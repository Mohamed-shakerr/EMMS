namespace EMMS
{
    public partial class RequestService
    {

        public Result Submit(RequesterInfo requester, string title, string description, string category,
                             string building, string room, Priority priority)
        {
            RequesterInfo cleanRequester = new RequesterInfo
            {
                Name = requester.Name.Trim(),
                Type = requester.Type,
                Contact = requester.Contact.Trim()
            };
            title = title.Trim();
            description = description.Trim();
            category = category.Trim();
            building = building.Trim();
            room = room.Trim();

            string? validationError = ValidateRequester(cleanRequester)
                ?? ValidateProblem(title, description, category, building, room);
            if (validationError != null)
                return Result.Fail(validationError);

            if (activeKeys.Contains(building, room, category))      
                return Result.Fail("An active request for this category in the same building and room already exists. "
                                 + "You can submit a new one after it is completed or rejected.");

            MaintenanceRequest request = new MaintenanceRequest
            {
                Id = requestsById.Count == 0 ? 1 : requestsById.Keys.Max() + 1,
                Title = title,
                Description = description,
                Category = category,
                Building = building,
                Room = room,
                Priority = priority,
                Status = RequestStatus.Pending,
                Requester = cleanRequester,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            requestsById[request.Id] = request;                    
            activeKeys.Add(request);                               
            reviewQueue.Enqueue(request);                           

            return SaveOrRollback(request.Id, null, $"Request #{request.Id} was submitted successfully.");
        }

        public Result Approve(int requestId, string note)
        {
            Result<MaintenanceRequest> lookup = FindRequestInStatus(requestId, RequestStatus.Pending, "approved");
            if (!lookup.Ok)
                return lookup;

            MaintenanceRequest request = lookup.Value;
            return ExecuteUndoableAction(
                request,
                AdminActionType.Approve,
                $"Approve request #{request.Id} \"{request.Title}\"",
                () =>
                {
                    request.Status = RequestStatus.Approved;
                    request.AdminNote = note.Trim();
                    request.UpdatedAt = DateTime.Now;
                    reviewQueue.RemoveStaleFront(IsPending);
                },
                $"Request #{request.Id} was approved.");
        }
        public Result Reject(int requestId, string reason)
        {
            string trimmedReason = reason.Trim();
            if (trimmedReason.Length == 0)
                return Result.Fail("Please write the reason for rejecting this request.");

            Result<MaintenanceRequest> lookup = FindRequestInStatus(requestId, RequestStatus.Pending, "rejected");
            if (!lookup.Ok)
                return lookup;

            MaintenanceRequest request = lookup.Value;
            return ExecuteUndoableAction(
                request,
                AdminActionType.Reject,
                $"Reject request #{request.Id} \"{request.Title}\"",
                () =>
                {
                    request.Status = RequestStatus.Rejected;
                    request.AdminNote = trimmedReason;
                    request.UpdatedAt = DateTime.Now;
                    activeKeys.Remove(request);                     
                    reviewQueue.RemoveStaleFront(IsPending);
                },
                $"Request #{request.Id} was rejected.");
        }

        public Result Assign(int requestId, int technicianId)
        {
            Result<MaintenanceRequest> lookup = FindRequestInStatus(requestId, RequestStatus.Approved, "assigned");
            if (!lookup.Ok)
                return lookup;

            User? technician = userService.GetById(technicianId);
            if (technician == null || technician.Role != Role.Technician)
                return Result.Fail("Please choose a valid technician.");

            MaintenanceRequest request = lookup.Value;
            return ExecuteUndoableAction(
                request,
                AdminActionType.Assign,
                $"Assign request #{request.Id} \"{request.Title}\" to {technician.FullName}",
                () =>
                {
                    request.Status = RequestStatus.Assigned;
                    request.AssignedTechnicianId = technicianId;
                    request.AssignedAt = DateTime.Now;
                    request.UpdatedAt = DateTime.Now;
                    technicianQueues.Enqueue(technicianId, request.Id);   // LinkedQueue Enqueue
                },
                $"Request #{request.Id} was assigned to {technician.FullName}.");
        }

        private Result ExecuteUndoableAction(MaintenanceRequest request, AdminActionType actionType,
                                             string description, Action applyChange, string successMessage)
        {
            MaintenanceRequest backup = request.Clone();
            AdminAction action = new AdminAction(actionType, request, description);

            applyChange();
            action.RecordResult(request);

            Result result = SaveOrRollback(request.Id, backup, successMessage);
            if (result.Ok)
                undoHistory.Push(action);                           // LinkedStack Push

            return result;
        }

        private static string? ValidateRequester(RequesterInfo requester)
        {
            if (requester.Name.Length < RequestRules.MinNameLength)
                return $"Please enter your full name (at least {RequestRules.MinNameLength} characters).";

            if (requester.Contact.Length < RequestRules.MinContactLength)
                return "Please enter your university ID or phone number. You will need it to follow your request.";

            return null;
        }

        private static string? ValidateProblem(string title, string description, string category,
                                               string building, string room)
        {
            if (title.Length < RequestRules.MinTitleLength)
                return $"Please enter a title (at least {RequestRules.MinTitleLength} characters).";

            if (description.Length < RequestRules.MinDescriptionLength)
                return $"Please describe the problem (at least {RequestRules.MinDescriptionLength} characters).";

            if (category.Length == 0)
                return "Please choose a category.";

            if (building.Length == 0)
                return "Please enter the building.";

            if (room.Length == 0)
                return "Please enter the room.";

            return null;
        }
    }
}
