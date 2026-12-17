namespace EMMS
{
    /// <summary>
    /// Questions about a status that several classes need to ask.
    /// </summary>
    public static class RequestStatusExtensions
    {
        /// <summary>
        /// An active request still needs work, so it blocks duplicate reports of the same problem.
        /// </summary>
        public static bool IsActive(this RequestStatus status)
        {
            return status is RequestStatus.Pending
                or RequestStatus.Approved
                or RequestStatus.Assigned
                or RequestStatus.InProgress;
        }

        /// <summary>
        /// True while the request belongs in a technician's task queue.
        /// </summary>
        public static bool IsOnTechnicianQueue(this RequestStatus status)
        {
            return status is RequestStatus.Assigned or RequestStatus.InProgress;
        }
    }
}
