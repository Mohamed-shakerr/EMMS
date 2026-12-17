namespace EMMS
{
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();
            lblTeam.Text = TeamInfo.FormatTeam();
        }

        private void btnClose_Click(object? sender, EventArgs e) => Close();
    }
}
