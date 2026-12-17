namespace EMMS
{
    public class ActiveRequestKeys
    {
        private readonly record struct RequestKey(string Building, string Room, string Category);

        private readonly HashedSet<RequestKey> keys = new HashedSet<RequestKey>();

        public void Rebuild(IEnumerable<MaintenanceRequest> activeRequests)
        {
            keys.Clear();
            foreach (MaintenanceRequest request in activeRequests)
                Add(request);
        }

        public bool Contains(string building, string room, string category)
        {
            return keys.Contains(MakeKey(building, room, category));
        }

        public bool Contains(MaintenanceRequest request)
        {
            return keys.Contains(KeyOf(request));
        }

        public void Add(MaintenanceRequest request)
        {
            keys.Add(KeyOf(request));
        }

        public void Remove(MaintenanceRequest request)
        {
            keys.Remove(KeyOf(request));
        }

        private static RequestKey KeyOf(MaintenanceRequest request)
        {
            return MakeKey(request.Building, request.Room, request.Category);
        }

        private static RequestKey MakeKey(string building, string room, string category)
        {
            return new RequestKey(
                building.Trim().ToLowerInvariant(),
                room.Trim().ToLowerInvariant(),
                category.Trim().ToLowerInvariant());
        }
    }
}
