namespace EMMS
{
    public class BuildingService : StoredNameList
    {
        private static readonly string[] DefaultBuildings =
        {
            "Building 1", "Building 2", "Building 3", "Building 4", "Building 5",
            "Building 6", "Building 7", "Building 8", "Building 9"
        };

        public BuildingService() : base("buildings.json", DefaultBuildings)
        {
        }
    }
}
