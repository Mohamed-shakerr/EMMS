namespace EMMS
{
    /// <summary>
    /// Life cycle of a request:
    /// Pending, then Approved or Rejected; Approved, then Assigned, then InProgress, then Completed.
    /// </summary>
    public enum RequestStatus
    {
        /// <summary>Waiting for the administrator's decision.</summary>
        Pending,

        /// <summary>Accepted by the administrator, waiting for a technician.</summary>
        Approved,

        /// <summary>Refused by the administrator.</summary>
        Rejected,

        /// <summary>Given to a technician who has not started yet.</summary>
        Assigned,

        /// <summary>The technician is working on it.</summary>
        InProgress,

        /// <summary>Finished by the technician.</summary>
        Completed
    }
}
