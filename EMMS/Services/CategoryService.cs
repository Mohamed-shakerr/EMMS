namespace EMMS
{
    public class CategoryService : StoredNameList
    {
        private const int MinNameLength = 2;
        private const int MaxNameLength = 40;

        private static readonly string[] DefaultCategories =
        {
            "Electrical", "Plumbing", "HVAC / Air conditioning", "Furniture", "IT / Network", "Other"
        };

        public static int MaxLength => MaxNameLength;

        public CategoryService() : base("categories.json", DefaultCategories)
        {
        }

        public Result Add(string name)
        {
            string categoryName = name.Trim();

            if (categoryName.Length < MinNameLength)
                return Result.Fail($"Please enter a category name (at least {MinNameLength} characters).");

            if (categoryName.Length > MaxNameLength)
                return Result.Fail($"The category name is too long (at most {MaxNameLength} characters).");

            if (Names.Any(existing => string.Equals(existing, categoryName, StringComparison.OrdinalIgnoreCase)))
                return Result.Fail("This category already exists.");

            Names.Add(categoryName);

            try
            {
                Save();
                return Result.Success($"Category \"{categoryName}\" was added.");
            }
            catch (Exception exception)
            {
                Names.Remove(categoryName);
                return Result.Fail("The category could not be saved, so it was cancelled. " + exception.Message);
            }
        }
    }
}
