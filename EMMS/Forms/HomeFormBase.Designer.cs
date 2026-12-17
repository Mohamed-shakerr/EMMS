#nullable disable

namespace EMMS
{
    partial class HomeFormBase
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlSidebarHost = new Panel();
            pnlSidebar = new RoundedPanel();
            flowNavigation = new FlowLayoutPanel();
            pnlNavFooter = new Panel();
            lblNavFooter = new Label();
            pnlLogoutSeparator = new Panel();
            pnlNavHeader = new Panel();
            lblNavTitle = new Label();
            lblNavRole = new Label();
            pnlNavSeparator = new Panel();
            btnLogout = new RoundedButton();
            pnlLogo = new RoundedPanel();
            picLogo = new PictureBox();
            pnlContent = new Panel();
            tlpCenter = new TableLayoutPanel();
            pnlCenter = new Panel();
            lblWelcome = new Label();
            lblSubtitle = new Label();
            lblDateTime = new Label();
            pnlStatsBar = new RoundedPanel();
            lblStatistic1 = new Label();
            lblStatistic2 = new Label();
            lblStatistic3 = new Label();
            lblExtraInfo = new Label();
            timerClock = new System.Windows.Forms.Timer(components);
            pnlSidebarHost.SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlNavFooter.SuspendLayout();
            pnlNavHeader.SuspendLayout();
            pnlLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlContent.SuspendLayout();
            tlpCenter.SuspendLayout();
            pnlCenter.SuspendLayout();
            pnlStatsBar.SuspendLayout();
            SuspendLayout();
            //
            // pnlSidebarHost
            //
            pnlSidebarHost.BackColor = AppColors.Background;
            pnlSidebarHost.Controls.Add(pnlSidebar);
            pnlSidebarHost.Dock = DockStyle.Left;
            pnlSidebarHost.Name = "pnlSidebarHost";
            pnlSidebarHost.Padding = new Padding(16);
            pnlSidebarHost.Size = new Size(360, 750);
            //
            // pnlSidebar
            //
            pnlSidebar.BackColor = AppColors.Navy;
            pnlSidebar.Controls.Add(flowNavigation);
            pnlSidebar.Controls.Add(pnlNavFooter);
            pnlSidebar.Controls.Add(pnlLogoutSeparator);
            pnlSidebar.Controls.Add(pnlNavHeader);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(pnlLogo);
            pnlSidebar.CornerRadius = 24;
            pnlSidebar.Dock = DockStyle.Fill;
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(18);
            //
            // flowNavigation
            //
            flowNavigation.AutoScroll = true;
            flowNavigation.Dock = DockStyle.Fill;
            flowNavigation.FlowDirection = FlowDirection.TopDown;
            flowNavigation.Name = "flowNavigation";
            flowNavigation.Padding = new Padding(0, 8, 0, 8);
            flowNavigation.WrapContents = false;
            //
            // pnlNavFooter
            //
            pnlNavFooter.Controls.Add(lblNavFooter);
            pnlNavFooter.Dock = DockStyle.Bottom;
            pnlNavFooter.Name = "pnlNavFooter";
            pnlNavFooter.Size = new Size(272, 68);
            //
            // lblNavFooter
            //
            lblNavFooter.AutoSize = true;
            lblNavFooter.Font = new Font("Segoe UI", 10.5F);
            lblNavFooter.ForeColor = AppColors.NavFooterText;
            lblNavFooter.Location = new Point(8, 10);
            lblNavFooter.Name = "lblNavFooter";
            lblNavFooter.Text = "New Mansoura University\nFaculty of CSE";
            //
            // pnlLogoutSeparator
            //
            pnlLogoutSeparator.BackColor = AppColors.NavSeparator;
            pnlLogoutSeparator.Dock = DockStyle.Bottom;
            pnlLogoutSeparator.Name = "pnlLogoutSeparator";
            pnlLogoutSeparator.Size = new Size(252, 1);
            //
            // pnlNavHeader
            //
            pnlNavHeader.Controls.Add(pnlNavSeparator);
            pnlNavHeader.Controls.Add(lblNavRole);
            pnlNavHeader.Controls.Add(lblNavTitle);
            pnlNavHeader.Dock = DockStyle.Top;
            pnlNavHeader.Name = "pnlNavHeader";
            pnlNavHeader.Size = new Size(252, 104);
            //
            // lblNavTitle
            //
            lblNavTitle.AutoSize = true;
            lblNavTitle.Font = AppFonts.NavTitle;
            lblNavTitle.ForeColor = Color.White;
            lblNavTitle.Location = new Point(8, 18);
            lblNavTitle.Name = "lblNavTitle";
            lblNavTitle.Text = "NMU EMMS";
            //
            // lblNavRole
            //
            lblNavRole.AutoSize = true;
            lblNavRole.Font = AppFonts.Input;
            lblNavRole.ForeColor = AppColors.NavFooterText;
            lblNavRole.Location = new Point(10, 58);
            lblNavRole.Name = "lblNavRole";
            lblNavRole.Text = "Role";
            //
            // pnlNavSeparator
            //
            pnlNavSeparator.BackColor = AppColors.NavSeparator;
            pnlNavSeparator.Location = new Point(8, 92);
            pnlNavSeparator.Name = "pnlNavSeparator";
            pnlNavSeparator.Size = new Size(276, 1);
            //
            // btnLogout
            //
            btnLogout.BackColor = AppColors.Navy;
            btnLogout.CornerRadius = 12;
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnLogout.ForeColor = AppColors.LogoutText;
            btnLogout.HoverColor = AppColors.Crimson;
            btnLogout.Name = "btnLogout";
            btnLogout.Padding = new Padding(18, 0, 0, 0);
            btnLogout.PressedColor = AppColors.CrimsonDark;
            btnLogout.Size = new Size(252, 50);
            btnLogout.Text = "Logout";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.Click += btnLogout_Click;
            //
            // pnlLogo
            //
            pnlLogo.BackColor = Color.White;
            pnlLogo.Controls.Add(picLogo);
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Padding = new Padding(12);
            pnlLogo.Size = new Size(272, 96);
            pnlLogo.Visible = false;
            //
            // picLogo
            //
            picLogo.Dock = DockStyle.Fill;
            picLogo.Name = "picLogo";
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabStop = false;
            //
            // pnlContent
            //
            pnlContent.BackColor = AppColors.Background;
            pnlContent.Controls.Add(tlpCenter);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(8, 16, 16, 16);
            //
            // tlpCenter
            //
            tlpCenter.ColumnCount = 1;
            tlpCenter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCenter.Controls.Add(pnlCenter, 0, 0);
            tlpCenter.Dock = DockStyle.Fill;
            tlpCenter.Name = "tlpCenter";
            tlpCenter.RowCount = 1;
            tlpCenter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            //
            // pnlCenter
            //
            pnlCenter.Anchor = AnchorStyles.None;
            pnlCenter.Controls.Add(lblExtraInfo);
            pnlCenter.Controls.Add(pnlStatsBar);
            pnlCenter.Controls.Add(lblDateTime);
            pnlCenter.Controls.Add(lblSubtitle);
            pnlCenter.Controls.Add(lblWelcome);
            pnlCenter.Name = "pnlCenter";
            pnlCenter.Size = new Size(760, 320);
            //
            // lblWelcome
            //
            lblWelcome.Font = AppFonts.Hero;
            lblWelcome.ForeColor = AppColors.Navy;
            lblWelcome.Location = new Point(0, 0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(760, 64);
            lblWelcome.Text = "Welcome";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblSubtitle
            //
            lblSubtitle.Font = new Font("Segoe UI", 13F);
            lblSubtitle.ForeColor = AppColors.Gray;
            lblSubtitle.Location = new Point(0, 68);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(760, 30);
            lblSubtitle.Text = "Emergency Maintenance Management System - New Mansoura University";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDateTime
            //
            lblDateTime.Font = AppFonts.Input;
            lblDateTime.ForeColor = AppColors.Gray;
            lblDateTime.Location = new Point(0, 108);
            lblDateTime.Name = "lblDateTime";
            lblDateTime.Size = new Size(760, 50);
            lblDateTime.Text = "Loading...";
            lblDateTime.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pnlStatsBar
            //
            pnlStatsBar.BackColor = Color.White;
            pnlStatsBar.Controls.Add(lblStatistic3);
            pnlStatsBar.Controls.Add(lblStatistic2);
            pnlStatsBar.Controls.Add(lblStatistic1);
            pnlStatsBar.Location = new Point(30, 190);
            pnlStatsBar.Name = "pnlStatsBar";
            pnlStatsBar.Size = new Size(700, 60);
            //
            // lblStatistic1
            //
            lblStatistic1.AutoSize = true;
            lblStatistic1.Font = AppFonts.Heading;
            lblStatistic1.Location = new Point(30, 18);
            lblStatistic1.Name = "lblStatistic1";
            //
            // lblStatistic2
            //
            lblStatistic2.AutoSize = true;
            lblStatistic2.Font = AppFonts.Heading;
            lblStatistic2.Location = new Point(260, 18);
            lblStatistic2.Name = "lblStatistic2";
            //
            // lblStatistic3
            //
            lblStatistic3.AutoSize = true;
            lblStatistic3.Font = AppFonts.Heading;
            lblStatistic3.Location = new Point(490, 18);
            lblStatistic3.Name = "lblStatistic3";
            //
            // lblExtraInfo
            //
            lblExtraInfo.Font = AppFonts.Body;
            lblExtraInfo.ForeColor = AppColors.Gray;
            lblExtraInfo.Location = new Point(30, 268);
            lblExtraInfo.Name = "lblExtraInfo";
            lblExtraInfo.Size = new Size(700, 40);
            lblExtraInfo.TextAlign = ContentAlignment.MiddleCenter;
            //
            // timerClock
            //
            timerClock.Interval = 1000;
            timerClock.Tick += timerClock_Tick;
            //
            // HomeFormBase
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = AppColors.Background;
            ClientSize = new Size(1270, 750);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebarHost);
            DoubleBuffered = true;
            Name = "HomeFormBase";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NMU EMMS";
            WindowState = FormWindowState.Maximized;
            pnlSidebarHost.ResumeLayout(false);
            pnlSidebar.ResumeLayout(false);
            pnlNavFooter.ResumeLayout(false);
            pnlNavFooter.PerformLayout();
            pnlNavHeader.ResumeLayout(false);
            pnlNavHeader.PerformLayout();
            pnlLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlContent.ResumeLayout(false);
            tlpCenter.ResumeLayout(false);
            pnlCenter.ResumeLayout(false);
            pnlStatsBar.ResumeLayout(false);
            pnlStatsBar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebarHost;
        private RoundedPanel pnlSidebar;
        private FlowLayoutPanel flowNavigation;
        private Panel pnlNavFooter;
        private Label lblNavFooter;
        private Panel pnlLogoutSeparator;
        private Panel pnlNavHeader;
        private Label lblNavTitle;
        private Label lblNavRole;
        private Panel pnlNavSeparator;
        private RoundedButton btnLogout;
        private RoundedPanel pnlLogo;
        private PictureBox picLogo;
        private Panel pnlContent;
        private TableLayoutPanel tlpCenter;
        private Panel pnlCenter;
        private Label lblWelcome;
        private Label lblSubtitle;
        private Label lblDateTime;
        private RoundedPanel pnlStatsBar;
        private Label lblStatistic1;
        private Label lblStatistic2;
        private Label lblStatistic3;
        private Label lblExtraInfo;
        private System.Windows.Forms.Timer timerClock;
    }
}
