namespace EMMS
{
    /// <summary>
    /// Urgency of a request. The numeric value is the rank used by the review queue:
    /// a lower number is more urgent.
    /// </summary>
    public enum Priority
    {
        /// <summary>Danger to people or total loss of service.</summary>
        Emergency = 0,

        /// <summary>Important problem that should be solved soon.</summary>
        High = 1,

        /// <summary>Normal problem.</summary>
        Medium = 2,

        /// <summary>Minor problem.</summary>
        Low = 3
    }
}
