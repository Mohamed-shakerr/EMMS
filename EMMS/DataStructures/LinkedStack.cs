using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace EMMS
{
    public class LinkedStack<T> : IEnumerable<T>
    {
        private sealed class Node
        {
            public Node(T value, Node? next)
            {
                Value = value;
                Next = next;
            }

            public T Value { get; }

            public Node? Next { get; }
        }

        private Node? top;

        public int Count { get; private set; }

        public void Push(T item)
        {
            top = new Node(item, top);
            Count++;
        }

        public T Pop()
        {
            if (top == null)
                throw new InvalidOperationException("The stack is empty.");

            T value = top.Value;
            top = top.Next;
            Count--;
            return value;
        }

        public bool TryPeek([MaybeNullWhen(false)] out T item)
        {
            if (top == null)
            {
                item = default;
                return false;
            }

            item = top.Value;
            return true;
        }

        public void Clear()
        {
            top = null;
            Count = 0;
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (Node? node = top; node != null; node = node.Next)
                yield return node.Value;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
