using System.Diagnostics.CodeAnalysis;

namespace EMMS
{
    public class HashMap<TKey, TValue> where TKey : notnull
    {
        private const int InitialBucketCount = 16;

        private sealed class Entry
        {
            public Entry(TKey key, TValue value, Entry? next)
            {
                Key = key;
                Value = value;
                Next = next;
            }

            public TKey Key { get; }

            public TValue Value { get; set; }

            public Entry? Next { get; set; }
        }

        private readonly IEqualityComparer<TKey> comparer;
        private Entry?[] buckets = new Entry?[InitialBucketCount];

        public HashMap(IEqualityComparer<TKey>? keyComparer = null)
        {
            comparer = keyComparer ?? EqualityComparer<TKey>.Default;
        }

        public int Count { get; private set; }

        public IEnumerable<TKey> Keys
        {
            get
            {
                foreach (Entry? head in buckets)
                {
                    for (Entry? entry = head; entry != null; entry = entry.Next)
                        yield return entry.Key;
                }
            }
        }
        public IEnumerable<TValue> Values
        {
            get
            {
                foreach (Entry? head in buckets)
                {
                    for (Entry? entry = head; entry != null; entry = entry.Next)
                        yield return entry.Value;
                }
            }
        }
        public TValue this[TKey key]
        {
            get
            {
                if (TryGetValue(key, out TValue value))
                    return value;

                throw new KeyNotFoundException("The key was not found.");
            }
            set => Set(key, value);
        }

        public void Set(TKey key, TValue value)
        {
            int index = IndexOf(key);

            for (Entry? entry = buckets[index]; entry != null; entry = entry.Next)
            {
                if (comparer.Equals(entry.Key, key))
                {
                    entry.Value = value;
                    return;
                }
            }

            if (Count + 1 > buckets.Length * 3 / 4)
            {
                Grow();
                index = IndexOf(key);
            }

            buckets[index] = new Entry(key, value, buckets[index]);
            Count++;
        }

        public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
        {
            for (Entry? entry = buckets[IndexOf(key)]; entry != null; entry = entry.Next)
            {
                if (comparer.Equals(entry.Key, key))
                {
                    value = entry.Value;
                    return true;
                }
            }

            value = default;
            return false;
        }

        public bool ContainsKey(TKey key)
        {
            return TryGetValue(key, out _);
        }

        public bool Remove(TKey key)
        {
            int index = IndexOf(key);
            Entry? previous = null;

            for (Entry? entry = buckets[index]; entry != null; entry = entry.Next)
            {
                if (comparer.Equals(entry.Key, key))
                {
                    if (previous == null)
                        buckets[index] = entry.Next;
                    else
                        previous.Next = entry.Next;

                    Count--;
                    return true;
                }

                previous = entry;
            }

            return false;
        }

        public void Clear()
        {
            buckets = new Entry?[InitialBucketCount];
            Count = 0;
        }

        private int IndexOf(TKey key)
        {
            return (comparer.GetHashCode(key) & int.MaxValue) % buckets.Length;
        }

        private void Grow()
        {
            Entry?[] oldBuckets = buckets;
            buckets = new Entry?[oldBuckets.Length * 2];

            foreach (Entry? head in oldBuckets)
            {
                Entry? entry = head;
                while (entry != null)
                {
                    Entry? next = entry.Next;
                    int index = IndexOf(entry.Key);
                    entry.Next = buckets[index];
                    buckets[index] = entry;
                    entry = next;
                }
            }
        }
    }
}
