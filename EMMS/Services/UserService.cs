namespace EMMS
{
    public class UserService
    {
        private const string FileName = "users.json";
        private const string NoUserName = "-";

        private readonly List<User> users;

        private readonly HashMap<string, User> usersByUsername =
            new HashMap<string, User>(StringComparer.OrdinalIgnoreCase);


        public UserService()
        {
            users = LoadOrSeed();
            foreach (User user in users)
                usersByUsername[user.Username.Trim()] = user;
        }

        public User? GetByUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return null;

            return usersByUsername.TryGetValue(username.Trim(), out User? user) ? user : null;
        }

        public User? GetById(int id)
        {
            return users.FirstOrDefault(user => user.Id == id);
        }

        public string GetName(int? id)
        {
            if (id == null)
                return NoUserName;

            return GetById(id.Value)?.FullName ?? "Removed user";
        }

        public List<User> GetAllUsers()
        {
            return users
                .OrderBy(user => user.Role)
                .ThenBy(user => user.FullName)
                .ToList();
        }

        public List<User> GetTechnicians()
        {
            return users
                .Where(user => user.Role == Role.Technician)
                .OrderBy(user => user.FullName)
                .ToList();
        }
        public Result AddUser(string fullName, string username, string password, Role role, string specialty)
        {
            string name = fullName.Trim();
            string loginName = username.Trim();
            string userSpecialty = role == Role.Technician ? specialty.Trim() : string.Empty;

            string? validationError = ValidateNewUser(name, loginName, password, role, userSpecialty);
            if (validationError != null)
                return Result.Fail(validationError);

            string salt = PasswordHasher.GenerateSalt();
            User user = new User
            {
                Id = users.Count == 0 ? 1 : users.Max(existing => existing.Id) + 1,
                FullName = name,
                Username = loginName,
                PasswordSalt = salt,
                PasswordHash = PasswordHasher.Hash(password, salt),
                Role = role,
                Specialty = userSpecialty
            };

            users.Add(user);
            usersByUsername[loginName] = user;

            return SaveChanges(
                user,
                wasAdded: true,
                $"{role} \"{name}\" was added. Username: {loginName}",
                "The account could not be saved, so it was cancelled. ");
        }

        public Result AddInitialAdmin(string fullName, string username, string password)
        {
            if (users.Any(user => user.Role == Role.Admin))
                return Result.Fail("An administrator account already exists.");

            return AddUser(fullName, username, password, Role.Admin, string.Empty);
        }

        public Result DeleteUser(int userId, int loggedInUserId, bool hasActiveTasks)
        {
            User? user = GetById(userId);
            if (user == null)
                return Result.Fail("The account was not found.");

            if (userId == loggedInUserId)
                return Result.Fail("You cannot delete the account you are logged in with.");

            if (user.Role == Role.Admin && users.Count(existing => existing.Role == Role.Admin) <= 1)
                return Result.Fail("At least one administrator account must remain.");

            if (hasActiveTasks)
                return Result.Fail("This technician still has tasks in the queue. Wait until they are completed first.");

            users.Remove(user);
            usersByUsername.Remove(user.Username);

            return SaveChanges(
                user,
                wasAdded: false,
                $"The account of \"{user.FullName}\" was deleted.",
                "The account could not be deleted, so it was cancelled. ");
        }

        private Result SaveChanges(User user, bool wasAdded, string successMessage, string failureMessage)
        {
            try
            {
                JsonStorage.Save(FileName, users);
                return Result.Success(successMessage);
            }
            catch (Exception exception)
            {
                if (wasAdded)
                {
                    users.Remove(user);
                    usersByUsername.Remove(user.Username);
                }
                else
                {
                    users.Add(user);
                    usersByUsername[user.Username] = user;
                }

                return Result.Fail(failureMessage + exception.Message);
            }
        }

        private string? ValidateNewUser(string fullName, string username, string password, Role role, string specialty)
        {
            if (fullName.Length < AccountRules.MinFullNameLength)
                return $"Please enter the full name (at least {AccountRules.MinFullNameLength} characters).";

            if (username.Length < AccountRules.MinUsernameLength)
                return $"The username needs at least {AccountRules.MinUsernameLength} characters.";

            if (!username.All(IsAllowedUsernameCharacter))
                return "The username can only contain letters, digits, dot, dash and underscore.";

            if (GetByUsername(username) != null)
                return "This username is already used. Please choose another one.";

            if (password.Length < AccountRules.MinPasswordLength)
                return $"The password needs at least {AccountRules.MinPasswordLength} characters.";

            if (role == Role.Technician && specialty.Length == 0)
                return "Please choose the technician's specialty.";

            return null;
        }

        private static bool IsAllowedUsernameCharacter(char character)
        {
            return char.IsLetterOrDigit(character) || character is '.' or '-' or '_';
        }

        private static List<User> LoadOrSeed()
        {
            List<User>? stored = JsonStorage.Load<User>(FileName);
            if (stored == null)
            {
                stored = new List<User>();
                JsonStorage.Save(FileName, stored);
                return stored;
            }

            if (stored.RemoveAll(IsLegacyDemoAccount) > 0)
                JsonStorage.Save(FileName, stored);

            return stored;
        }

        private static bool IsLegacyDemoAccount(User user)
        {
            return (user.Id == 1 && user.Username == "admin" && user.FullName == "Mona Adel" && user.Role == Role.Admin)
                || (user.Id == 2 && user.Username == "tech1" && user.FullName == "Karim Fathy" && user.Role == Role.Technician)
                || (user.Id == 3 && user.Username == "tech2" && user.FullName == "Omar Said" && user.Role == Role.Technician);
        }
    }
}
