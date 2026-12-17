namespace EMMS
{
    public class AuthService
    {
        private const int MaxFailedAttempts = 5;
        private static readonly TimeSpan LockoutDuration = TimeSpan.FromSeconds(30);

        private readonly UserService userService;
        private int failedAttempts;
        private DateTime lockoutUntilUtc = DateTime.MinValue;

        public AuthService(UserService users)
        {
            userService = users;
        }

        public Result Login(string username, string password)
        {
            DateTime now = DateTime.UtcNow;
            if (now < lockoutUntilUtc)
            {
                int secondsRemaining = (int)Math.Ceiling((lockoutUntilUtc - now).TotalSeconds);
                return Result.Fail($"Too many failed attempts. Try again in {secondsRemaining} seconds.");
            }

            User? user = userService.GetByUsername(username);

            bool isCorrect = user != null
                && PasswordHasher.Verify(password, user.PasswordSalt, user.PasswordHash);

            if (!isCorrect || user == null)
            {
                failedAttempts++;
                if (failedAttempts >= MaxFailedAttempts)
                {
                    failedAttempts = 0;
                    lockoutUntilUtc = now.Add(LockoutDuration);
                    return Result.Fail("Too many failed attempts. Please wait 30 seconds before trying again.");
                }

                return Result.Fail("Invalid username or password. Please try again.");
            }

            failedAttempts = 0;
            Session.Login(user);
            return Result.Success();
        }
    }
}
