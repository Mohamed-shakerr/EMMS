namespace EMMS
{
    public static class SeedData
    {
        private const int FirstTechnicianId = 2;
        private const int SecondTechnicianId = 3;

        private static readonly RequesterInfo FirstStudent = new RequesterInfo
        {
            Name = "Youssef Ali", Type = RequesterType.Student, Contact = "20231001"
        };

        private static readonly RequesterInfo SecondStudent = new RequesterInfo
        {
            Name = "Nour Khaled", Type = RequesterType.Student, Contact = "20231002"
        };

        private static readonly RequesterInfo Doctor = new RequesterInfo
        {
            Name = "Hala Mostafa", Type = RequesterType.Doctor, Contact = "DR-014"
        };

        private static readonly RequesterInfo TeachingAssistant = new RequesterInfo
        {
            Name = "Sara Hamed", Type = RequesterType.TeachingAssistant, Contact = "TA-007"
        };

        public static List<MaintenanceRequest> CreateRequests()
        {
            DateTime now = DateTime.Now;

            return new List<MaintenanceRequest>
            {
                CreateRequest(1, "Sparking wall socket", "A wall socket in the lab sparks when a device is plugged in. Fire risk.",
                    "Electrical", "Building 1", "E-201", Priority.Emergency, RequestStatus.Pending, FirstStudent, now.AddHours(-2)),
                CreateRequest(2, "Air conditioner not cooling", "The AC in the lecture room blows warm air.",
                    "HVAC / Air conditioning", "Building 5", "B-105", Priority.High, RequestStatus.Pending, SecondStudent, now.AddHours(-30)),
                CreateRequest(3, "Broken chairs in reading hall", "Six chairs in the reading hall are broken.",
                    "Furniture", "Building 7", "Reading Hall", Priority.Medium, RequestStatus.Pending, TeachingAssistant, now.AddHours(-50)),
                CreateRequest(4, "Projector does not connect", "The HDMI port of the projector is not detected.",
                    "IT / Network", "Building 6", "S-310", Priority.Low, RequestStatus.Pending, FirstStudent, now.AddHours(-70)),

                CreateRequest(5, "Water leak under sink", "Constant water leak under the restroom sink.",
                    "Plumbing", "Building 3", "M-014", Priority.Medium, RequestStatus.Approved, SecondStudent, now.AddHours(-96),
                    adminNote: "Approved. A plumber is needed."),

                CreateRequest(6, "Flickering corridor lights", "The lights in the corridor flicker all day.",
                    "Electrical", "Building 2", "CS-220", Priority.High, RequestStatus.Assigned, Doctor, now.AddHours(-60),
                    technicianId: FirstTechnicianId, assignedAt: now.AddHours(-20), adminNote: "Approved and assigned."),
                CreateRequest(7, "Blocked floor drain in lab", "Water collects around the floor drain.",
                    "Plumbing", "Building 6", "S-120", Priority.Medium, RequestStatus.InProgress, FirstStudent, now.AddHours(-100),
                    technicianId: SecondTechnicianId, assignedAt: now.AddHours(-40), adminNote: "Approved and assigned."),
                CreateRequest(10, "Fan not working", "The ventilation fan in the lab stopped working.",
                    "HVAC / Air conditioning", "Building 1", "E-110", Priority.High, RequestStatus.Assigned, FirstStudent, now.AddHours(-55),
                    technicianId: SecondTechnicianId, assignedAt: now.AddHours(-20), adminNote: "Approved and assigned."),

                CreateRequest(8, "Replace burnt-out lights", "Three ceiling lights are not working.",
                    "Electrical", "Building 7", "L-02", Priority.Low, RequestStatus.Completed, SecondStudent, now.AddHours(-200),
                    technicianId: FirstTechnicianId, assignedAt: now.AddHours(-150), updatedAt: now.AddHours(-120),
                    adminNote: "Approved and assigned.", technicianNote: "Replaced all three lights."),
                CreateRequest(9, "Repaint classroom wall", "Request to repaint the wall of a classroom.",
                    "Other", "Building 5", "B-201", Priority.Low, RequestStatus.Rejected, Doctor, now.AddHours(-150),
                    adminNote: "Rejected: cosmetic work, not a maintenance problem.")
            };
        }

        private static MaintenanceRequest CreateRequest(
            int id, string title, string description, string category, string building, string room,
            Priority priority, RequestStatus status, RequesterInfo requester, DateTime createdAt,
            int? technicianId = null, DateTime? assignedAt = null, DateTime? updatedAt = null,
            string adminNote = "", string technicianNote = "")
        {
            return new MaintenanceRequest
            {
                Id = id,
                Title = title,
                Description = description,
                Category = category,
                Building = building,
                Room = room,
                Priority = priority,
                Status = status,
                Requester = requester,
                AssignedTechnicianId = technicianId,
                AdminNote = adminNote,
                TechnicianNote = technicianNote,
                CreatedAt = createdAt,
                AssignedAt = assignedAt,
                UpdatedAt = updatedAt ?? createdAt
            };
        }
    }
}
