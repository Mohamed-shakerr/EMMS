namespace EMMS
{
    public class AppServices
    {
        public UserService Users { get; }

        public RequestService Requests { get; }

        public AuthService Auth { get; }

        public CategoryService Categories { get; }

        public BuildingService Buildings { get; }

        private AppServices(UserService users, RequestService requests, AuthService auth,
                            CategoryService categories, BuildingService buildings)
        {
            Users = users;
            Requests = requests;
            Auth = auth;
            Categories = categories;
            Buildings = buildings;
        }

        public static AppServices Create()
        {
            UserService users = new UserService();
            RequestService requests = new RequestService(users);
            AuthService auth = new AuthService(users);
            CategoryService categories = new CategoryService();
            BuildingService buildings = new BuildingService();
            return new AppServices(users, requests, auth, categories, buildings);
        }
    }
}
