namespace EMMS
{
    /// <summary>
    /// Who reported a problem. The contact (university id or phone) is also the key
    /// the person uses later to follow their requests.
    /// </summary>
    public class RequesterInfo
    {
        /// <summary>Gets or sets the full name.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Gets or sets whether the person is a student, doctor, ...</summary>
        public RequesterType Type { get; set; }

        /// <summary>Gets or sets the university id or phone number.</summary>
        public string Contact { get; set; } = string.Empty;

        /// <summary>Returns the name with the type, for example "Nour Khaled (Student)".</summary>
        public string ToDisplayText()
        {
            return $"{Name} ({Type.ToDisplayText()})";
        }
    }
}
