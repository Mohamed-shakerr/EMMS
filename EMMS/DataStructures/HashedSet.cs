namespace EMMS
{
    public class HashedSet<T> where T : notnull
    {
        private readonly HashMap<T, bool> table = new HashMap<T, bool>();

        public int Count => table.Count;

        public bool Add(T item)
        {
            if (table.ContainsKey(item))
                return false;

            table.Set(item, true);
            return true;
        }

        public bool Contains(T item)
        {
            return table.ContainsKey(item);
        }

        public bool Remove(T item)
        {
            return table.Remove(item);
        }

        public void Clear()
        {
            table.Clear();
        }
    }
}
