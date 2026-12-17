namespace EMMS
{
    public static class Session
    {
        private static User? currentUser;

        public static bool IsLoggedIn => currentUser != null;

        public static User CurrentUser =>
            currentUser ?? throw new InvalidOperationException("No user is logged in.");

        public static void Login(User user)
        {
            currentUser = user;
        }

        public static void Logout()
        {
            currentUser = null;
        }
    }
}
