namespace EMMS
{
    public static class MessageDialog
    {
        private const string DefaultCaption = "EMMS";

        public static void ShowInfo(IWin32Window? owner, string message, string caption = DefaultCaption)
        {
            MessageBox.Show(owner, message, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void ShowWarning(IWin32Window? owner, string message, string caption = "Validation Error")
        {
            MessageBox.Show(owner, message, caption, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        public static void ShowError(IWin32Window? owner, string message, string caption = DefaultCaption)
        {
            MessageBox.Show(owner, message, caption, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        public static bool Confirm(IWin32Window? owner, string question, string caption = "Please confirm")
        {
            DialogResult answer = MessageBox.Show(owner, question, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            return answer == DialogResult.Yes;
        }

        public static void ShowResult(IWin32Window? owner, Result result)
        {
            if (!result.Ok)
            {
                ShowWarning(owner, result.Message, "Action Not Completed");
                return;
            }

            if (result.Message.Length > 0)
                ShowInfo(owner, result.Message);
        }
    }
}
