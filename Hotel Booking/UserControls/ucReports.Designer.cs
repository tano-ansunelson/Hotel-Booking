namespace Hotel_Booking.UserControls
{
    partial class ucReports
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tlpReportsMain = new TableLayoutPanel();
            tlpReportsHeader = new TableLayoutPanel();
            pnlReportsTitle = new Panel();
            tlpReportsTitle = new TableLayoutPanel();
            lblReportsTitle = new Label();
            lblReportsSubtitle = new Label();
            tlpReportFilters = new TableLayoutPanel();
            cmbReportPeriod = new ComboBox();
            cmbReportMonth = new ComboBox();
            btnGenerateReport = new Button();
            btnExportReportPdf = new Button();
            tlpReportStatistics = new TableLayoutPanel();
            pnlTotalRevenue = new Panel();
            tlpTotalRevenue = new TableLayoutPanel();
            lblTotalRevenueTitle = new Label();
            lblTotalRevenueAmount = new Label();
            lblRevenueComparison = new Label();
            pnlAverageOccupancy = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            lblAverageOccupancyTitle = new Label();
            lblAverageOccupancyAmount = new Label();
            lblOccupancyComparison = new Label();
            pnlTotalBookings = new Panel();
            tlpTotalBookings = new TableLayoutPanel();
            lblTotalBookingsTitle = new Label();
            lblTotalBookingsAmount = new Label();
            lblBookingsComparison = new Label();
            panel1 = new Panel();
            tlpAverageDailyRate = new TableLayoutPanel();
            lblAverageDailyRateTitle = new Label();
            lblAverageDailyRateAmount = new Label();
            lblAverageDailyRateComparison = new Label();
            tlpReportsBody = new TableLayoutPanel();
            pnlRevenueByWeek = new Panel();
            tlpRevenueByWeek = new TableLayoutPanel();
            tlpRevenueChartHeader = new TableLayoutPanel();
            lblRevenueByWeekTitle = new Label();
            lblRevenueChartUnit = new Label();
            pnlRevenueChartArea = new Panel();
            tlpRevenueBars = new TableLayoutPanel();
            tlpWeek1 = new TableLayoutPanel();
            lblWeek1Revenue = new Label();
            tlpWeek2 = new TableLayoutPanel();
            label1 = new Label();
            tlpWeek3 = new TableLayoutPanel();
            label2 = new Label();
            tlpWeek4 = new TableLayoutPanel();
            label3 = new Label();
            tlpReportsMain.SuspendLayout();
            tlpReportsHeader.SuspendLayout();
            pnlReportsTitle.SuspendLayout();
            tlpReportsTitle.SuspendLayout();
            tlpReportFilters.SuspendLayout();
            tlpReportStatistics.SuspendLayout();
            pnlTotalRevenue.SuspendLayout();
            tlpTotalRevenue.SuspendLayout();
            pnlAverageOccupancy.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            pnlTotalBookings.SuspendLayout();
            tlpTotalBookings.SuspendLayout();
            panel1.SuspendLayout();
            tlpAverageDailyRate.SuspendLayout();
            tlpReportsBody.SuspendLayout();
            pnlRevenueByWeek.SuspendLayout();
            tlpRevenueByWeek.SuspendLayout();
            tlpRevenueChartHeader.SuspendLayout();
            pnlRevenueChartArea.SuspendLayout();
            tlpRevenueBars.SuspendLayout();
            tlpWeek1.SuspendLayout();
            tlpWeek2.SuspendLayout();
            tlpWeek3.SuspendLayout();
            tlpWeek4.SuspendLayout();
            SuspendLayout();
            // 
            // tlpReportsMain
            // 
            tlpReportsMain.ColumnCount = 1;
            tlpReportsMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpReportsMain.Controls.Add(tlpReportsHeader, 0, 0);
            tlpReportsMain.Controls.Add(tlpReportStatistics, 0, 1);
            tlpReportsMain.Controls.Add(tlpReportsBody, 0, 2);
            tlpReportsMain.Dock = DockStyle.Fill;
            tlpReportsMain.Location = new Point(0, 0);
            tlpReportsMain.Margin = new Padding(0);
            tlpReportsMain.Name = "tlpReportsMain";
            tlpReportsMain.Padding = new Padding(24, 20, 24, 20);
            tlpReportsMain.RowCount = 3;
            tlpReportsMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            tlpReportsMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 85F));
            tlpReportsMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpReportsMain.Size = new Size(1294, 812);
            tlpReportsMain.TabIndex = 0;
            tlpReportsMain.Paint += tlpReportsMain_Paint;
            // 
            // tlpReportsHeader
            // 
            tlpReportsHeader.ColumnCount = 2;
            tlpReportsHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            tlpReportsHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            tlpReportsHeader.Controls.Add(pnlReportsTitle, 0, 0);
            tlpReportsHeader.Controls.Add(tlpReportFilters, 1, 0);
            tlpReportsHeader.Dock = DockStyle.Fill;
            tlpReportsHeader.Location = new Point(24, 20);
            tlpReportsHeader.Margin = new Padding(0, 0, 0, 12);
            tlpReportsHeader.Name = "tlpReportsHeader";
            tlpReportsHeader.RowCount = 1;
            tlpReportsHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpReportsHeader.Size = new Size(1246, 53);
            tlpReportsHeader.TabIndex = 0;
            // 
            // pnlReportsTitle
            // 
            pnlReportsTitle.Controls.Add(tlpReportsTitle);
            pnlReportsTitle.Dock = DockStyle.Fill;
            pnlReportsTitle.Location = new Point(0, 0);
            pnlReportsTitle.Margin = new Padding(0);
            pnlReportsTitle.Name = "pnlReportsTitle";
            pnlReportsTitle.Size = new Size(598, 53);
            pnlReportsTitle.TabIndex = 0;
            // 
            // tlpReportsTitle
            // 
            tlpReportsTitle.ColumnCount = 1;
            tlpReportsTitle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpReportsTitle.Controls.Add(lblReportsTitle, 0, 0);
            tlpReportsTitle.Controls.Add(lblReportsSubtitle, 0, 1);
            tlpReportsTitle.Dock = DockStyle.Fill;
            tlpReportsTitle.Location = new Point(0, 0);
            tlpReportsTitle.Name = "tlpReportsTitle";
            tlpReportsTitle.RowCount = 2;
            tlpReportsTitle.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            tlpReportsTitle.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tlpReportsTitle.Size = new Size(598, 53);
            tlpReportsTitle.TabIndex = 0;
            // 
            // lblReportsTitle
            // 
            lblReportsTitle.AutoSize = true;
            lblReportsTitle.Font = new Font("Georgia", 21F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReportsTitle.ForeColor = Color.FromArgb(25, 45, 68);
            lblReportsTitle.Location = new Point(3, 0);
            lblReportsTitle.Name = "lblReportsTitle";
            lblReportsTitle.Size = new Size(161, 31);
            lblReportsTitle.TabIndex = 0;
            lblReportsTitle.Text = "Reports";
            lblReportsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblReportsSubtitle
            // 
            lblReportsSubtitle.AutoSize = true;
            lblReportsSubtitle.Font = new Font("Segoe UI", 8.5F);
            lblReportsSubtitle.ForeColor = Color.FromArgb(105, 119, 139);
            lblReportsSubtitle.Location = new Point(3, 31);
            lblReportsSubtitle.Name = "lblReportsSubtitle";
            lblReportsSubtitle.Size = new Size(322, 20);
            lblReportsSubtitle.TabIndex = 1;
            lblReportsSubtitle.Text = "Revenue, occupancy and booking performance.";
            lblReportsSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpReportFilters
            // 
            tlpReportFilters.ColumnCount = 4;
            tlpReportFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tlpReportFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpReportFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpReportFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
            tlpReportFilters.Controls.Add(cmbReportPeriod, 0, 0);
            tlpReportFilters.Controls.Add(cmbReportMonth, 1, 0);
            tlpReportFilters.Controls.Add(btnGenerateReport, 2, 0);
            tlpReportFilters.Controls.Add(btnExportReportPdf, 3, 0);
            tlpReportFilters.Dock = DockStyle.Fill;
            tlpReportFilters.Location = new Point(598, 0);
            tlpReportFilters.Margin = new Padding(0);
            tlpReportFilters.Name = "tlpReportFilters";
            tlpReportFilters.Padding = new Padding(0, 5, 0, 5);
            tlpReportFilters.RowCount = 1;
            tlpReportFilters.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpReportFilters.Size = new Size(648, 53);
            tlpReportFilters.TabIndex = 1;
            // 
            // cmbReportPeriod
            // 
            cmbReportPeriod.Dock = DockStyle.Fill;
            cmbReportPeriod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReportPeriod.FormattingEnabled = true;
            cmbReportPeriod.Items.AddRange(new object[] { "Daily summary", "Weekly summary", "Monthly summary", "Yearly summary", "Custom date range" });
            cmbReportPeriod.Location = new Point(0, 8);
            cmbReportPeriod.Margin = new Padding(0, 3, 8, 3);
            cmbReportPeriod.Name = "cmbReportPeriod";
            cmbReportPeriod.Size = new Size(212, 28);
            cmbReportPeriod.TabIndex = 0;
            cmbReportPeriod.SelectedIndexChanged += cmbReportPeriod_SelectedIndexChanged;
            // 
            // cmbReportMonth
            // 
            cmbReportMonth.Dock = DockStyle.Fill;
            cmbReportMonth.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReportMonth.FormattingEnabled = true;
            cmbReportMonth.Location = new Point(220, 8);
            cmbReportMonth.Margin = new Padding(0, 3, 8, 3);
            cmbReportMonth.Name = "cmbReportMonth";
            cmbReportMonth.Size = new Size(154, 28);
            cmbReportMonth.TabIndex = 1;
            // 
            // btnGenerateReport
            // 
            btnGenerateReport.BackColor = Color.FromArgb(20, 43, 70);
            btnGenerateReport.Dock = DockStyle.Fill;
            btnGenerateReport.FlatAppearance.BorderSize = 0;
            btnGenerateReport.ForeColor = Color.White;
            btnGenerateReport.Location = new Point(385, 8);
            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Size = new Size(123, 37);
            btnGenerateReport.TabIndex = 2;
            btnGenerateReport.Text = "Generate";
            btnGenerateReport.UseVisualStyleBackColor = false;
            // 
            // btnExportReportPdf
            // 
            btnExportReportPdf.Dock = DockStyle.Fill;
            btnExportReportPdf.FlatAppearance.BorderColor = Color.FromArgb(210, 216, 224);
            btnExportReportPdf.ForeColor = Color.FromArgb(25, 45, 68);
            btnExportReportPdf.Location = new Point(511, 8);
            btnExportReportPdf.Margin = new Padding(0, 3, 0, 3);
            btnExportReportPdf.Name = "btnExportReportPdf";
            btnExportReportPdf.Size = new Size(137, 37);
            btnExportReportPdf.TabIndex = 3;
            btnExportReportPdf.Text = "Export PDF";
            btnExportReportPdf.UseVisualStyleBackColor = true;
            // 
            // tlpReportStatistics
            // 
            tlpReportStatistics.ColumnCount = 4;
            tlpReportStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpReportStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpReportStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpReportStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpReportStatistics.Controls.Add(pnlTotalRevenue, 0, 0);
            tlpReportStatistics.Controls.Add(pnlAverageOccupancy, 1, 0);
            tlpReportStatistics.Controls.Add(pnlTotalBookings, 2, 0);
            tlpReportStatistics.Controls.Add(panel1, 3, 0);
            tlpReportStatistics.Dock = DockStyle.Fill;
            tlpReportStatistics.Location = new Point(24, 85);
            tlpReportStatistics.Margin = new Padding(0, 0, 0, 14);
            tlpReportStatistics.Name = "tlpReportStatistics";
            tlpReportStatistics.RowCount = 1;
            tlpReportStatistics.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpReportStatistics.Size = new Size(1246, 71);
            tlpReportStatistics.TabIndex = 1;
            // 
            // pnlTotalRevenue
            // 
            pnlTotalRevenue.BackColor = Color.White;
            pnlTotalRevenue.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalRevenue.Controls.Add(tlpTotalRevenue);
            pnlTotalRevenue.Dock = DockStyle.Fill;
            pnlTotalRevenue.Location = new Point(0, 0);
            pnlTotalRevenue.Margin = new Padding(0, 0, 8, 0);
            pnlTotalRevenue.Name = "pnlTotalRevenue";
            pnlTotalRevenue.Padding = new Padding(15, 8, 10, 8);
            pnlTotalRevenue.Size = new Size(303, 71);
            pnlTotalRevenue.TabIndex = 0;
            // 
            // tlpTotalRevenue
            // 
            tlpTotalRevenue.ColumnCount = 1;
            tlpTotalRevenue.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTotalRevenue.Controls.Add(lblTotalRevenueTitle, 0, 0);
            tlpTotalRevenue.Controls.Add(lblTotalRevenueAmount, 0, 1);
            tlpTotalRevenue.Controls.Add(lblRevenueComparison, 0, 2);
            tlpTotalRevenue.Dock = DockStyle.Fill;
            tlpTotalRevenue.Location = new Point(15, 8);
            tlpTotalRevenue.Name = "tlpTotalRevenue";
            tlpTotalRevenue.RowCount = 3;
            tlpTotalRevenue.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpTotalRevenue.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpTotalRevenue.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpTotalRevenue.Size = new Size(276, 53);
            tlpTotalRevenue.TabIndex = 0;
            // 
            // lblTotalRevenueTitle
            // 
            lblTotalRevenueTitle.AutoSize = true;
            lblTotalRevenueTitle.Dock = DockStyle.Fill;
            lblTotalRevenueTitle.ForeColor = Color.FromArgb(85, 100, 120);
            lblTotalRevenueTitle.Location = new Point(3, 0);
            lblTotalRevenueTitle.Name = "lblTotalRevenueTitle";
            lblTotalRevenueTitle.Size = new Size(270, 13);
            lblTotalRevenueTitle.TabIndex = 0;
            lblTotalRevenueTitle.Text = "Total revenue";
            // 
            // lblTotalRevenueAmount
            // 
            lblTotalRevenueAmount.AutoSize = true;
            lblTotalRevenueAmount.Dock = DockStyle.Fill;
            lblTotalRevenueAmount.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalRevenueAmount.ForeColor = Color.FromArgb(25, 45, 68);
            lblTotalRevenueAmount.Location = new Point(3, 13);
            lblTotalRevenueAmount.Name = "lblTotalRevenueAmount";
            lblTotalRevenueAmount.Size = new Size(270, 26);
            lblTotalRevenueAmount.TabIndex = 1;
            lblTotalRevenueAmount.Text = "GHS 98.2k";
            // 
            // lblRevenueComparison
            // 
            lblRevenueComparison.AutoSize = true;
            lblRevenueComparison.Font = new Font("Segoe UI", 7.5F);
            lblRevenueComparison.ForeColor = Color.FromArgb(31, 112, 83);
            lblRevenueComparison.Location = new Point(3, 39);
            lblRevenueComparison.Name = "lblRevenueComparison";
            lblRevenueComparison.Size = new Size(110, 14);
            lblRevenueComparison.TabIndex = 2;
            lblRevenueComparison.Text = "+12% vs October";
            // 
            // pnlAverageOccupancy
            // 
            pnlAverageOccupancy.BackColor = Color.White;
            pnlAverageOccupancy.BorderStyle = BorderStyle.FixedSingle;
            pnlAverageOccupancy.Controls.Add(tableLayoutPanel1);
            pnlAverageOccupancy.Dock = DockStyle.Fill;
            pnlAverageOccupancy.Location = new Point(319, 0);
            pnlAverageOccupancy.Margin = new Padding(8, 0, 8, 0);
            pnlAverageOccupancy.Name = "pnlAverageOccupancy";
            pnlAverageOccupancy.Padding = new Padding(15, 8, 10, 8);
            pnlAverageOccupancy.Size = new Size(295, 71);
            pnlAverageOccupancy.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(lblAverageOccupancyTitle, 0, 0);
            tableLayoutPanel1.Controls.Add(lblAverageOccupancyAmount, 0, 1);
            tableLayoutPanel1.Controls.Add(lblOccupancyComparison, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(15, 8);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Size = new Size(268, 53);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // lblAverageOccupancyTitle
            // 
            lblAverageOccupancyTitle.AutoSize = true;
            lblAverageOccupancyTitle.Dock = DockStyle.Fill;
            lblAverageOccupancyTitle.Font = new Font("Segoe UI", 7.5F);
            lblAverageOccupancyTitle.ForeColor = Color.FromArgb(85, 100, 120);
            lblAverageOccupancyTitle.Location = new Point(3, 0);
            lblAverageOccupancyTitle.Name = "lblAverageOccupancyTitle";
            lblAverageOccupancyTitle.Size = new Size(262, 13);
            lblAverageOccupancyTitle.TabIndex = 0;
            lblAverageOccupancyTitle.Text = "Average occupancy";
            // 
            // lblAverageOccupancyAmount
            // 
            lblAverageOccupancyAmount.AutoSize = true;
            lblAverageOccupancyAmount.Dock = DockStyle.Fill;
            lblAverageOccupancyAmount.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAverageOccupancyAmount.ForeColor = Color.FromArgb(25, 45, 68);
            lblAverageOccupancyAmount.Location = new Point(3, 13);
            lblAverageOccupancyAmount.Name = "lblAverageOccupancyAmount";
            lblAverageOccupancyAmount.Size = new Size(262, 26);
            lblAverageOccupancyAmount.TabIndex = 1;
            lblAverageOccupancyAmount.Text = "68%";
            // 
            // lblOccupancyComparison
            // 
            lblOccupancyComparison.AutoSize = true;
            lblOccupancyComparison.Dock = DockStyle.Fill;
            lblOccupancyComparison.Font = new Font("Segoe UI", 7.5F);
            lblOccupancyComparison.ForeColor = Color.FromArgb(31, 112, 83);
            lblOccupancyComparison.Location = new Point(3, 39);
            lblOccupancyComparison.Name = "lblOccupancyComparison";
            lblOccupancyComparison.Size = new Size(262, 14);
            lblOccupancyComparison.TabIndex = 2;
            lblOccupancyComparison.Text = "+5 pts vs October";
            // 
            // pnlTotalBookings
            // 
            pnlTotalBookings.BackColor = Color.White;
            pnlTotalBookings.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalBookings.Controls.Add(tlpTotalBookings);
            pnlTotalBookings.Dock = DockStyle.Fill;
            pnlTotalBookings.Location = new Point(630, 0);
            pnlTotalBookings.Margin = new Padding(8, 0, 8, 0);
            pnlTotalBookings.Name = "pnlTotalBookings";
            pnlTotalBookings.Padding = new Padding(15, 8, 10, 8);
            pnlTotalBookings.Size = new Size(295, 71);
            pnlTotalBookings.TabIndex = 2;
            // 
            // tlpTotalBookings
            // 
            tlpTotalBookings.ColumnCount = 1;
            tlpTotalBookings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTotalBookings.Controls.Add(lblTotalBookingsTitle, 0, 0);
            tlpTotalBookings.Controls.Add(lblTotalBookingsAmount, 0, 1);
            tlpTotalBookings.Controls.Add(lblBookingsComparison, 0, 2);
            tlpTotalBookings.Dock = DockStyle.Fill;
            tlpTotalBookings.Location = new Point(15, 8);
            tlpTotalBookings.Name = "tlpTotalBookings";
            tlpTotalBookings.RowCount = 3;
            tlpTotalBookings.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpTotalBookings.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpTotalBookings.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpTotalBookings.Size = new Size(268, 53);
            tlpTotalBookings.TabIndex = 0;
            // 
            // lblTotalBookingsTitle
            // 
            lblTotalBookingsTitle.AutoSize = true;
            lblTotalBookingsTitle.Dock = DockStyle.Fill;
            lblTotalBookingsTitle.Font = new Font("Segoe UI", 8F);
            lblTotalBookingsTitle.ForeColor = Color.FromArgb(85, 100, 120);
            lblTotalBookingsTitle.Location = new Point(3, 0);
            lblTotalBookingsTitle.Name = "lblTotalBookingsTitle";
            lblTotalBookingsTitle.Size = new Size(262, 13);
            lblTotalBookingsTitle.TabIndex = 0;
            lblTotalBookingsTitle.Text = "Bookings";
            // 
            // lblTotalBookingsAmount
            // 
            lblTotalBookingsAmount.AutoSize = true;
            lblTotalBookingsAmount.Dock = DockStyle.Fill;
            lblTotalBookingsAmount.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalBookingsAmount.ForeColor = Color.FromArgb(25, 45, 68);
            lblTotalBookingsAmount.Location = new Point(3, 13);
            lblTotalBookingsAmount.Name = "lblTotalBookingsAmount";
            lblTotalBookingsAmount.Size = new Size(262, 26);
            lblTotalBookingsAmount.TabIndex = 1;
            lblTotalBookingsAmount.Text = "86";
            // 
            // lblBookingsComparison
            // 
            lblBookingsComparison.AutoSize = true;
            lblBookingsComparison.Dock = DockStyle.Fill;
            lblBookingsComparison.ForeColor = Color.FromArgb(31, 112, 83);
            lblBookingsComparison.Location = new Point(3, 39);
            lblBookingsComparison.Name = "lblBookingsComparison";
            lblBookingsComparison.Size = new Size(262, 14);
            lblBookingsComparison.TabIndex = 2;
            lblBookingsComparison.Text = "+9 vs October";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(tlpAverageDailyRate);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(941, 0);
            panel1.Margin = new Padding(8, 0, 0, 0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(15, 8, 10, 8);
            panel1.Size = new Size(305, 71);
            panel1.TabIndex = 3;
            // 
            // tlpAverageDailyRate
            // 
            tlpAverageDailyRate.ColumnCount = 1;
            tlpAverageDailyRate.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpAverageDailyRate.Controls.Add(lblAverageDailyRateTitle, 0, 0);
            tlpAverageDailyRate.Controls.Add(lblAverageDailyRateAmount, 0, 1);
            tlpAverageDailyRate.Controls.Add(lblAverageDailyRateComparison, 0, 2);
            tlpAverageDailyRate.Dock = DockStyle.Fill;
            tlpAverageDailyRate.Location = new Point(15, 8);
            tlpAverageDailyRate.Name = "tlpAverageDailyRate";
            tlpAverageDailyRate.RowCount = 3;
            tlpAverageDailyRate.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpAverageDailyRate.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpAverageDailyRate.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpAverageDailyRate.Size = new Size(278, 53);
            tlpAverageDailyRate.TabIndex = 0;
            // 
            // lblAverageDailyRateTitle
            // 
            lblAverageDailyRateTitle.AutoSize = true;
            lblAverageDailyRateTitle.Dock = DockStyle.Fill;
            lblAverageDailyRateTitle.Font = new Font("Segoe UI", 8F);
            lblAverageDailyRateTitle.ForeColor = Color.FromArgb(85, 100, 120);
            lblAverageDailyRateTitle.Location = new Point(3, 0);
            lblAverageDailyRateTitle.Name = "lblAverageDailyRateTitle";
            lblAverageDailyRateTitle.Size = new Size(272, 13);
            lblAverageDailyRateTitle.TabIndex = 0;
            lblAverageDailyRateTitle.Text = "Avg. daily rate";
            // 
            // lblAverageDailyRateAmount
            // 
            lblAverageDailyRateAmount.AutoSize = true;
            lblAverageDailyRateAmount.Dock = DockStyle.Fill;
            lblAverageDailyRateAmount.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAverageDailyRateAmount.ForeColor = Color.FromArgb(25, 45, 68);
            lblAverageDailyRateAmount.Location = new Point(3, 13);
            lblAverageDailyRateAmount.Name = "lblAverageDailyRateAmount";
            lblAverageDailyRateAmount.Size = new Size(272, 26);
            lblAverageDailyRateAmount.TabIndex = 1;
            lblAverageDailyRateAmount.Text = "GHS 712";
            // 
            // lblAverageDailyRateComparison
            // 
            lblAverageDailyRateComparison.AutoSize = true;
            lblAverageDailyRateComparison.Font = new Font("Segoe UI", 7.5F);
            lblAverageDailyRateComparison.ForeColor = Color.FromArgb(31, 112, 83);
            lblAverageDailyRateComparison.Location = new Point(3, 39);
            lblAverageDailyRateComparison.Name = "lblAverageDailyRateComparison";
            lblAverageDailyRateComparison.Size = new Size(103, 14);
            lblAverageDailyRateComparison.TabIndex = 2;
            lblAverageDailyRateComparison.Text = "+3% vs October";
            // 
            // tlpReportsBody
            // 
            tlpReportsBody.ColumnCount = 2;
            tlpReportsBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpReportsBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpReportsBody.Controls.Add(pnlRevenueByWeek, 0, 0);
            tlpReportsBody.Dock = DockStyle.Fill;
            tlpReportsBody.Location = new Point(24, 170);
            tlpReportsBody.Margin = new Padding(0);
            tlpReportsBody.Name = "tlpReportsBody";
            tlpReportsBody.RowCount = 1;
            tlpReportsBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpReportsBody.Size = new Size(1246, 622);
            tlpReportsBody.TabIndex = 2;
            // 
            // pnlRevenueByWeek
            // 
            pnlRevenueByWeek.BackColor = Color.White;
            pnlRevenueByWeek.BorderStyle = BorderStyle.FixedSingle;
            pnlRevenueByWeek.Controls.Add(tlpRevenueByWeek);
            pnlRevenueByWeek.Dock = DockStyle.Fill;
            pnlRevenueByWeek.Location = new Point(0, 0);
            pnlRevenueByWeek.Margin = new Padding(0, 0, 8, 0);
            pnlRevenueByWeek.Name = "pnlRevenueByWeek";
            pnlRevenueByWeek.Padding = new Padding(15, 10, 15, 10);
            pnlRevenueByWeek.Size = new Size(677, 622);
            pnlRevenueByWeek.TabIndex = 0;
            // 
            // tlpRevenueByWeek
            // 
            tlpRevenueByWeek.ColumnCount = 1;
            tlpRevenueByWeek.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRevenueByWeek.Controls.Add(tlpRevenueChartHeader, 0, 0);
            tlpRevenueByWeek.Controls.Add(pnlRevenueChartArea, 0, 1);
            tlpRevenueByWeek.Dock = DockStyle.Fill;
            tlpRevenueByWeek.Location = new Point(15, 10);
            tlpRevenueByWeek.Margin = new Padding(0);
            tlpRevenueByWeek.Name = "tlpRevenueByWeek";
            tlpRevenueByWeek.RowCount = 2;
            tlpRevenueByWeek.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tlpRevenueByWeek.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRevenueByWeek.Size = new Size(645, 600);
            tlpRevenueByWeek.TabIndex = 0;
            // 
            // tlpRevenueChartHeader
            // 
            tlpRevenueChartHeader.ColumnCount = 2;
            tlpRevenueChartHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tlpRevenueChartHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tlpRevenueChartHeader.Controls.Add(lblRevenueByWeekTitle, 0, 0);
            tlpRevenueChartHeader.Controls.Add(lblRevenueChartUnit, 1, 0);
            tlpRevenueChartHeader.Dock = DockStyle.Fill;
            tlpRevenueChartHeader.Location = new Point(3, 3);
            tlpRevenueChartHeader.Name = "tlpRevenueChartHeader";
            tlpRevenueChartHeader.RowCount = 1;
            tlpRevenueChartHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRevenueChartHeader.Size = new Size(639, 29);
            tlpRevenueChartHeader.TabIndex = 0;
            // 
            // lblRevenueByWeekTitle
            // 
            lblRevenueByWeekTitle.AutoSize = true;
            lblRevenueByWeekTitle.Dock = DockStyle.Fill;
            lblRevenueByWeekTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRevenueByWeekTitle.ForeColor = Color.FromArgb(25, 45, 68);
            lblRevenueByWeekTitle.Location = new Point(3, 0);
            lblRevenueByWeekTitle.Name = "lblRevenueByWeekTitle";
            lblRevenueByWeekTitle.Size = new Size(441, 29);
            lblRevenueByWeekTitle.TabIndex = 0;
            lblRevenueByWeekTitle.Text = "Revenue by Week";
            lblRevenueByWeekTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblRevenueChartUnit
            // 
            lblRevenueChartUnit.AutoSize = true;
            lblRevenueChartUnit.Dock = DockStyle.Fill;
            lblRevenueChartUnit.Font = new Font("Segoe UI", 7.5F);
            lblRevenueChartUnit.ForeColor = Color.FromArgb(105, 119, 139);
            lblRevenueChartUnit.Location = new Point(450, 0);
            lblRevenueChartUnit.Name = "lblRevenueChartUnit";
            lblRevenueChartUnit.Size = new Size(186, 29);
            lblRevenueChartUnit.TabIndex = 1;
            lblRevenueChartUnit.Text = "GHS thousands";
            lblRevenueChartUnit.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlRevenueChartArea
            // 
            pnlRevenueChartArea.Controls.Add(tlpRevenueBars);
            pnlRevenueChartArea.Dock = DockStyle.Fill;
            pnlRevenueChartArea.Location = new Point(0, 35);
            pnlRevenueChartArea.Margin = new Padding(0);
            pnlRevenueChartArea.Name = "pnlRevenueChartArea";
            pnlRevenueChartArea.Padding = new Padding(5, 5, 5, 0);
            pnlRevenueChartArea.Size = new Size(645, 565);
            pnlRevenueChartArea.TabIndex = 1;
            // 
            // tlpRevenueBars
            // 
            tlpRevenueBars.ColumnCount = 4;
            tlpRevenueBars.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpRevenueBars.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpRevenueBars.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpRevenueBars.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpRevenueBars.Controls.Add(tlpWeek1, 0, 0);
            tlpRevenueBars.Controls.Add(tlpWeek2, 1, 0);
            tlpRevenueBars.Controls.Add(tlpWeek3, 2, 0);
            tlpRevenueBars.Controls.Add(tlpWeek4, 3, 0);
            tlpRevenueBars.Dock = DockStyle.Fill;
            tlpRevenueBars.Location = new Point(5, 5);
            tlpRevenueBars.Margin = new Padding(0);
            tlpRevenueBars.Name = "tlpRevenueBars";
            tlpRevenueBars.RowCount = 1;
            tlpRevenueBars.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRevenueBars.Size = new Size(635, 560);
            tlpRevenueBars.TabIndex = 0;
            // 
            // tlpWeek1
            // 
            tlpWeek1.ColumnCount = 1;
            tlpWeek1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpWeek1.Controls.Add(lblWeek1Revenue, 0, 0);
            tlpWeek1.Dock = DockStyle.Fill;
            tlpWeek1.Location = new Point(3, 3);
            tlpWeek1.Name = "tlpWeek1";
            tlpWeek1.RowCount = 3;
            tlpWeek1.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tlpWeek1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpWeek1.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tlpWeek1.Size = new Size(152, 554);
            tlpWeek1.TabIndex = 0;
            // 
            // lblWeek1Revenue
            // 
            lblWeek1Revenue.AutoSize = true;
            lblWeek1Revenue.Dock = DockStyle.Fill;
            lblWeek1Revenue.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWeek1Revenue.ForeColor = Color.FromArgb(25, 45, 68);
            lblWeek1Revenue.Location = new Point(3, 0);
            lblWeek1Revenue.Name = "lblWeek1Revenue";
            lblWeek1Revenue.Size = new Size(146, 25);
            lblWeek1Revenue.TabIndex = 0;
            lblWeek1Revenue.Text = "21.4";
            lblWeek1Revenue.TextAlign = ContentAlignment.BottomCenter;
            // 
            // tlpWeek2
            // 
            tlpWeek2.ColumnCount = 1;
            tlpWeek2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpWeek2.Controls.Add(label1, 0, 0);
            tlpWeek2.Dock = DockStyle.Fill;
            tlpWeek2.Location = new Point(161, 3);
            tlpWeek2.Name = "tlpWeek2";
            tlpWeek2.RowCount = 3;
            tlpWeek2.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tlpWeek2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpWeek2.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tlpWeek2.Size = new Size(152, 554);
            tlpWeek2.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(25, 45, 68);
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(146, 25);
            label1.TabIndex = 0;
            label1.Text = "24.9";
            label1.TextAlign = ContentAlignment.BottomCenter;
            // 
            // tlpWeek3
            // 
            tlpWeek3.ColumnCount = 1;
            tlpWeek3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpWeek3.Controls.Add(label2, 0, 0);
            tlpWeek3.Dock = DockStyle.Fill;
            tlpWeek3.Location = new Point(319, 3);
            tlpWeek3.Name = "tlpWeek3";
            tlpWeek3.RowCount = 3;
            tlpWeek3.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tlpWeek3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpWeek3.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tlpWeek3.Size = new Size(152, 554);
            tlpWeek3.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(25, 45, 68);
            label2.Location = new Point(3, 0);
            label2.Name = "label2";
            label2.Size = new Size(146, 25);
            label2.TabIndex = 0;
            label2.Text = "26.3";
            label2.TextAlign = ContentAlignment.BottomCenter;
            // 
            // tlpWeek4
            // 
            tlpWeek4.ColumnCount = 1;
            tlpWeek4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpWeek4.Controls.Add(label3, 0, 0);
            tlpWeek4.Dock = DockStyle.Fill;
            tlpWeek4.Location = new Point(477, 3);
            tlpWeek4.Name = "tlpWeek4";
            tlpWeek4.RowCount = 3;
            tlpWeek4.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tlpWeek4.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpWeek4.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tlpWeek4.Size = new Size(155, 554);
            tlpWeek4.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(25, 45, 68);
            label3.Location = new Point(3, 0);
            label3.Name = "label3";
            label3.Size = new Size(149, 25);
            label3.TabIndex = 0;
            label3.Text = "25.6";
            label3.TextAlign = ContentAlignment.BottomCenter;
            // 
            // ucReports
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(245, 242, 236);
            Controls.Add(tlpReportsMain);
            Margin = new Padding(0);
            Name = "ucReports";
            Size = new Size(1294, 812);
            Load += ucReports_Load;
            tlpReportsMain.ResumeLayout(false);
            tlpReportsHeader.ResumeLayout(false);
            pnlReportsTitle.ResumeLayout(false);
            tlpReportsTitle.ResumeLayout(false);
            tlpReportsTitle.PerformLayout();
            tlpReportFilters.ResumeLayout(false);
            tlpReportStatistics.ResumeLayout(false);
            pnlTotalRevenue.ResumeLayout(false);
            tlpTotalRevenue.ResumeLayout(false);
            tlpTotalRevenue.PerformLayout();
            pnlAverageOccupancy.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            pnlTotalBookings.ResumeLayout(false);
            tlpTotalBookings.ResumeLayout(false);
            tlpTotalBookings.PerformLayout();
            panel1.ResumeLayout(false);
            tlpAverageDailyRate.ResumeLayout(false);
            tlpAverageDailyRate.PerformLayout();
            tlpReportsBody.ResumeLayout(false);
            pnlRevenueByWeek.ResumeLayout(false);
            tlpRevenueByWeek.ResumeLayout(false);
            tlpRevenueChartHeader.ResumeLayout(false);
            tlpRevenueChartHeader.PerformLayout();
            pnlRevenueChartArea.ResumeLayout(false);
            tlpRevenueBars.ResumeLayout(false);
            tlpWeek1.ResumeLayout(false);
            tlpWeek1.PerformLayout();
            tlpWeek2.ResumeLayout(false);
            tlpWeek2.PerformLayout();
            tlpWeek3.ResumeLayout(false);
            tlpWeek3.PerformLayout();
            tlpWeek4.ResumeLayout(false);
            tlpWeek4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpReportsMain;
        private TableLayoutPanel tlpReportsHeader;
        private Panel pnlReportsTitle;
        private TableLayoutPanel tlpReportsTitle;
        private Label lblReportsTitle;
        private Label lblReportsSubtitle;
        private TableLayoutPanel tlpReportFilters;
        private ComboBox cmbReportPeriod;
        private ComboBox cmbReportMonth;
        private Button btnGenerateReport;
        private Button btnExportReportPdf;
        private TableLayoutPanel tlpReportStatistics;
        private Panel pnlTotalRevenue;
        private TableLayoutPanel tlpTotalRevenue;
        private Label lblTotalRevenueTitle;
        private Label lblTotalRevenueAmount;
        private Label lblRevenueComparison;
        private Panel pnlAverageOccupancy;
        private TableLayoutPanel tableLayoutPanel1;
        private Label lblAverageOccupancyTitle;
        private Label lblAverageOccupancyAmount;
        private Label lblOccupancyComparison;
        private Panel pnlTotalBookings;
        private TableLayoutPanel tlpTotalBookings;
        private Label lblTotalBookingsTitle;
        private Label lblTotalBookingsAmount;
        private Label lblBookingsComparison;
        private Panel panel1;
        private TableLayoutPanel tlpAverageDailyRate;
        private Label lblAverageDailyRateTitle;
        private Label lblAverageDailyRateAmount;
        private Label lblAverageDailyRateComparison;
        private TableLayoutPanel tlpReportsBody;
        private Panel pnlRevenueByWeek;
        private TableLayoutPanel tlpRevenueByWeek;
        private TableLayoutPanel tlpRevenueChartHeader;
        private Label lblRevenueByWeekTitle;
        private Label lblRevenueChartUnit;
        private Panel pnlRevenueChartArea;
        private TableLayoutPanel tlpRevenueBars;
        private TableLayoutPanel tlpWeek1;
        private TableLayoutPanel tlpWeek2;
        private TableLayoutPanel tlpWeek3;
        private TableLayoutPanel tlpWeek4;
        private Label lblWeek1Revenue;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
