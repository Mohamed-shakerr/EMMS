namespace EMMS
{
    /// <summary>
    /// The two kinds of people who log in. Students, teaching assistants, doctors and staff
    /// do not need an account: they report problems without logging in.
    /// </summary>
    public enum Role
    {
        /// <summary>Reviews requests, assigns technicians and can undo decisions.</summary>
        Admin,

        /// <summary>Works on the tasks assigned by the administrator.</summary>
        Technician
    }
}
