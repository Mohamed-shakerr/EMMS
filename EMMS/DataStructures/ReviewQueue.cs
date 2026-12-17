namespace EMMS
{
    public class ReviewQueue
    {
        private readonly record struct Entry(int RequestId, int Rank, DateTime CreatedAt);

        private readonly MinHeap<Entry> heap = new MinHeap<Entry>(CompareEntries);

        public void Rebuild(IEnumerable<MaintenanceRequest> pendingRequests)
        {
            heap.Clear();
            foreach (MaintenanceRequest request in pendingRequests)
                Enqueue(request);
        }

        public void Enqueue(MaintenanceRequest request)
        {
            heap.Enqueue(new Entry(request.Id, (int)request.Priority, request.CreatedAt));
        }
        public void RemoveStaleFront(Func<int, bool> isStillPending)
        {
            while (heap.TryPeek(out Entry front) && !isStillPending(front.RequestId))
                heap.Dequeue();
        }

        public int? PeekNextId()
        {
            return heap.TryPeek(out Entry front) ? front.RequestId : null;
        }

        public List<int> GetIdsInPriorityOrder(Func<int, bool> isStillPending)
        {
            MinHeap<Entry> copy = heap.Clone();

            List<int> ids = new List<int>();
            while (copy.Count > 0)
            {
                Entry entry = copy.Dequeue();
                if (isStillPending(entry.RequestId))
                    ids.Add(entry.RequestId);
            }
            return ids;
        }

        private static int CompareEntries(Entry first, Entry second)
        {
            int byRank = first.Rank.CompareTo(second.Rank);
            if (byRank != 0)
                return byRank;

            int byTime = first.CreatedAt.CompareTo(second.CreatedAt);
            if (byTime != 0)
                return byTime;

            return first.RequestId.CompareTo(second.RequestId);
        }
    }
}