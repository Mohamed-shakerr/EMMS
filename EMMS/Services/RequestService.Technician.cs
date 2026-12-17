namespace EMMS
{
    public partial class RequestService
    {
        /// <summary>
        /// The technician starts the task at the front of their queue. Other tasks cannot be started.
        /// </summary>
        public Result StartTask(int technicianId, int requestId)
        {
            Result<MaintenanceRequest> lookup = FindCurrentTask(technicianId, requestId);
            if (!lookup.Ok)
                return lookup;

            MaintenanceRequest task = lookup.Value;
            if (task.Status != RequestStatus.Assigned)
                return Result.Fail($"This task cannot be started because it is {task.Status}.");

            return ChangeTask(task, () => task.Status = RequestStatus.InProgress, $"Task #{task.Id} is now in progress.");
        }

        /// <summary>
        /// The technician finishes the task at the front of their queue and writes a note.
        /// </summary>
        public Result CompleteTask(int technicianId, int requestId, string note)
        {
            Result<MaintenanceRequest> lookup = FindCurrentTask(technicianId, requestId);
            if (!lookup.Ok)
                return lookup;

            MaintenanceRequest task = lookup.Value;
            if (task.Status != RequestStatus.InProgress)
                return Result.Fail("Please start the task before completing it.");

            string trimmedNote = note.Trim();
            if (trimmedNote.Length == 0)
                return Result.Fail("Please write a completion note.");

            return ChangeTask(
                task,
                () =>
                {
                    task.Status = RequestStatus.Completed;
                    task.TechnicianNote = trimmedNote;
                    activeKeys.Remove(task);                        // HashedSet Remove: no longer active
                    technicianQueues.DequeueFront(technicianId);    // LinkedQueue Dequeue: the task leaves the line
                },
                $"Task #{task.Id} was completed.");
        }

        /// <summary>
        /// Forgets the task queue of a technician whose account was deleted.
        /// </summary>
        public void RemoveTechnician(int technicianId)
        {
            technicianQueues.Remove(technicianId);
        }

        /// <summary>
        /// Finds the technician's current task and checks that it is the one the technician chose.
        /// </summary>
        private Result<MaintenanceRequest> FindCurrentTask(int technicianId, int requestId)
        {
            MaintenanceRequest? currentTask = GetCurrentTask(technicianId);
            if (currentTask == null)
                return Result<MaintenanceRequest>.Fail("Your task queue is empty.");

            if (currentTask.Id != requestId)
                return Result<MaintenanceRequest>.Fail(
                    $"Only the first task in your queue (#{currentTask.Id}) can be worked on.");

            return Result<MaintenanceRequest>.Success(currentTask);
        }

        private Result ChangeTask(MaintenanceRequest task, Action applyChange, string successMessage)
        {
            MaintenanceRequest backup = task.Clone();

            applyChange();
            task.UpdatedAt = DateTime.Now;

            return SaveOrRollback(task.Id, backup, successMessage);
        }
    }
}
