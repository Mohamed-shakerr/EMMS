namespace EMMS
{
    /// <summary>
    /// A flat, display-only version of a request used to fill the tables.
    /// </summary>
    public class RequestRow
    {
        /// <summary>Gets or sets the place in a technician queue (0 when not in a queue).</summary>
        public int Position { get; set; }

        /// <summary>Gets or sets the request id.</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the title.</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Gets or sets "Building - Room".</summary>
        public string Location { get; set; } = string.Empty;

        /// <summary>Gets or sets the category.</summary>
        public string Category { get; set; } = string.Empty;

        /// <summary>Gets or sets the priority.</summary>
        public Priority Priority { get; set; }

        /// <summary>Gets or sets the status.</summary>
        public RequestStatus Status { get; set; }

        /// <summary>Gets or sets the name of the person who reported the problem.</summary>
        public string Requester { get; set; } = string.Empty;

        /// <summary>Gets or sets the name of the assigned technician.</summary>
        public string Technician { get; set; } = string.Empty;

        /// <summary>Gets or sets the submission date as text.</summary>
        public string Created { get; set; } = string.Empty;
    }
}
