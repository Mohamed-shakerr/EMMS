using System.Text;

namespace EMMS
{
    public static class RequestFormatter
    {
        private const string DateFormat = "yyyy-MM-dd HH:mm";

        public static string Describe(MaintenanceRequest? request, UserService userService)
        {
            if (request == null)
                return "Request not found.";

            StringBuilder text = new StringBuilder();
            text.AppendLine($"Request #{request.Id}");
            text.AppendLine(request.Title);
            text.AppendLine();
            text.AppendLine(request.Description);
            text.AppendLine();
            text.AppendLine($"Status: {request.Status}");
            text.AppendLine($"Priority: {request.Priority}");
            text.AppendLine($"Category: {request.Category}");
            text.AppendLine($"Location: {request.Building} - {request.Room}");
            text.AppendLine($"Submitted by: {request.Requester.ToDisplayText()}");
            text.AppendLine($"Contact: {request.Requester.Contact}");
            text.AppendLine($"Submitted on: {request.CreatedAt.ToString(DateFormat)}");
            text.AppendLine($"Last update: {request.UpdatedAt.ToString(DateFormat)}");
            text.AppendLine($"Technician: {userService.GetName(request.AssignedTechnicianId)}");

            AppendNote(text, "Administrator note:", request.AdminNote);
            AppendNote(text, "Technician note:", request.TechnicianNote);
            return text.ToString();
        }

        private static void AppendNote(StringBuilder text, string heading, string note)
        {
            if (string.IsNullOrWhiteSpace(note))
                return;

            text.AppendLine();
            text.AppendLine(heading);
            text.AppendLine(note);
        }
    }
}
