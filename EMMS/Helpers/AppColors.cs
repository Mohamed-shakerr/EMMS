namespace EMMS
{
    public static class AppColors
    {
        public static readonly Color Navy = Color.FromArgb(27, 42, 74);

        public static readonly Color Crimson = Color.FromArgb(139, 0, 0);

        public static readonly Color CrimsonDark = Color.FromArgb(100, 0, 0);

        public static readonly Color Background = Color.FromArgb(248, 249, 250);

        public static readonly Color Surface = Color.White;

        public static readonly Color Gray = Color.FromArgb(108, 117, 125);

        public static readonly Color Field = Color.FromArgb(240, 242, 245);

        public static readonly Color Disabled = Color.FromArgb(225, 228, 233);

        public static readonly Color Selection = Color.FromArgb(220, 228, 242);

        public static readonly Color RowAlternate = Color.FromArgb(245, 247, 250);

        public static readonly Color NavSeparator = Color.FromArgb(50, 70, 110);

        public static readonly Color NavHover = Color.FromArgb(35, 50, 85);

        public static readonly Color NavPressed = Color.FromArgb(40, 55, 90);

        public static readonly Color NavFooterText = Color.FromArgb(120, 140, 170);

        public static readonly Color LogoutText = Color.FromArgb(255, 200, 200);

        public static readonly Color LoginSubtitle = Color.FromArgb(255, 220, 200);

        public static readonly Color LoginFootnote = Color.FromArgb(200, 160, 160);

        public static readonly Color Success = Color.FromArgb(39, 174, 96);

        public static readonly Color Warning = Color.FromArgb(243, 156, 18);

        public static readonly Color Danger = Color.FromArgb(231, 76, 60);

        private static readonly Color Gold = Color.FromArgb(201, 162, 39);
        private static readonly Color Slate = Color.FromArgb(52, 73, 94);


        public static Color ForStatus(RequestStatus status)
        {
            switch (status)
            {
                case RequestStatus.Pending: return Warning;
                case RequestStatus.Approved: return Navy;
                case RequestStatus.Rejected: return Crimson;
                case RequestStatus.Assigned: return Slate;
                case RequestStatus.InProgress: return Gold;
                default: return Success;
            }
        }


        public static Color ForPriority(Priority priority)
        {
            switch (priority)
            {
                case Priority.Emergency: return Crimson;
                case Priority.High: return Danger;
                case Priority.Medium: return Warning;
                default: return Gray;
            }
        }
    }
}
