using System.Diagnostics.CodeAnalysis;

namespace EMMS
{
    public class MinHeap<T>
    {
        private const int InitialCapacity = 16;

        private readonly Comparison<T> compare;
        private T[] heap = new T[InitialCapacity];

        public MinHeap(Comparison<T> comparison)
        {
            compare = comparison;
        }

        public int Count { get; private set; }

        public void Enqueue(T item)
        {
            if (Count == heap.Length)
                Array.Resize(ref heap, heap.Length * 2);

            heap[Count] = item;
            MoveUp(Count);
            Count++;
        }

        public T Dequeue()
        {
            if (Count == 0)
                throw new InvalidOperationException("The heap is empty.");

            T smallest = heap[0];

            Count--;
            heap[0] = heap[Count];
            heap[Count] = default!;
            MoveDown(0);

            return smallest;
        }

        public bool TryPeek([MaybeNullWhen(false)] out T item)
        {
            if (Count == 0)
            {
                item = default;
                return false;
            }

            item = heap[0];
            return true;
        }

        public void Clear()
        {
            Array.Clear(heap, 0, Count);
            Count = 0;
        }

        public MinHeap<T> Clone()
        {
            MinHeap<T> copy = new MinHeap<T>(compare);
            copy.heap = (T[])heap.Clone();
            copy.Count = Count;
            return copy;
        }

        private void MoveUp(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) / 2;
                if (compare(heap[index], heap[parent]) >= 0)
                    return;

                Swap(index, parent);
                index = parent;
            }
        }

        private void MoveDown(int index)
        {
            while (true)
            {
                int left = 2 * index + 1;
                int right = left + 1;
                int smallest = index;

                if (left < Count && compare(heap[left], heap[smallest]) < 0)
                    smallest = left;

                if (right < Count && compare(heap[right], heap[smallest]) < 0)
                    smallest = right;

                if (smallest == index)
                    return;

                Swap(index, smallest);
                index = smallest;
            }
        }

        private void Swap(int first, int second)
        {
            (heap[first], heap[second]) = (heap[second], heap[first]);
        }
    }
}
