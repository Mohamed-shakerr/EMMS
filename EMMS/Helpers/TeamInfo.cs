namespace EMMS
{
    public static class TeamInfo
    {
        public static readonly string[] TeamMembers =
        {
            "Mohamed Shaker Nasr",
            "Abdelsalam Mohamed Gouda",
            "Osama Mohamed Gouda",
            "Omar Mohamed Mostafa",
            "Omar Abdelrahim Mabrouk"
        };
        public static string FormatTeam()
        {
            return string.Join(Environment.NewLine, TeamMembers);
        }
    }
}
