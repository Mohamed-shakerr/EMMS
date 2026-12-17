namespace EMMS
{
    public class TechnicianTaskQueues
    {
        private readonly HashMap<int, LinkedQueue<int>> queuesByTechnician = new HashMap<int, LinkedQueue<int>>();

        public void Clear()
        {
            queuesByTechnician.Clear();
        }

        public void Rebuild(int technicianId, IEnumerable<MaintenanceRequest> tasks)
        {
            LinkedQueue<int> queue = new LinkedQueue<int>();
            foreach (MaintenanceRequest task in tasks.OrderBy(t => t.AssignedAt).ThenBy(t => t.Id))
                queue.Enqueue(task.Id);

            queuesByTechnician.Set(technicianId, queue);
        }

        public void Enqueue(int technicianId, int requestId)
        {
            GetOrCreateQueue(technicianId).Enqueue(requestId);
        }
        public int? PeekFrontId(int technicianId)
        {
            return GetOrCreateQueue(technicianId).TryPeek(out int requestId) ? requestId : null;
        }

        public void DequeueFront(int technicianId)
        {
            GetOrCreateQueue(technicianId).Dequeue();
        }

        public IEnumerable<int> GetIds(int technicianId)
        {
            return GetOrCreateQueue(technicianId);
        }

        public void RemoveStaleFront(int technicianId, Func<int, bool> isStillValid)
        {
            LinkedQueue<int> queue = GetOrCreateQueue(technicianId);
            while (queue.TryPeek(out int requestId) && !isStillValid(requestId))
                queue.Dequeue();
        }

        public void Remove(int technicianId)
        {
            queuesByTechnician.Remove(technicianId);
        }

        private LinkedQueue<int> GetOrCreateQueue(int technicianId)
        {
            if (!queuesByTechnician.TryGetValue(technicianId, out LinkedQueue<int>? queue))
            {
                queue = new LinkedQueue<int>();
                queuesByTechnician.Set(technicianId, queue);
            }
            return queue;
        }
    }
}