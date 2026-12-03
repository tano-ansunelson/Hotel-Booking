namespace Hotel_Booking.UserControls
{
    partial class ucCheckInOut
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
            tlpCheckInOutMain = new TableLayoutPanel();
            pnlCheckInOutHeader = new Panel();
            tlpCheckInOutHeader = new TableLayoutPanel();
            pnlHeader = new Panel();
            lblCheckInOutSubtitle = new Label();
            lblCheckInOutTitle = new Label();
            pnlCheckInOutMode = new Panel();
            tlpCheckInOutMode = new TableLayoutPanel();
            btnCheckInMode = new Button();
            btnCheckOutMode = new Button();
            tlpCheckInOutContent = new TableLayoutPanel();
            pnlExpectedArrivals = new Panel();
            tlpExpectedArrivals = new TableLayoutPanel();
            lblExpectedArrivals = new Label();
            pnlArrivalSearch = new Panel();
            tlpArrivalSearch = new TableLayoutPanel();
            lblArrivalSearchIcon = new Label();
            txtArrivalSearch = new TextBox();
            flpArrivalGuests = new FlowLayoutPanel();
            pnlArrivalGuest1042 = new Panel();
            tlpArrivalGuest1042 = new TableLayoutPanel();
            lblArrivalInitials1042 = new Label();
            tableLayoutPanel2 = new TableLayoutPanel();
            lblArrivalRoom1042 = new Label();
            lblArrivalTime1042 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            lblArrivalName1042 = new Label();
            lblArrivalBooking1042 = new Label();
            pnlCheckInDetails = new Panel();
            tlpCheckInDetails = new TableLayoutPanel();
            tlpCheckInGuestHeader = new TableLayoutPanel();
            lblCheckInGuestInitials = new Label();
            tlpCheckInGuestIdentity = new TableLayoutPanel();
            lblCheckInGuestName = new Label();
            lblCheckInBookingNumber = new Label();
            lblCheckInReadiness = new Label();
            tlpStaySummary = new TableLayoutPanel();
            pnlStayRoom = new Panel();
            tlpStayRoomTitle = new TableLayoutPanel();
            lblStayRoomTitle = new Label();
            lblStayRoomValue = new Label();
            pnlStayDates = new Panel();
            tlpStayDatesTitle = new TableLayoutPanel();
            lblStayDatesTitle = new Label();
            lblStayDatesValue = new Label();
            pnlStayBalance = new Panel();
            tlpStayBalanceTitle = new TableLayoutPanel();
            lblStayBalanceTitle = new Label();
            lblStayBalanceValue = new Label();
            tlpCheckInFields = new TableLayoutPanel();
            lblIDType = new Label();
            cmbIDType = new ComboBox();
            lblIDNumber = new Label();
            txtIDNumber = new TextBox();
            lblArrivalTime = new Label();
            txtArrivalTime = new TextBox();
            lblKeyCardsIssued = new Label();
            cmbKeyCardsIssued = new ComboBox();
            tlpCheckInVerification = new TableLayoutPanel();
            chkGuestIDVerified = new CheckBox();
            chkRegistrationSigned = new CheckBox();
            chkDepositCollected = new CheckBox();
            tlpCheckInActions = new TableLayoutPanel();
            btnCompleteCheckIn = new Button();
            btnPrintRegistration = new Button();
            tlpCheckInOutMain.SuspendLayout();
            pnlCheckInOutHeader.SuspendLayout();
            tlpCheckInOutHeader.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlCheckInOutMode.SuspendLayout();
            tlpCheckInOutMode.SuspendLayout();
            tlpCheckInOutContent.SuspendLayout();
            pnlExpectedArrivals.SuspendLayout();
            tlpExpectedArrivals.SuspendLayout();
            pnlArrivalSearch.SuspendLayout();
            tlpArrivalSearch.SuspendLayout();
            flpArrivalGuests.SuspendLayout();
            pnlArrivalGuest1042.SuspendLayout();
            tlpArrivalGuest1042.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            pnlCheckInDetails.SuspendLayout();
            tlpCheckInDetails.SuspendLayout();
            tlpCheckInGuestHeader.SuspendLayout();
            tlpCheckInGuestIdentity.SuspendLayout();
            tlpStaySummary.SuspendLayout();
            pnlStayRoom.SuspendLayout();
            tlpStayRoomTitle.SuspendLayout();
            pnlStayDates.SuspendLayout();
            tlpStayDatesTitle.SuspendLayout();
            pnlStayBalance.SuspendLayout();
            tlpStayBalanceTitle.SuspendLayout();
            tlpCheckInFields.SuspendLayout();
            tlpCheckInVerification.SuspendLayout();
            tlpCheckInActions.SuspendLayout();
            SuspendLayout();
            // 
            // tlpCheckInOutMain
            // 
            tlpCheckInOutMain.ColumnCount = 1;
            tlpCheckInOutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCheckInOutMain.Controls.Add(pnlCheckInOutHeader, 0, 0);
            tlpCheckInOutMain.Controls.Add(tlpCheckInOutContent, 0, 1);
            tlpCheckInOutMain.Dock = DockStyle.Fill;
            tlpCheckInOutMain.Location = new Point(0, 0);
            tlpCheckInOutMain.Margin = new Padding(0);
            tlpCheckInOutMain.Name = "tlpCheckInOutMain";
            tlpCheckInOutMain.Padding = new Padding(32, 25, 32, 28);
            tlpCheckInOutMain.RowCount = 2;
            tlpCheckInOutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            tlpCheckInOutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCheckInOutMain.Size = new Size(1290, 694);
            tlpCheckInOutMain.TabIndex = 0;
            tlpCheckInOutMain.Paint += tlpCheckInOutMain_Paint;
            // 
            // pnlCheckInOutHeader
            // 
            pnlCheckInOutHeader.Controls.Add(tlpCheckInOutHeader);
            pnlCheckInOutHeader.Dock = DockStyle.Fill;
            pnlCheckInOutHeader.Location = new Point(32, 25);
            pnlCheckInOutHeader.Margin = new Padding(0, 0, 0, 15);
            pnlCheckInOutHeader.Name = "pnlCheckInOutHeader";
            pnlCheckInOutHeader.Size = new Size(1226, 65);
            pnlCheckInOutHeader.TabIndex = 0;
            // 
            // tlpCheckInOutHeader
            // 
            tlpCheckInOutHeader.ColumnCount = 2;
            tlpCheckInOutHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpCheckInOutHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpCheckInOutHeader.Controls.Add(pnlHeader, 0, 0);
            tlpCheckInOutHeader.Controls.Add(pnlCheckInOutMode, 1, 0);
            tlpCheckInOutHeader.Dock = DockStyle.Fill;
            tlpCheckInOutHeader.Location = new Point(0, 0);
            tlpCheckInOutHeader.Margin = new Padding(0);
            tlpCheckInOutHeader.Name = "tlpCheckInOutHeader";
            tlpCheckInOutHeader.RowCount = 1;
            tlpCheckInOutHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCheckInOutHeader.Size = new Size(1226, 65);
            tlpCheckInOutHeader.TabIndex = 0;
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblCheckInOutSubtitle);
            pnlHeader.Controls.Add(lblCheckInOutTitle);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(796, 65);
            pnlHeader.TabIndex = 0;
            // 
            // lblCheckInOutSubtitle
            // 
            lblCheckInOutSubtitle.AutoSize = true;
            lblCheckInOutSubtitle.ForeColor = Color.FromArgb(105, 119, 139);
            lblCheckInOutSubtitle.Location = new Point(0, 43);
            lblCheckInOutSubtitle.Name = "lblCheckInOutSubtitle";
            lblCheckInOutSubtitle.Size = new Size(318, 20);
            lblCheckInOutSubtitle.TabIndex = 1;
            lblCheckInOutSubtitle.Text = "Welcome arriving guests and settle departures.";
            // 
            // lblCheckInOutTitle
            // 
            lblCheckInOutTitle.AutoSize = true;
            lblCheckInOutTitle.Font = new Font("Georgia", 21F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCheckInOutTitle.ForeColor = Color.FromArgb(25, 45, 68);
            lblCheckInOutTitle.Location = new Point(0, 0);
            lblCheckInOutTitle.Name = "lblCheckInOutTitle";
            lblCheckInOutTitle.Size = new Size(395, 41);
            lblCheckInOutTitle.TabIndex = 0;
            lblCheckInOutTitle.Text = "Check-in / Check-out";
            // 
            // pnlCheckInOutMode
            // 
            pnlCheckInOutMode.BackColor = Color.FromArgb(235, 231, 220);
            pnlCheckInOutMode.Controls.Add(tlpCheckInOutMode);
            pnlCheckInOutMode.Dock = DockStyle.Right;
            pnlCheckInOutMode.Location = new Point(1012, 8);
            pnlCheckInOutMode.Margin = new Padding(0, 8, 0, 0);
            pnlCheckInOutMode.Name = "pnlCheckInOutMode";
            pnlCheckInOutMode.Padding = new Padding(4);
            pnlCheckInOutMode.Size = new Size(214, 57);
            pnlCheckInOutMode.TabIndex = 1;
            // 
            // tlpCheckInOutMode
            // 
            tlpCheckInOutMode.ColumnCount = 2;
            tlpCheckInOutMode.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpCheckInOutMode.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpCheckInOutMode.Controls.Add(btnCheckInMode, 0, 0);
            tlpCheckInOutMode.Controls.Add(btnCheckOutMode, 1, 0);
            tlpCheckInOutMode.Dock = DockStyle.Fill;
            tlpCheckInOutMode.Location = new Point(4, 4);
            tlpCheckInOutMode.Name = "tlpCheckInOutMode";
            tlpCheckInOutMode.RowCount = 1;
            tlpCheckInOutMode.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpCheckInOutMode.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpCheckInOutMode.Size = new Size(206, 49);
            tlpCheckInOutMode.TabIndex = 0;
            // 
            // btnCheckInMode
            // 
            btnCheckInMode.BackColor = Color.FromArgb(20, 43, 70);
            btnCheckInMode.Dock = DockStyle.Fill;
            btnCheckInMode.FlatAppearance.BorderSize = 0;
            btnCheckInMode.FlatStyle = FlatStyle.Flat;
            btnCheckInMode.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCheckInMode.ForeColor = Color.White;
            btnCheckInMode.Location = new Point(0, 0);
            btnCheckInMode.Margin = new Padding(0);
            btnCheckInMode.Name = "btnCheckInMode";
            btnCheckInMode.Size = new Size(103, 49);
            btnCheckInMode.TabIndex = 0;
            btnCheckInMode.Text = "Check-in";
            btnCheckInMode.UseVisualStyleBackColor = false;
            // 
            // btnCheckOutMode
            // 
            btnCheckOutMode.Dock = DockStyle.Fill;
            btnCheckOutMode.FlatAppearance.BorderSize = 0;
            btnCheckOutMode.FlatStyle = FlatStyle.Flat;
            btnCheckOutMode.ForeColor = Color.FromArgb(25, 45, 68);
            btnCheckOutMode.Location = new Point(103, 0);
            btnCheckOutMode.Margin = new Padding(0);
            btnCheckOutMode.Name = "btnCheckOutMode";
            btnCheckOutMode.Size = new Size(103, 49);
            btnCheckOutMode.TabIndex = 1;
            btnCheckOutMode.Text = "Check-out";
            btnCheckOutMode.UseVisualStyleBackColor = true;
            // 
            // tlpCheckInOutContent
            // 
            tlpCheckInOutContent.ColumnCount = 2;
            tlpCheckInOutContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43F));
            tlpCheckInOutContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57F));
            tlpCheckInOutContent.Controls.Add(pnlExpectedArrivals, 0, 0);
            tlpCheckInOutContent.Controls.Add(pnlCheckInDetails, 1, 0);
            tlpCheckInOutContent.Dock = DockStyle.Fill;
            tlpCheckInOutContent.Location = new Point(32, 105);
            tlpCheckInOutContent.Margin = new Padding(0);
            tlpCheckInOutContent.Name = "tlpCheckInOutContent";
            tlpCheckInOutContent.RowCount = 1;
            tlpCheckInOutContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCheckInOutContent.Size = new Size(1226, 561);
            tlpCheckInOutContent.TabIndex = 1;
            // 
            // pnlExpectedArrivals
            // 
            pnlExpectedArrivals.BackColor = Color.White;
            pnlExpectedArrivals.BorderStyle = BorderStyle.FixedSingle;
            pnlExpectedArrivals.Controls.Add(tlpExpectedArrivals);
            pnlExpectedArrivals.Dock = DockStyle.Fill;
            pnlExpectedArrivals.Location = new Point(0, 0);
            pnlExpectedArrivals.Margin = new Padding(0, 0, 10, 0);
            pnlExpectedArrivals.Name = "pnlExpectedArrivals";
            pnlExpectedArrivals.Padding = new Padding(20, 15, 20, 15);
            pnlExpectedArrivals.Size = new Size(517, 561);
            pnlExpectedArrivals.TabIndex = 0;
            // 
            // tlpExpectedArrivals
            // 
            tlpExpectedArrivals.ColumnCount = 1;
            tlpExpectedArrivals.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpExpectedArrivals.Controls.Add(lblExpectedArrivals, 0, 0);
            tlpExpectedArrivals.Controls.Add(pnlArrivalSearch, 0, 1);
            tlpExpectedArrivals.Controls.Add(flpArrivalGuests, 0, 2);
            tlpExpectedArrivals.Dock = DockStyle.Fill;
            tlpExpectedArrivals.Location = new Point(20, 15);
            tlpExpectedArrivals.Margin = new Padding(0);
            tlpExpectedArrivals.Name = "tlpExpectedArrivals";
            tlpExpectedArrivals.RowCount = 3;
            tlpExpectedArrivals.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tlpExpectedArrivals.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpExpectedArrivals.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpExpectedArrivals.Size = new Size(475, 529);
            tlpExpectedArrivals.TabIndex = 0;
            // 
            // lblExpectedArrivals
            // 
            lblExpectedArrivals.AutoSize = true;
            lblExpectedArrivals.Dock = DockStyle.Fill;
            lblExpectedArrivals.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblExpectedArrivals.ForeColor = Color.FromArgb(25, 45, 68);
            lblExpectedArrivals.Location = new Point(3, 0);
            lblExpectedArrivals.Name = "lblExpectedArrivals";
            lblExpectedArrivals.Size = new Size(469, 35);
            lblExpectedArrivals.TabIndex = 0;
            lblExpectedArrivals.Text = "Expected Arrivals Today";
            lblExpectedArrivals.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlArrivalSearch
            // 
            pnlArrivalSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlArrivalSearch.Controls.Add(tlpArrivalSearch);
            pnlArrivalSearch.Dock = DockStyle.Fill;
            pnlArrivalSearch.Location = new Point(0, 38);
            pnlArrivalSearch.Margin = new Padding(0, 3, 0, 7);
            pnlArrivalSearch.Name = "pnlArrivalSearch";
            pnlArrivalSearch.Padding = new Padding(8, 2, 8, 2);
            pnlArrivalSearch.Size = new Size(475, 38);
            pnlArrivalSearch.TabIndex = 1;
            // 
            // tlpArrivalSearch
            // 
            tlpArrivalSearch.ColumnCount = 2;
            tlpArrivalSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 32F));
            tlpArrivalSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpArrivalSearch.Controls.Add(lblArrivalSearchIcon, 0, 0);
            tlpArrivalSearch.Controls.Add(txtArrivalSearch, 1, 0);
            tlpArrivalSearch.Dock = DockStyle.Fill;
            tlpArrivalSearch.Location = new Point(8, 2);
            tlpArrivalSearch.Name = "tlpArrivalSearch";
            tlpArrivalSearch.RowCount = 1;
            tlpArrivalSearch.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpArrivalSearch.Size = new Size(457, 32);
            tlpArrivalSearch.TabIndex = 0;
            // 
            // lblArrivalSearchIcon
            // 
            lblArrivalSearchIcon.AutoSize = true;
            lblArrivalSearchIcon.Dock = DockStyle.Fill;
            lblArrivalSearchIcon.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblArrivalSearchIcon.ForeColor = Color.FromArgb(105, 119, 139);
            lblArrivalSearchIcon.Location = new Point(3, 0);
            lblArrivalSearchIcon.Name = "lblArrivalSearchIcon";
            lblArrivalSearchIcon.Size = new Size(26, 32);
            lblArrivalSearchIcon.TabIndex = 0;
            lblArrivalSearchIcon.Text = "⌕";
            lblArrivalSearchIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtArrivalSearch
            // 
            txtArrivalSearch.BorderStyle = BorderStyle.None;
            txtArrivalSearch.Dock = DockStyle.Fill;
            txtArrivalSearch.Location = new Point(32, 0);
            txtArrivalSearch.Margin = new Padding(0);
            txtArrivalSearch.Name = "txtArrivalSearch";
            txtArrivalSearch.PlaceholderText = "Find by guest or booking no.";
            txtArrivalSearch.Size = new Size(425, 20);
            txtArrivalSearch.TabIndex = 1;
            // 
            // flpArrivalGuests
            // 
            flpArrivalGuests.AutoScroll = true;
            flpArrivalGuests.Controls.Add(pnlArrivalGuest1042);
            flpArrivalGuests.Dock = DockStyle.Fill;
            flpArrivalGuests.FlowDirection = FlowDirection.TopDown;
            flpArrivalGuests.Location = new Point(0, 83);
            flpArrivalGuests.Margin = new Padding(0);
            flpArrivalGuests.Name = "flpArrivalGuests";
            flpArrivalGuests.Padding = new Padding(0, 3, 0, 0);
            flpArrivalGuests.Size = new Size(475, 446);
            flpArrivalGuests.TabIndex = 2;
            flpArrivalGuests.WrapContents = false;
            // 
            // pnlArrivalGuest1042
            // 
            pnlArrivalGuest1042.BackColor = Color.FromArgb(250, 242, 222);
            pnlArrivalGuest1042.BorderStyle = BorderStyle.FixedSingle;
            pnlArrivalGuest1042.Controls.Add(tlpArrivalGuest1042);
            pnlArrivalGuest1042.Location = new Point(0, 3);
            pnlArrivalGuest1042.Margin = new Padding(0, 0, 0, 7);
            pnlArrivalGuest1042.Name = "pnlArrivalGuest1042";
            pnlArrivalGuest1042.Padding = new Padding(12, 6, 10, 6);
            pnlArrivalGuest1042.Size = new Size(451, 52);
            pnlArrivalGuest1042.TabIndex = 0;
            // 
            // tlpArrivalGuest1042
            // 
            tlpArrivalGuest1042.ColumnCount = 3;
            tlpArrivalGuest1042.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            tlpArrivalGuest1042.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpArrivalGuest1042.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50F));
            tlpArrivalGuest1042.Controls.Add(lblArrivalInitials1042, 0, 0);
            tlpArrivalGuest1042.Controls.Add(tableLayoutPanel2, 2, 0);
            tlpArrivalGuest1042.Controls.Add(tableLayoutPanel1, 1, 0);
            tlpArrivalGuest1042.Dock = DockStyle.Fill;
            tlpArrivalGuest1042.Location = new Point(12, 6);
            tlpArrivalGuest1042.Name = "tlpArrivalGuest1042";
            tlpArrivalGuest1042.RowCount = 1;
            tlpArrivalGuest1042.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpArrivalGuest1042.Size = new Size(427, 38);
            tlpArrivalGuest1042.TabIndex = 0;
            // 
            // lblArrivalInitials1042
            // 
            lblArrivalInitials1042.AutoSize = true;
            lblArrivalInitials1042.BackColor = Color.FromArgb(20, 43, 70);
            lblArrivalInitials1042.Dock = DockStyle.Fill;
            lblArrivalInitials1042.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblArrivalInitials1042.ForeColor = Color.White;
            lblArrivalInitials1042.Location = new Point(3, 0);
            lblArrivalInitials1042.Name = "lblArrivalInitials1042";
            lblArrivalInitials1042.Size = new Size(34, 38);
            lblArrivalInitials1042.TabIndex = 0;
            lblArrivalInitials1042.Text = "OB";
            lblArrivalInitials1042.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(lblArrivalRoom1042, 0, 0);
            tableLayoutPanel2.Controls.Add(lblArrivalTime1042, 0, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(380, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(44, 32);
            tableLayoutPanel2.TabIndex = 1;
            // 
            // lblArrivalRoom1042
            // 
            lblArrivalRoom1042.AutoSize = true;
            lblArrivalRoom1042.Dock = DockStyle.Fill;
            lblArrivalRoom1042.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblArrivalRoom1042.ForeColor = Color.FromArgb(25, 45, 68);
            lblArrivalRoom1042.Location = new Point(3, 0);
            lblArrivalRoom1042.Name = "lblArrivalRoom1042";
            lblArrivalRoom1042.Size = new Size(38, 16);
            lblArrivalRoom1042.TabIndex = 0;
            lblArrivalRoom1042.Text = "204";
            lblArrivalRoom1042.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblArrivalTime1042
            // 
            lblArrivalTime1042.AutoSize = true;
            lblArrivalTime1042.Dock = DockStyle.Fill;
            lblArrivalTime1042.Font = new Font("Segoe UI", 8F);
            lblArrivalTime1042.ForeColor = Color.FromArgb(105, 119, 139);
            lblArrivalTime1042.Location = new Point(3, 16);
            lblArrivalTime1042.Name = "lblArrivalTime1042";
            lblArrivalTime1042.Size = new Size(38, 16);
            lblArrivalTime1042.TabIndex = 1;
            lblArrivalTime1042.Text = "11:30";
            lblArrivalTime1042.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(lblArrivalName1042, 0, 0);
            tableLayoutPanel1.Controls.Add(lblArrivalBooking1042, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tableLayoutPanel1.Location = new Point(43, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(331, 32);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // lblArrivalName1042
            // 
            lblArrivalName1042.AutoSize = true;
            lblArrivalName1042.Dock = DockStyle.Fill;
            lblArrivalName1042.ForeColor = Color.FromArgb(25, 45, 68);
            lblArrivalName1042.Location = new Point(3, 0);
            lblArrivalName1042.Name = "lblArrivalName1042";
            lblArrivalName1042.Size = new Size(325, 16);
            lblArrivalName1042.TabIndex = 0;
            lblArrivalName1042.Text = "Olivia Bennett";
            lblArrivalName1042.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblArrivalBooking1042
            // 
            lblArrivalBooking1042.AutoSize = true;
            lblArrivalBooking1042.Dock = DockStyle.Fill;
            lblArrivalBooking1042.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblArrivalBooking1042.Location = new Point(3, 16);
            lblArrivalBooking1042.Name = "lblArrivalBooking1042";
            lblArrivalBooking1042.Size = new Size(325, 16);
            lblArrivalBooking1042.TabIndex = 1;
            lblArrivalBooking1042.Text = "BK-1042 · Deluxe King";
            lblArrivalBooking1042.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCheckInDetails
            // 
            pnlCheckInDetails.BackColor = Color.White;
            pnlCheckInDetails.BorderStyle = BorderStyle.FixedSingle;
            pnlCheckInDetails.Controls.Add(tlpCheckInDetails);
            pnlCheckInDetails.Dock = DockStyle.Fill;
            pnlCheckInDetails.Location = new Point(537, 0);
            pnlCheckInDetails.Margin = new Padding(10, 0, 0, 0);
            pnlCheckInDetails.Name = "pnlCheckInDetails";
            pnlCheckInDetails.Padding = new Padding(24, 18, 24, 18);
            pnlCheckInDetails.Size = new Size(689, 561);
            pnlCheckInDetails.TabIndex = 1;
            // 
            // tlpCheckInDetails
            // 
            tlpCheckInDetails.ColumnCount = 1;
            tlpCheckInDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCheckInDetails.Controls.Add(tlpCheckInGuestHeader, 0, 0);
            tlpCheckInDetails.Controls.Add(tlpStaySummary, 0, 1);
            tlpCheckInDetails.Controls.Add(tlpCheckInFields, 0, 2);
            tlpCheckInDetails.Controls.Add(tlpCheckInVerification, 0, 3);
            tlpCheckInDetails.Controls.Add(tlpCheckInActions, 0, 4);
            tlpCheckInDetails.Dock = DockStyle.Fill;
            tlpCheckInDetails.Location = new Point(24, 18);
            tlpCheckInDetails.Margin = new Padding(0);
            tlpCheckInDetails.Name = "tlpCheckInDetails";
            tlpCheckInDetails.RowCount = 5;
            tlpCheckInDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            tlpCheckInDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 85F));
            tlpCheckInDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 145F));
            tlpCheckInDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            tlpCheckInDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCheckInDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpCheckInDetails.Size = new Size(639, 523);
            tlpCheckInDetails.TabIndex = 0;
            // 
            // tlpCheckInGuestHeader
            // 
            tlpCheckInGuestHeader.ColumnCount = 3;
            tlpCheckInGuestHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 58F));
            tlpCheckInGuestHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCheckInGuestHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
            tlpCheckInGuestHeader.Controls.Add(lblCheckInGuestInitials, 0, 0);
            tlpCheckInGuestHeader.Controls.Add(tlpCheckInGuestIdentity, 1, 0);
            tlpCheckInGuestHeader.Controls.Add(lblCheckInReadiness, 2, 0);
            tlpCheckInGuestHeader.Dock = DockStyle.Fill;
            tlpCheckInGuestHeader.Location = new Point(0, 0);
            tlpCheckInGuestHeader.Margin = new Padding(0);
            tlpCheckInGuestHeader.Name = "tlpCheckInGuestHeader";
            tlpCheckInGuestHeader.RowCount = 1;
            tlpCheckInGuestHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCheckInGuestHeader.Size = new Size(639, 65);
            tlpCheckInGuestHeader.TabIndex = 0;
            // 
            // lblCheckInGuestInitials
            // 
            lblCheckInGuestInitials.AutoSize = true;
            lblCheckInGuestInitials.BackColor = Color.FromArgb(20, 43, 70);
            lblCheckInGuestInitials.Dock = DockStyle.Fill;
            lblCheckInGuestInitials.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCheckInGuestInitials.ForeColor = Color.White;
            lblCheckInGuestInitials.Location = new Point(3, 0);
            lblCheckInGuestInitials.Name = "lblCheckInGuestInitials";
            lblCheckInGuestInitials.Size = new Size(52, 65);
            lblCheckInGuestInitials.TabIndex = 0;
            lblCheckInGuestInitials.Text = "OB";
            lblCheckInGuestInitials.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tlpCheckInGuestIdentity
            // 
            tlpCheckInGuestIdentity.ColumnCount = 1;
            tlpCheckInGuestIdentity.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpCheckInGuestIdentity.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpCheckInGuestIdentity.Controls.Add(lblCheckInGuestName, 0, 0);
            tlpCheckInGuestIdentity.Controls.Add(lblCheckInBookingNumber, 0, 1);
            tlpCheckInGuestIdentity.Dock = DockStyle.Fill;
            tlpCheckInGuestIdentity.Location = new Point(61, 3);
            tlpCheckInGuestIdentity.Name = "tlpCheckInGuestIdentity";
            tlpCheckInGuestIdentity.RowCount = 2;
            tlpCheckInGuestIdentity.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpCheckInGuestIdentity.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpCheckInGuestIdentity.Size = new Size(430, 59);
            tlpCheckInGuestIdentity.TabIndex = 1;
            // 
            // lblCheckInGuestName
            // 
            lblCheckInGuestName.AutoSize = true;
            lblCheckInGuestName.Dock = DockStyle.Fill;
            lblCheckInGuestName.Font = new Font("Georgia", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCheckInGuestName.ForeColor = Color.FromArgb(25, 45, 68);
            lblCheckInGuestName.Location = new Point(3, 0);
            lblCheckInGuestName.Name = "lblCheckInGuestName";
            lblCheckInGuestName.Size = new Size(424, 29);
            lblCheckInGuestName.TabIndex = 0;
            lblCheckInGuestName.Text = "Olivia Bennett";
            lblCheckInGuestName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCheckInBookingNumber
            // 
            lblCheckInBookingNumber.AutoSize = true;
            lblCheckInBookingNumber.Dock = DockStyle.Fill;
            lblCheckInBookingNumber.ForeColor = Color.FromArgb(105, 119, 139);
            lblCheckInBookingNumber.Location = new Point(3, 29);
            lblCheckInBookingNumber.Name = "lblCheckInBookingNumber";
            lblCheckInBookingNumber.Size = new Size(424, 30);
            lblCheckInBookingNumber.TabIndex = 1;
            lblCheckInBookingNumber.Text = "BK-1042 · 0241 234 567";
            lblCheckInBookingNumber.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCheckInReadiness
            // 
            lblCheckInReadiness.AutoSize = true;
            lblCheckInReadiness.BackColor = Color.FromArgb(225, 241, 232);
            lblCheckInReadiness.Dock = DockStyle.Fill;
            lblCheckInReadiness.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCheckInReadiness.ForeColor = Color.FromArgb(31, 112, 83);
            lblCheckInReadiness.Location = new Point(497, 0);
            lblCheckInReadiness.Name = "lblCheckInReadiness";
            lblCheckInReadiness.Size = new Size(139, 65);
            lblCheckInReadiness.TabIndex = 2;
            lblCheckInReadiness.Text = "Ready to check in";
            lblCheckInReadiness.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tlpStaySummary
            // 
            tlpStaySummary.ColumnCount = 3;
            tlpStaySummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tlpStaySummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tlpStaySummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tlpStaySummary.Controls.Add(pnlStayRoom, 0, 0);
            tlpStaySummary.Controls.Add(pnlStayDates, 1, 0);
            tlpStaySummary.Controls.Add(pnlStayBalance, 2, 0);
            tlpStaySummary.Dock = DockStyle.Fill;
            tlpStaySummary.Location = new Point(0, 65);
            tlpStaySummary.Margin = new Padding(0);
            tlpStaySummary.Name = "tlpStaySummary";
            tlpStaySummary.RowCount = 1;
            tlpStaySummary.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStaySummary.Size = new Size(639, 85);
            tlpStaySummary.TabIndex = 1;
            // 
            // pnlStayRoom
            // 
            pnlStayRoom.BackColor = Color.FromArgb(245, 242, 236);
            pnlStayRoom.Controls.Add(tlpStayRoomTitle);
            pnlStayRoom.Dock = DockStyle.Fill;
            pnlStayRoom.Location = new Point(0, 3);
            pnlStayRoom.Margin = new Padding(0, 3, 12, 3);
            pnlStayRoom.Name = "pnlStayRoom";
            pnlStayRoom.Padding = new Padding(12, 8, 8, 8);
            pnlStayRoom.Size = new Size(201, 79);
            pnlStayRoom.TabIndex = 0;
            // 
            // tlpStayRoomTitle
            // 
            tlpStayRoomTitle.ColumnCount = 1;
            tlpStayRoomTitle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpStayRoomTitle.Controls.Add(lblStayRoomTitle, 0, 0);
            tlpStayRoomTitle.Controls.Add(lblStayRoomValue, 0, 1);
            tlpStayRoomTitle.Dock = DockStyle.Fill;
            tlpStayRoomTitle.Location = new Point(12, 8);
            tlpStayRoomTitle.Name = "tlpStayRoomTitle";
            tlpStayRoomTitle.RowCount = 2;
            tlpStayRoomTitle.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpStayRoomTitle.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStayRoomTitle.Size = new Size(181, 63);
            tlpStayRoomTitle.TabIndex = 0;
            // 
            // lblStayRoomTitle
            // 
            lblStayRoomTitle.AutoSize = true;
            lblStayRoomTitle.Dock = DockStyle.Fill;
            lblStayRoomTitle.Font = new Font("Segoe UI", 7.5F);
            lblStayRoomTitle.ForeColor = Color.FromArgb(105, 119, 139);
            lblStayRoomTitle.Location = new Point(3, 0);
            lblStayRoomTitle.Name = "lblStayRoomTitle";
            lblStayRoomTitle.Size = new Size(175, 20);
            lblStayRoomTitle.TabIndex = 0;
            lblStayRoomTitle.Text = "ROOM";
            // 
            // lblStayRoomValue
            // 
            lblStayRoomValue.AutoSize = true;
            lblStayRoomValue.Dock = DockStyle.Fill;
            lblStayRoomValue.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStayRoomValue.ForeColor = Color.FromArgb(25, 45, 68);
            lblStayRoomValue.Location = new Point(3, 20);
            lblStayRoomValue.Name = "lblStayRoomValue";
            lblStayRoomValue.Size = new Size(175, 43);
            lblStayRoomValue.TabIndex = 1;
            lblStayRoomValue.Text = "204 · Deluxe King";
            // 
            // pnlStayDates
            // 
            pnlStayDates.BackColor = Color.FromArgb(245, 242, 236);
            pnlStayDates.Controls.Add(tlpStayDatesTitle);
            pnlStayDates.Dock = DockStyle.Fill;
            pnlStayDates.Location = new Point(213, 3);
            pnlStayDates.Margin = new Padding(0, 3, 12, 3);
            pnlStayDates.Name = "pnlStayDates";
            pnlStayDates.Padding = new Padding(12, 8, 8, 8);
            pnlStayDates.Size = new Size(201, 79);
            pnlStayDates.TabIndex = 1;
            // 
            // tlpStayDatesTitle
            // 
            tlpStayDatesTitle.ColumnCount = 1;
            tlpStayDatesTitle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpStayDatesTitle.Controls.Add(lblStayDatesTitle, 0, 0);
            tlpStayDatesTitle.Controls.Add(lblStayDatesValue, 0, 1);
            tlpStayDatesTitle.Dock = DockStyle.Fill;
            tlpStayDatesTitle.Location = new Point(12, 8);
            tlpStayDatesTitle.Name = "tlpStayDatesTitle";
            tlpStayDatesTitle.RowCount = 2;
            tlpStayDatesTitle.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tlpStayDatesTitle.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStayDatesTitle.Size = new Size(181, 63);
            tlpStayDatesTitle.TabIndex = 0;
            // 
            // lblStayDatesTitle
            // 
            lblStayDatesTitle.AutoSize = true;
            lblStayDatesTitle.Dock = DockStyle.Fill;
            lblStayDatesTitle.Font = new Font("Segoe UI", 7.5F);
            lblStayDatesTitle.ForeColor = Color.FromArgb(105, 119, 139);
            lblStayDatesTitle.Location = new Point(3, 0);
            lblStayDatesTitle.Name = "lblStayDatesTitle";
            lblStayDatesTitle.Size = new Size(175, 25);
            lblStayDatesTitle.TabIndex = 0;
            lblStayDatesTitle.Text = "STAY";
            // 
            // lblStayDatesValue
            // 
            lblStayDatesValue.AutoSize = true;
            lblStayDatesValue.Dock = DockStyle.Fill;
            lblStayDatesValue.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStayDatesValue.ForeColor = Color.FromArgb(25, 45, 68);
            lblStayDatesValue.Location = new Point(3, 25);
            lblStayDatesValue.Name = "lblStayDatesValue";
            lblStayDatesValue.Size = new Size(175, 38);
            lblStayDatesValue.TabIndex = 1;
            lblStayDatesValue.Text = "17 to 20 Nov · 3 nights";
            // 
            // pnlStayBalance
            // 
            pnlStayBalance.BackColor = Color.FromArgb(245, 242, 236);
            pnlStayBalance.Controls.Add(tlpStayBalanceTitle);
            pnlStayBalance.Dock = DockStyle.Fill;
            pnlStayBalance.Location = new Point(426, 3);
            pnlStayBalance.Margin = new Padding(0, 3, 0, 3);
            pnlStayBalance.Name = "pnlStayBalance";
            pnlStayBalance.Padding = new Padding(12, 8, 8, 8);
            pnlStayBalance.Size = new Size(213, 79);
            pnlStayBalance.TabIndex = 2;
            // 
            // tlpStayBalanceTitle
            // 
            tlpStayBalanceTitle.ColumnCount = 1;
            tlpStayBalanceTitle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpStayBalanceTitle.Controls.Add(lblStayBalanceTitle, 0, 0);
            tlpStayBalanceTitle.Controls.Add(lblStayBalanceValue, 0, 1);
            tlpStayBalanceTitle.Dock = DockStyle.Fill;
            tlpStayBalanceTitle.Location = new Point(12, 8);
            tlpStayBalanceTitle.Name = "tlpStayBalanceTitle";
            tlpStayBalanceTitle.RowCount = 2;
            tlpStayBalanceTitle.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tlpStayBalanceTitle.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStayBalanceTitle.Size = new Size(193, 63);
            tlpStayBalanceTitle.TabIndex = 0;
            // 
            // lblStayBalanceTitle
            // 
            lblStayBalanceTitle.AutoSize = true;
            lblStayBalanceTitle.Dock = DockStyle.Fill;
            lblStayBalanceTitle.Font = new Font("Segoe UI", 7.5F);
            lblStayBalanceTitle.ForeColor = Color.FromArgb(105, 119, 139);
            lblStayBalanceTitle.Location = new Point(3, 0);
            lblStayBalanceTitle.Name = "lblStayBalanceTitle";
            lblStayBalanceTitle.Size = new Size(187, 25);
            lblStayBalanceTitle.TabIndex = 0;
            lblStayBalanceTitle.Text = "BALANCE DUE";
            // 
            // lblStayBalanceValue
            // 
            lblStayBalanceValue.AutoSize = true;
            lblStayBalanceValue.Dock = DockStyle.Fill;
            lblStayBalanceValue.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStayBalanceValue.ForeColor = Color.FromArgb(25, 45, 68);
            lblStayBalanceValue.Location = new Point(3, 25);
            lblStayBalanceValue.Name = "lblStayBalanceValue";
            lblStayBalanceValue.Size = new Size(187, 38);
            lblStayBalanceValue.TabIndex = 1;
            lblStayBalanceValue.Text = "GHS 1,242.50";
            // 
            // tlpCheckInFields
            // 
            tlpCheckInFields.ColumnCount = 2;
            tlpCheckInFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpCheckInFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpCheckInFields.Controls.Add(lblIDType, 0, 0);
            tlpCheckInFields.Controls.Add(cmbIDType, 0, 1);
            tlpCheckInFields.Controls.Add(lblIDNumber, 1, 0);
            tlpCheckInFields.Controls.Add(txtIDNumber, 1, 1);
            tlpCheckInFields.Controls.Add(lblArrivalTime, 0, 2);
            tlpCheckInFields.Controls.Add(txtArrivalTime, 0, 3);
            tlpCheckInFields.Controls.Add(lblKeyCardsIssued, 1, 2);
            tlpCheckInFields.Controls.Add(cmbKeyCardsIssued, 1, 3);
            tlpCheckInFields.Dock = DockStyle.Fill;
            tlpCheckInFields.Location = new Point(0, 150);
            tlpCheckInFields.Margin = new Padding(0);
            tlpCheckInFields.Name = "tlpCheckInFields";
            tlpCheckInFields.RowCount = 4;
            tlpCheckInFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tlpCheckInFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tlpCheckInFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tlpCheckInFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tlpCheckInFields.Size = new Size(639, 145);
            tlpCheckInFields.TabIndex = 2;
            // 
            // lblIDType
            // 
            lblIDType.AutoSize = true;
            lblIDType.Dock = DockStyle.Fill;
            lblIDType.Font = new Font("Segoe UI", 8.5F);
            lblIDType.ForeColor = Color.FromArgb(25, 45, 68);
            lblIDType.Location = new Point(3, 0);
            lblIDType.Name = "lblIDType";
            lblIDType.Size = new Size(313, 25);
            lblIDType.TabIndex = 0;
            lblIDType.Text = "ID type";
            // 
            // cmbIDType
            // 
            cmbIDType.Dock = DockStyle.Fill;
            cmbIDType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIDType.FormattingEnabled = true;
            cmbIDType.Items.AddRange(new object[] { "Passport", "Ghana Card", "Voter ID", "Driver's License", "Other" });
            cmbIDType.Location = new Point(0, 27);
            cmbIDType.Margin = new Padding(0, 2, 10, 4);
            cmbIDType.Name = "cmbIDType";
            cmbIDType.Size = new Size(309, 28);
            cmbIDType.TabIndex = 1;
            // 
            // lblIDNumber
            // 
            lblIDNumber.AutoSize = true;
            lblIDNumber.Dock = DockStyle.Fill;
            lblIDNumber.Font = new Font("Segoe UI", 8.5F);
            lblIDNumber.ForeColor = Color.FromArgb(25, 45, 68);
            lblIDNumber.Location = new Point(322, 0);
            lblIDNumber.Name = "lblIDNumber";
            lblIDNumber.Size = new Size(314, 25);
            lblIDNumber.TabIndex = 2;
            lblIDNumber.Text = "ID number";
            // 
            // txtIDNumber
            // 
            txtIDNumber.Dock = DockStyle.Fill;
            txtIDNumber.Location = new Point(319, 27);
            txtIDNumber.Margin = new Padding(0, 2, 0, 4);
            txtIDNumber.Name = "txtIDNumber";
            txtIDNumber.Size = new Size(320, 27);
            txtIDNumber.TabIndex = 3;
            txtIDNumber.Text = "G4829113";
            // 
            // lblArrivalTime
            // 
            lblArrivalTime.AutoSize = true;
            lblArrivalTime.Dock = DockStyle.Fill;
            lblArrivalTime.Font = new Font("Segoe UI", 8.5F);
            lblArrivalTime.ForeColor = Color.FromArgb(25, 45, 68);
            lblArrivalTime.Location = new Point(3, 70);
            lblArrivalTime.Name = "lblArrivalTime";
            lblArrivalTime.Size = new Size(313, 25);
            lblArrivalTime.TabIndex = 4;
            lblArrivalTime.Text = "Arrival time";
            // 
            // txtArrivalTime
            // 
            txtArrivalTime.Dock = DockStyle.Fill;
            txtArrivalTime.Location = new Point(0, 97);
            txtArrivalTime.Margin = new Padding(0, 2, 10, 4);
            txtArrivalTime.Name = "txtArrivalTime";
            txtArrivalTime.Size = new Size(309, 27);
            txtArrivalTime.TabIndex = 5;
            txtArrivalTime.Text = "11:30";
            // 
            // lblKeyCardsIssued
            // 
            lblKeyCardsIssued.AutoSize = true;
            lblKeyCardsIssued.Dock = DockStyle.Fill;
            lblKeyCardsIssued.Font = new Font("Segoe UI", 8.5F);
            lblKeyCardsIssued.ForeColor = Color.FromArgb(25, 45, 68);
            lblKeyCardsIssued.Location = new Point(322, 70);
            lblKeyCardsIssued.Name = "lblKeyCardsIssued";
            lblKeyCardsIssued.Size = new Size(314, 25);
            lblKeyCardsIssued.TabIndex = 6;
            lblKeyCardsIssued.Text = "Key cards issued";
            // 
            // cmbKeyCardsIssued
            // 
            cmbKeyCardsIssued.Dock = DockStyle.Fill;
            cmbKeyCardsIssued.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKeyCardsIssued.FormattingEnabled = true;
            cmbKeyCardsIssued.Items.AddRange(new object[] { "1", "2", "3", "4", "5" });
            cmbKeyCardsIssued.Location = new Point(319, 97);
            cmbKeyCardsIssued.Margin = new Padding(0, 2, 0, 4);
            cmbKeyCardsIssued.Name = "cmbKeyCardsIssued";
            cmbKeyCardsIssued.Size = new Size(320, 28);
            cmbKeyCardsIssued.TabIndex = 7;
            // 
            // tlpCheckInVerification
            // 
            tlpCheckInVerification.ColumnCount = 1;
            tlpCheckInVerification.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpCheckInVerification.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpCheckInVerification.Controls.Add(chkGuestIDVerified, 0, 0);
            tlpCheckInVerification.Controls.Add(chkRegistrationSigned, 0, 1);
            tlpCheckInVerification.Controls.Add(chkDepositCollected, 0, 2);
            tlpCheckInVerification.Dock = DockStyle.Fill;
            tlpCheckInVerification.Location = new Point(0, 295);
            tlpCheckInVerification.Margin = new Padding(0);
            tlpCheckInVerification.Name = "tlpCheckInVerification";
            tlpCheckInVerification.RowCount = 3;
            tlpCheckInVerification.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tlpCheckInVerification.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tlpCheckInVerification.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tlpCheckInVerification.Size = new Size(639, 90);
            tlpCheckInVerification.TabIndex = 3;
            // 
            // chkGuestIDVerified
            // 
            chkGuestIDVerified.AutoSize = true;
            chkGuestIDVerified.Checked = true;
            chkGuestIDVerified.CheckState = CheckState.Checked;
            chkGuestIDVerified.Dock = DockStyle.Fill;
            chkGuestIDVerified.ForeColor = Color.FromArgb(25, 45, 68);
            chkGuestIDVerified.Location = new Point(0, 0);
            chkGuestIDVerified.Margin = new Padding(0);
            chkGuestIDVerified.Name = "chkGuestIDVerified";
            chkGuestIDVerified.Size = new Size(639, 30);
            chkGuestIDVerified.TabIndex = 0;
            chkGuestIDVerified.Text = "Guest ID verified";
            chkGuestIDVerified.UseVisualStyleBackColor = true;
            // 
            // chkRegistrationSigned
            // 
            chkRegistrationSigned.AutoSize = true;
            chkRegistrationSigned.Checked = true;
            chkRegistrationSigned.CheckState = CheckState.Checked;
            chkRegistrationSigned.Dock = DockStyle.Fill;
            chkRegistrationSigned.ForeColor = Color.FromArgb(25, 45, 68);
            chkRegistrationSigned.Location = new Point(0, 30);
            chkRegistrationSigned.Margin = new Padding(0);
            chkRegistrationSigned.Name = "chkRegistrationSigned";
            chkRegistrationSigned.Size = new Size(639, 30);
            chkRegistrationSigned.TabIndex = 1;
            chkRegistrationSigned.Text = "Registration card signed";
            chkRegistrationSigned.UseVisualStyleBackColor = true;
            // 
            // chkDepositCollected
            // 
            chkDepositCollected.Dock = DockStyle.Fill;
            chkDepositCollected.ForeColor = Color.FromArgb(25, 45, 68);
            chkDepositCollected.Location = new Point(0, 60);
            chkDepositCollected.Margin = new Padding(0);
            chkDepositCollected.Name = "chkDepositCollected";
            chkDepositCollected.Size = new Size(639, 30);
            chkDepositCollected.TabIndex = 2;
            chkDepositCollected.Text = "Deposit collected";
            chkDepositCollected.UseVisualStyleBackColor = true;
            // 
            // tlpCheckInActions
            // 
            tlpCheckInActions.ColumnCount = 2;
            tlpCheckInActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpCheckInActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpCheckInActions.Controls.Add(btnCompleteCheckIn, 0, 0);
            tlpCheckInActions.Controls.Add(btnPrintRegistration, 1, 0);
            tlpCheckInActions.Dock = DockStyle.Fill;
            tlpCheckInActions.Location = new Point(0, 385);
            tlpCheckInActions.Margin = new Padding(0);
            tlpCheckInActions.Name = "tlpCheckInActions";
            tlpCheckInActions.RowCount = 1;
            tlpCheckInActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCheckInActions.Size = new Size(639, 138);
            tlpCheckInActions.TabIndex = 4;
            // 
            // btnCompleteCheckIn
            // 
            btnCompleteCheckIn.BackColor = Color.FromArgb(31, 105, 75);
            btnCompleteCheckIn.Dock = DockStyle.Fill;
            btnCompleteCheckIn.FlatAppearance.BorderSize = 0;
            btnCompleteCheckIn.FlatStyle = FlatStyle.Flat;
            btnCompleteCheckIn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCompleteCheckIn.ForeColor = Color.White;
            btnCompleteCheckIn.Location = new Point(3, 3);
            btnCompleteCheckIn.Name = "btnCompleteCheckIn";
            btnCompleteCheckIn.Size = new Size(409, 132);
            btnCompleteCheckIn.TabIndex = 0;
            btnCompleteCheckIn.Text = "Complete Check-in";
            btnCompleteCheckIn.UseVisualStyleBackColor = false;
            // 
            // btnPrintRegistration
            // 
            btnPrintRegistration.Dock = DockStyle.Fill;
            btnPrintRegistration.FlatAppearance.BorderColor = Color.FromArgb(210, 216, 224);
            btnPrintRegistration.FlatStyle = FlatStyle.Flat;
            btnPrintRegistration.Font = new Font("Segoe UI", 8.5F);
            btnPrintRegistration.ForeColor = Color.FromArgb(25, 45, 68);
            btnPrintRegistration.Location = new Point(415, 3);
            btnPrintRegistration.Margin = new Padding(0, 3, 0, 3);
            btnPrintRegistration.Name = "btnPrintRegistration";
            btnPrintRegistration.Size = new Size(224, 132);
            btnPrintRegistration.TabIndex = 1;
            btnPrintRegistration.Text = "Print Registration";
            btnPrintRegistration.UseVisualStyleBackColor = true;
            // 
            // ucCheckInOut
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(245, 242, 236);
            Controls.Add(tlpCheckInOutMain);
            Margin = new Padding(0);
            Name = "ucCheckInOut";
            Size = new Size(1290, 694);
            Load += ucCheckInOut_Load;
            tlpCheckInOutMain.ResumeLayout(false);
            pnlCheckInOutHeader.ResumeLayout(false);
            tlpCheckInOutHeader.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlCheckInOutMode.ResumeLayout(false);
            tlpCheckInOutMode.ResumeLayout(false);
            tlpCheckInOutContent.ResumeLayout(false);
            pnlExpectedArrivals.ResumeLayout(false);
            tlpExpectedArrivals.ResumeLayout(false);
            tlpExpectedArrivals.PerformLayout();
            pnlArrivalSearch.ResumeLayout(false);
            tlpArrivalSearch.ResumeLayout(false);
            tlpArrivalSearch.PerformLayout();
            flpArrivalGuests.ResumeLayout(false);
            pnlArrivalGuest1042.ResumeLayout(false);
            tlpArrivalGuest1042.ResumeLayout(false);
            tlpArrivalGuest1042.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            pnlCheckInDetails.ResumeLayout(false);
            tlpCheckInDetails.ResumeLayout(false);
            tlpCheckInGuestHeader.ResumeLayout(false);
            tlpCheckInGuestHeader.PerformLayout();
            tlpCheckInGuestIdentity.ResumeLayout(false);
            tlpCheckInGuestIdentity.PerformLayout();
            tlpStaySummary.ResumeLayout(false);
            pnlStayRoom.ResumeLayout(false);
            tlpStayRoomTitle.ResumeLayout(false);
            tlpStayRoomTitle.PerformLayout();
            pnlStayDates.ResumeLayout(false);
            tlpStayDatesTitle.ResumeLayout(false);
            tlpStayDatesTitle.PerformLayout();
            pnlStayBalance.ResumeLayout(false);
            tlpStayBalanceTitle.ResumeLayout(false);
            tlpStayBalanceTitle.PerformLayout();
            tlpCheckInFields.ResumeLayout(false);
            tlpCheckInFields.PerformLayout();
            tlpCheckInVerification.ResumeLayout(false);
            tlpCheckInVerification.PerformLayout();
            tlpCheckInActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpCheckInOutMain;
        private Panel pnlCheckInOutHeader;
        private TableLayoutPanel tlpCheckInOutHeader;
        private Panel pnlHeader;
        private Label lblCheckInOutSubtitle;
        private Label lblCheckInOutTitle;
        private Panel pnlCheckInOutMode;
        private TableLayoutPanel tlpCheckInOutMode;
        private Button btnCheckInMode;
        private Button btnCheckOutMode;
        private TableLayoutPanel tlpCheckInOutContent;
        private Panel pnlExpectedArrivals;
        private TableLayoutPanel tlpExpectedArrivals;
        private Label lblExpectedArrivals;
        private Panel pnlArrivalSearch;
        private TableLayoutPanel tlpArrivalSearch;
        private Label lblArrivalSearchIcon;
        private TextBox txtArrivalSearch;
        private FlowLayoutPanel flpArrivalGuests;
        private Panel pnlArrivalGuest1042;
        private TableLayoutPanel tlpArrivalGuest1042;
        private Label lblArrivalInitials1042;
        private TableLayoutPanel tableLayoutPanel1;
        private Label lblArrivalName1042;
        private TableLayoutPanel tableLayoutPanel2;
        private Label lblArrivalRoom1042;
        private Label lblArrivalTime1042;
        private Label lblArrivalBooking1042;
        private Panel pnlCheckInDetails;
        private TableLayoutPanel tlpCheckInDetails;
        private TableLayoutPanel tlpCheckInGuestHeader;
        private Label lblCheckInGuestInitials;
        private TableLayoutPanel tlpCheckInGuestIdentity;
        private Label lblCheckInGuestName;
        private Label lblCheckInBookingNumber;
        private Label lblCheckInReadiness;
        private TableLayoutPanel tlpStaySummary;
        private Panel pnlStayRoom;
        private Panel pnlStayDates;
        private Panel pnlStayBalance;
        private TableLayoutPanel tlpStayRoomTitle;
        private Label lblStayRoomTitle;
        private Label lblStayRoomValue;
        private TableLayoutPanel tlpStayDatesTitle;
        private Label lblStayDatesTitle;
        private Label lblStayDatesValue;
        private TableLayoutPanel tlpStayBalanceTitle;
        private Label lblStayBalanceTitle;
        private Label lblStayBalanceValue;
        private TableLayoutPanel tlpCheckInFields;
        private Label lblIDType;
        private ComboBox cmbIDType;
        private Label lblIDNumber;
        private TextBox txtIDNumber;
        private Label lblArrivalTime;
        private TextBox txtArrivalTime;
        private Label lblKeyCardsIssued;
        private ComboBox cmbKeyCardsIssued;
        private TableLayoutPanel tlpCheckInVerification;
        private CheckBox chkGuestIDVerified;
        private CheckBox chkRegistrationSigned;
        private CheckBox chkDepositCollected;
        private TableLayoutPanel tlpCheckInActions;
        private Button btnCompleteCheckIn;
        private Button btnPrintRegistration;
    }
}
