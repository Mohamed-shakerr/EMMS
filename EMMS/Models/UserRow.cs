namespace EMMS
{
    /// <summary>
    /// A display-only line of the accounts table.
    /// </summary>
    public class UserRow
    {
        /// <summary>Gets or sets the account id (not shown, used to find the account).</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the role of the account.</summary>
        public Role Role { get; set; }

        /// <summary>Gets or sets the full name.</summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>Gets or sets the login name.</summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>Gets or sets "Administrator" or "Technician".</summary>
        public string RoleText { get; set; } = string.Empty;

        /// <summary>Gets or sets the technician's field of work.</summary>
        public string Specialty { get; set; } = string.Empty;

        /// <summary>Gets or sets the number of tasks waiting in a technician's queue.</summary>
        public int ActiveTasks { get; set; }
    }
}
