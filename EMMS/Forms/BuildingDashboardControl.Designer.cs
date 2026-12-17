#nullable disable

namespace EMMS
{
    partial class BuildingDashboardControl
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

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlStats = new RoundedPanel();
            lblStatistic1 = new Label();
            lblStatistic2 = new Label();
            lblStatistic3 = new Label();
            tlpBuildings = new TableLayoutPanel();
            pnlStats.SuspendLayout();
            SuspendLayout();
           
            lblTitle.AutoSize = true;
            lblTitle.Font = AppFonts.PageTitle;
            lblTitle.ForeColor = AppColors.Navy;
            lblTitle.Location = new Point(8, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Buildings Dashboard";
            
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = AppFonts.Input;
            lblSubtitle.ForeColor = AppColors.Gray;
            lblSubtitle.Location = new Point(8, 48);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Click a building to see its requests";
            
            pnlStats.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlStats.BackColor = Color.White;
            pnlStats.Controls.Add(lblStatistic3);
            pnlStats.Controls.Add(lblStatistic2);
            pnlStats.Controls.Add(lblStatistic1);
            pnlStats.Location = new Point(8, 86);
            pnlStats.Name = "pnlStats";
            pnlStats.Size = new Size(984, 56);
           
            lblStatistic1.AutoSize = true;
            lblStatistic1.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblStatistic1.Location = new Point(24, 16);
            lblStatistic1.Name = "lblStatistic1";
            
            lblStatistic2.AutoSize = true;
            lblStatistic2.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblStatistic2.Location = new Point(336, 16);
            lblStatistic2.Name = "lblStatistic2";
           
            lblStatistic3.AutoSize = true;
            lblStatistic3.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblStatistic3.Location = new Point(648, 16);
            lblStatistic3.Name = "lblStatistic3";

            tlpBuildings.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tlpBuildings.AutoScroll = true;
            tlpBuildings.BackColor = Color.Transparent;
            tlpBuildings.ColumnCount = 3;
            tlpBuildings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            tlpBuildings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            tlpBuildings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            tlpBuildings.GrowStyle = TableLayoutPanelGrowStyle.AddRows;
            tlpBuildings.Location = new Point(8, 160);
            tlpBuildings.Name = "tlpBuildings";
            tlpBuildings.Padding = new Padding(0, 4, 0, 4);
            tlpBuildings.RowCount = 1;
            tlpBuildings.RowStyles.Add(new RowStyle(SizeType.Absolute, 162F));
            tlpBuildings.Size = new Size(984, 400);
            
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(tlpBuildings);
            Controls.Add(pnlStats);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Name = "BuildingDashboardControl";
            Size = new Size(1000, 560);
            pnlStats.ResumeLayout(false);
            pnlStats.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }


        private Label lblTitle;
        private Label lblSubtitle;
        private RoundedPanel pnlStats;
        private Label lblStatistic1;
        private Label lblStatistic2;
        private Label lblStatistic3;
        private TableLayoutPanel tlpBuildings;
    }
}