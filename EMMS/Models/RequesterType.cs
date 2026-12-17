namespace EMMS
{
    /// <summary>
    /// Who reported a problem. These people do not have accounts.
    /// </summary>
    public enum RequesterType
    {
        /// <summary>A university student.</summary>
        Student,

        /// <summary>A teaching assistant.</summary>
        TeachingAssistant,

        /// <summary>A doctor (faculty member).</summary>
        Doctor,

        /// <summary>An administrative or service staff member.</summary>
        Staff
    }

    /// <summary>
    /// Readable names for <see cref="RequesterType"/>.
    /// </summary>
    public static class RequesterTypeExtensions
    {
        /// <summary>Returns the text shown to the user, for example "Teaching Assistant".</summary>
        public static string ToDisplayText(this RequesterType type)
        {
            switch (type)
            {
                case RequesterType.TeachingAssistant: return "Teaching Assistant";
                case RequesterType.Staff: return "Staff Member";
                default: return type.ToString();
            }
        }
    }
}
