namespace EMMS
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetHighDpiMode(HighDpiMode.SystemAware);

            AppServices? services = TryCreateServices();
            if (services == null)
                return;

            RunSessions(services);
        }


        private static AppServices? TryCreateServices()
        {
            try
            {
                return AppServices.Create();
            }
            catch (Exception exception)
            {
                MessageDialog.ShowError(
                    null,
                    "The data files could not be loaded:\n\n" + exception.Message +
                    "\n\nNo file was changed. Fix or delete the file in the DataFiles folder " +
                    "(next to EMMS.exe) and start the program again.",
                    "Data Error");
                return null;
            }
        }


        private static void RunSessions(AppServices services)
        {
            while (ShowLogin(services))
            {
                using (Form home = CreateHomeForm(services))
                {
                    Application.Run(home);
                }

                if (Session.IsLoggedIn)
                    return;
            }
        }

        private static bool ShowLogin(AppServices services)
        {
            using (LoginForm login = new LoginForm(services))
            {
                return login.ShowDialog() == DialogResult.OK;
            }
        }

        private static Form CreateHomeForm(AppServices services)
        {
            switch (Session.CurrentUser.Role)
            {
                case Role.Admin:
                    return new AdminHomeForm(services);
                case Role.Technician:
                    return new TechnicianHomeForm(services);
                default:
                    throw new InvalidOperationException("This role has no home screen.");
            }
        }
    }
}
