using Hotel_Booking.Services;
using Hotel_Booking.UserControls;

namespace Hotel_Booking
{
    public partial class frmMain : Form
    {
        // frmLogin checks this after the window closes
        public bool LoggedOut { get; private set; }

        public frmMain()
        {
            InitializeComponent();

            sidebar.NavigationRequested += Sidebar_NavigationRequested;

            if (Session.CurrentUser != null)
                sidebar.SetUser(Session.CurrentUser.FullName, Session.CurrentUser.Role.ToString());

            NavigateTo("Dashboard");
        }

        private void Sidebar_NavigationRequested(string page) => NavigateTo(page);

        // one place that switches pages
        private void NavigateTo(string page, int? bookingId = null)
        {
            UserControl? view = page switch
            {
                "Dashboard" => new ucDashboard(),
                "Bookings" => new ucBookings(),
                "NewBooking" => new ucNewBooking(),
                "CheckInOut" => new ucCheckInOut(),
                "Guests" => new ucGuests(),
                "Rooms" => new ucRooms(),
                "Payments" => new ucPayments { PreselectBookingId = bookingId },
                "Reports" => new ucReports(),
                _ => null
            };
            if (view == null) return;

            sidebar.SetActivePage(page);
            Wire(view);
            LoadPage(view);
        }

        private void LoadPage(UserControl page)
        {
            // Controls.Clear() alone leaves the old page in memory, so dispose each one
            foreach (Control old in pnlContent.Controls.OfType<UserControl>().ToList())
            {
                pnlContent.Controls.Remove(old);
                old.Dispose();
            }

            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
            page.BringToFront();
        }

        // pages raise events; BeginInvoke stops a page disposing itself in the middle of its own button click
        private void Wire(UserControl view)
        {
            switch (view)
            {
                case ucDashboard d:
                    d.NewBookingRequested += () => BeginInvoke(() => NavigateTo("NewBooking"));
                    d.BookingsRequested += () => BeginInvoke(() => NavigateTo("Bookings"));
                    break;
                case ucBookings b:
                    b.NewBookingRequested += () => BeginInvoke(() => NavigateTo("NewBooking"));
                    b.RecordPaymentRequested += id => BeginInvoke(() => NavigateTo("Payments"));
                    break;
                case ucNewBooking n:
                    n.BookingSaved += () => BeginInvoke(() => NavigateTo("Bookings"));
                    break;
            }
        }

        // call this from a logout button when we add one
        public void SignOut()
        {
            var answer = MessageBox.Show("Sign out of Grand Palm?", "Sign out",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;
            LoggedOut = true;
            Close();
        }

        // leave these: the designer file may still point at them
        private void tlpMain_Paint(object sender, PaintEventArgs e) { }
        private void pnlContent_Paint(object sender, PaintEventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
    }
}