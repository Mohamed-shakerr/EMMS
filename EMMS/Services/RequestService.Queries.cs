namespace EMMS
{
    public partial class RequestService
    {
        /// <summary>HashMap lookup: finds a request by id, or returns null.</summary>
        public MaintenanceRequest? GetById(int requestId)
        {
            return FindRequest(requestId);
        }

        /// <summary>
        /// Returns the requests reported with the given university id or phone number, newest first.
        /// </summary>
        public List<RequestRow> GetForRequester(string contact)
        {
            string trimmedContact = contact.Trim();
            if (trimmedContact.Length == 0)
                return new List<RequestRow>();

            return requestsById.Values
                .Where(request => string.Equals(request.Requester.Contact, trimmedContact, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(request => request.CreatedAt)
                .Select(request => ToRow(request))
                .ToList();
        }

        /// <summary>Returns the pending requests, most urgent first (from the priority queue).</summary>
        public List<RequestRow> GetPendingReview()
        {
            reviewQueue.RemoveStaleFront(IsPending);

            return reviewQueue.GetIdsInPriorityOrder(IsPending)
                .Select(requestId => ToRow(requestsById[requestId]))
                .ToList();
        }

        /// <summary>Returns the most urgent pending request (Priority queue Peek), or null.</summary>
        public MaintenanceRequest? PeekNextPending()
        {
            reviewQueue.RemoveStaleFront(IsPending);

            int? nextId = reviewQueue.PeekNextId();
            return nextId.HasValue ? requestsById[nextId.Value] : null;
        }

        /// <summary>Returns the approved requests that wait for a technician, most urgent first.</summary>
        public List<RequestRow> GetApproved()
        {
            return requestsById.Values
                .Where(request => request.Status == RequestStatus.Approved)
                .OrderBy(request => (int)request.Priority)
                .ThenBy(request => request.CreatedAt)
                .Select(request => ToRow(request))
                .ToList();
        }

        /// <summary>Searches every request by text, status and/or building, newest first.</summary>
        public List<RequestRow> Search(string text, RequestStatus? status, string? building)
        {
            string searchText = text.Trim();
            IEnumerable<MaintenanceRequest> matches = requestsById.Values;

            if (status.HasValue)
                matches = matches.Where(request => request.Status == status.Value);

            if (!string.IsNullOrEmpty(building))
                matches = matches.Where(request => string.Equals(request.Building, building, StringComparison.OrdinalIgnoreCase));

            if (searchText.Length > 0)
                matches = matches.Where(request => ContainsText(request, searchText));

            return matches
                .OrderByDescending(request => request.CreatedAt)
                .Select(request => ToRow(request))
                .ToList();
        }

        /// <summary>Counts the requests of every given building for the administrator's dashboard.</summary>
        public List<BuildingSummary> GetBuildingSummaries(IEnumerable<string> buildings)
        {
            return buildings.Select(CreateBuildingSummary).ToList();
        }

        private BuildingSummary CreateBuildingSummary(string building)
        {
            List<MaintenanceRequest> inBuilding = requestsById.Values
                .Where(request => string.Equals(request.Building, building, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return new BuildingSummary(
                building,
                inBuilding.Count(request => request.Status == RequestStatus.Pending),
                inBuilding.Count(request => request.Status.IsOnTechnicianQueue() || request.Status == RequestStatus.Approved),
                inBuilding.Count(request => request.Status == RequestStatus.Completed),
                inBuilding.Count(request => request.Status.IsActive() && request.Priority == Priority.Emergency));
        }

        /// <summary>Returns the tasks of one technician in queue order (position 1 is the current task).</summary>
        public List<RequestRow> GetTechnicianTasks(int technicianId)
        {
            RemoveStaleTasks(technicianId);

            List<RequestRow> rows = new List<RequestRow>();
            int position = 1;
            foreach (int requestId in technicianQueues.GetIds(technicianId))
            {
                if (IsTaskOf(technicianId, requestId))
                    rows.Add(ToRow(requestsById[requestId], position++));
            }
            return rows;
        }

        /// <summary>Returns the tasks of every technician, grouped by technician.</summary>
        public List<RequestRow> GetAllTechnicianQueues()
        {
            List<RequestRow> rows = new List<RequestRow>();
            foreach (User technician in userService.GetTechnicians())
                rows.AddRange(GetTechnicianTasks(technician.Id));
            return rows;
        }

        /// <summary>Returns the number of tasks waiting in a technician's queue.</summary>
        public int GetActiveTaskCount(int technicianId)
        {
            RemoveStaleTasks(technicianId);
            return technicianQueues.GetIds(technicianId).Count(requestId => IsTaskOf(technicianId, requestId));
        }

        /// <summary>Returns the current task of a technician (LinkedQueue Peek), or null when the queue is empty.</summary>
        public MaintenanceRequest? GetCurrentTask(int technicianId)
        {
            RemoveStaleTasks(technicianId);

            int? currentId = technicianQueues.PeekFrontId(technicianId);
            return currentId.HasValue ? requestsById[currentId.Value] : null;
        }

        /// <summary>Counts all requests that have one of the given statuses.</summary>
        public int CountByStatus(params RequestStatus[] statuses)
        {
            return requestsById.Values.Count(request => statuses.Contains(request.Status));
        }

        /// <summary>Counts the requests of one technician that have one of the given statuses.</summary>
        public int CountForTechnician(int technicianId, params RequestStatus[] statuses)
        {
            return requestsById.Values.Count(
                request => request.AssignedTechnicianId == technicianId && statuses.Contains(request.Status));
        }

        private void RemoveStaleTasks(int technicianId)
        {
            technicianQueues.RemoveStaleFront(technicianId, requestId => IsTaskOf(technicianId, requestId));
        }

        private bool ContainsText(MaintenanceRequest request, string text)
        {
            return request.Id.ToString() == text
                || Contains(request.Title, text)
                || Contains(request.Description, text)
                || Contains(request.Building, text)
                || Contains(request.Room, text)
                || Contains(request.Category, text)
                || Contains(request.Requester.Name, text)
                || Contains(request.Requester.Contact, text)
                || Contains(request.Requester.Type.ToDisplayText(), text)
                || Contains(userService.GetName(request.AssignedTechnicianId), text);
        }

        private static bool Contains(string source, string text)
        {
            return source.Contains(text, StringComparison.OrdinalIgnoreCase);
        }

        private RequestRow ToRow(MaintenanceRequest request, int position = 0)
        {
            return new RequestRow
            {
                Position = position,
                Id = request.Id,
                Title = request.Title,
                Location = $"{request.Building} - {request.Room}",
                Category = request.Category,
                Priority = request.Priority,
                Status = request.Status,
                Requester = request.Requester.ToDisplayText(),
                Technician = userService.GetName(request.AssignedTechnicianId),
                Created = request.CreatedAt.ToString("yyyy-MM-dd HH:mm")
            };
        }
    }
}
