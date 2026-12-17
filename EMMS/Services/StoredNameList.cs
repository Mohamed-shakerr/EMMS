namespace EMMS
{
    public abstract class StoredNameList
    {
        private readonly string fileName;

        protected readonly List<string> Names;

        protected StoredNameList(string storageFileName, IEnumerable<string> defaultNames)
        {
            fileName = storageFileName;

            List<string>? stored = JsonStorage.Load<string>(fileName);
            if (stored == null)
            {
                stored = defaultNames.ToList();
                JsonStorage.Save(fileName, stored);
            }

            Names = stored;
        }

        public IReadOnlyList<string> GetAll()
        {
            return Names;
        }
        protected void Save()
        {
            JsonStorage.Save(fileName, Names);
        }
    }
}
