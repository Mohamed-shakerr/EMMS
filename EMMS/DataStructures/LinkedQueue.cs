using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace EMMS
{
    public class LinkedQueue<T> : IEnumerable<T>
    {
        private sealed class Node
        {
            public Node(T value)
            {
                Value = value;
            }

            public T Value { get; }

            public Node? Next { get; set; }
        }

        private Node? head;
        private Node? tail;

        public int Count { get; private set; }

        public void Enqueue(T item)
        {
            Node node = new Node(item);

            if (tail == null)
            {
                head = node;
                tail = node;
            }
            else
            {
                tail.Next = node;
                tail = node;
            }

            Count++;
        }

        public T Dequeue()
        {
            if (head == null)
                throw new InvalidOperationException("The queue is empty.");

            T value = head.Value;
            head = head.Next;
            if (head == null)
                tail = null;

            Count--;
            return value;
        }

        public bool TryPeek([MaybeNullWhen(false)] out T item)
        {
            if (head == null)
            {
                item = default;
                return false;
            }

            item = head.Value;
            return true;
        }

        public void Clear()
        {
            head = null;
            tail = null;
            Count = 0;
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (Node? node = head; node != null; node = node.Next)
                yield return node.Value;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
