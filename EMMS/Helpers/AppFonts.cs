namespace EMMS
{
    /// <summary>
    /// The fonts of the NMU visual style (Segoe UI everywhere).
    /// </summary>
    public static class AppFonts
    {
        private const string FamilyName = "Segoe UI";

        /// <summary>Small helper text.</summary>
        public static readonly Font Small = new Font(FamilyName, 9F);

        /// <summary>Normal text and table cells.</summary>
        public static readonly Font Body = new Font(FamilyName, 10F);

        /// <summary>Field labels and table headers.</summary>
        public static readonly Font BodyBold = new Font(FamilyName, 10F, FontStyle.Bold);

        /// <summary>Text boxes and drop-down lists.</summary>
        public static readonly Font Input = new Font(FamilyName, 11F);

        /// <summary>Large text boxes on the login screen.</summary>
        public static readonly Font InputLarge = new Font(FamilyName, 13F);

        /// <summary>Section headings.</summary>
        public static readonly Font Heading = new Font(FamilyName, 12F, FontStyle.Bold);

        /// <summary>Title of a dialog window.</summary>
        public static readonly Font PageTitle = new Font(FamilyName, 24F, FontStyle.Bold);

        /// <summary>Big greeting on the home screens.</summary>
        public static readonly Font Hero = new Font(FamilyName, 28F, FontStyle.Bold);

        /// <summary>Title of the login screen.</summary>
        public static readonly Font LoginTitle = new Font(FamilyName, 32F, FontStyle.Bold);

        /// <summary>Main buttons.</summary>
        public static readonly Font ButtonPrimary = new Font(FamilyName, 12F, FontStyle.Bold);

        /// <summary>Other buttons.</summary>
        public static readonly Font ButtonSecondary = new Font(FamilyName, 11F);

        /// <summary>Sidebar buttons.</summary>
        public static readonly Font Nav = new Font(FamilyName, 13F);

        /// <summary>Title of the sidebar.</summary>
        public static readonly Font NavTitle = new Font(FamilyName, 16F, FontStyle.Bold);
    }
}
