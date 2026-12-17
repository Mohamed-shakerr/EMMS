namespace EMMS
{
    /// <summary>
    /// A person who can log in to the system.
    /// </summary>
    public class User
    {
        /// <summary>Gets or sets the unique identifier.</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the full name shown in the screens.</summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>Gets or sets the login name.</summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>Gets or sets the random salt (Base64). Passwords themselves are never stored.</summary>
        public string PasswordSalt { get; set; } = string.Empty;

        /// <summary>Gets or sets the PBKDF2 hash of the password (Base64).</summary>
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>Gets or sets the role that decides which screens the user sees.</summary>
        public Role Role { get; set; }

        /// <summary>Gets or sets the technician's field of work (empty for other roles).</summary>
        public string Specialty { get; set; } = string.Empty;
    }
}
