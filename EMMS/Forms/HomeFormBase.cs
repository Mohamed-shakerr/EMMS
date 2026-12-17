namespace EMMS
{
    public partial class HomeFormBase : Form
    {
        private readonly Label[] statisticLabels;

        public HomeFormBase()
        {
            InitializeComponent();
            statisticLabels = new[] { lblStatistic1, lblStatistic2, lblStatistic3 };
            flowNavigation.ClientSizeChanged += (sender, e) => LayoutNavigationButtons();
        }

        protected void AddNavigationButton(string text, EventHandler onClick)
        {
            RoundedButton button = new RoundedButton
            {
                Name = "btn" + text.Replace(" ", string.Empty),
                Text = text
            };
            UiStyles.StyleNavButton(button);
            button.Click += onClick;
            flowNavigation.Controls.Add(button);
            LayoutNavigationButtons();
        }

        private void LayoutNavigationButtons()
        {
            int width = Math.Max(0, flowNavigation.ClientSize.Width - flowNavigation.Padding.Horizontal);
            foreach (Control button in flowNavigation.Controls)
                button.Width = width;
        }

        protected void ShowDialogAndRefresh(Form dialog)
        {
            using (dialog)
            {
                dialog.ShowDialog(this);
            }
            RefreshStatistics();
        }

        protected void ReplaceContent(Control content)
        {
            tlpCenter.Visible = false;
            content.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(content);
        }

     
        protected virtual void RefreshContent()
        {
        }

               protected virtual IReadOnlyList<HomeStatistic> GetStatistics()
        {
            return Array.Empty<HomeStatistic>();
        }

       
        protected virtual string GetExtraInfo()
        {
            return string.Empty;
        }

       
        protected void RefreshStatistics()
        {
            IReadOnlyList<HomeStatistic> statistics = GetStatistics();

            for (int index = 0; index < statisticLabels.Length; index++)
            {
                bool hasStatistic = index < statistics.Count;
                statisticLabels[index].Text = hasStatistic ? statistics[index].Text : string.Empty;

                if (hasStatistic)
                    statisticLabels[index].ForeColor = statistics[index].Color;
            }

            lblExtraInfo.Text = GetExtraInfo();
            RefreshContent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (DesignMode || !Session.IsLoggedIn)
                return;

            AddNavigationButton("About", (sender, args) => ShowAbout());
            ShowUserInformation();
            ShowLogo();
            RefreshStatistics();
            UpdateClock();
            timerClock.Start();
        }

        private void ShowAbout()
        {
            using (AboutForm about = new AboutForm())
            {
                about.ShowDialog(this);
            }
        }

        private void ShowUserInformation()
        {
            User user = Session.CurrentUser;
            lblWelcome.Text = $"Welcome, {user.FullName}";
            lblNavRole.Text = user.Role.ToString();
        }

        private void ShowLogo()
        {
            Image? logo = BrandLogo.TryLoad();
            if (logo == null)
                return;

            picLogo.Image = logo;
            pnlLogo.Visible = true;
        }

        private void UpdateClock()
        {
            lblDateTime.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy\nhh:mm:ss tt");
        }

        private void timerClock_Tick(object? sender, EventArgs e) => UpdateClock();

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            if (!MessageDialog.Confirm(this, "Are you sure you want to logout?", "Confirm Logout"))
                return;

            Session.Logout();
            Close();
        }
    }
}
