namespace EMMS
{
    public class UndoHistory
    {
        private readonly LinkedStack<AdminAction> actions = new LinkedStack<AdminAction>();

        public void Push(AdminAction action)
        {
            actions.Push(action);
        }

        public AdminAction? Peek()
        {
            return actions.TryPeek(out AdminAction? action) ? action : null;
        }

        public void Pop()
        {
            actions.Pop();
        }
    }
}
