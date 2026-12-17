namespace EMMS
{
    public class MaintenanceRequest
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public string Building { get; set; } = string.Empty;

        public string Room { get; set; } = string.Empty;

        public Priority Priority { get; set; }

        public RequestStatus Status { get; set; }

        public RequesterInfo Requester { get; set; } = new RequesterInfo();

        public int? AssignedTechnicianId { get; set; }

        public string AdminNote { get; set; } = string.Empty;

        public string TechnicianNote { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime? AssignedAt { get; set; }

        public DateTime UpdatedAt { get; set; }


        public MaintenanceRequest Clone()
        {
            return (MaintenanceRequest)MemberwiseClone();
        }
    }
}
