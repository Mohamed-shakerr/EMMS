namespace EMMS
{
    /// <summary>
    /// The numbers shown on the dashboard card of one building.
    /// </summary>
    /// <param name="Building">The building name.</param>
    /// <param name="Pending">Requests waiting for the administrator.</param>
    /// <param name="InProgress">Requests that are approved, assigned or being worked on.</param>
    /// <param name="Completed">Finished requests.</param>
    /// <param name="Emergencies">Active requests with Emergency priority.</param>
    public record BuildingSummary(string Building, int Pending, int InProgress, int Completed, int Emergencies);
}
