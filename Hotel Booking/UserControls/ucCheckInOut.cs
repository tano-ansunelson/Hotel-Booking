using Hotel_Booking.Models;
using Hotel_Booking.Repository;
using Hotel_Booking.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Hotel_Booking.UserControls
{
    public partial class ucCheckInOut : UserControl
    {
        private readonly IBookingRepository _bookings = new BookingRepository();
        private readonly IGuestRepository _guests = new GuestRepository();


        private bool _checkInMode = true;
        private List<Booking> _list = new();

        private Booking? _selected;
        private readonly List<Panel> _cards = new();
        private static readonly Color Navy = Color.FromArgb(20, 43, 70);
        private static readonly Color Cream = Color.FromArgb(250, 242, 222);

        public ucCheckInOut()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
        }

        private void ucCheckInOut_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            foreach (Control c in flpArrivalGuests.Controls.OfType<Control>().ToList())
            {
                flpArrivalGuests.Controls.Remove(c);
                c.Dispose();
            }

            cmbIDType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKeyCardsIssued.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKeyCardsIssued.SelectedIndex = 0;

            btnCheckInMode.Click += (s, a) => SetMode(true);
            btnCheckOutMode.Click += (s, a) => SetMode(false);
            txtArrivalSearch.TextChanged += (s, a) => ShowList();


            chkGuestIDVerified.CheckedChanged += (s, a) => UpdateReadiness();
            chkRegistrationSigned.CheckedChanged += (s, a) => UpdateReadiness();

            btnCompleteCheckIn.Click += btnComplete_Click;

            btnPrintRegistration.Click += (s, a) =>
             MessageBox.Show("Printing the registration card comes in a later step.", "Coming soon");
            SetMode(true);
        }

        // ---------- mode ----------
        private void SetMode(bool checkIn)
        {
            _checkInMode = checkIn;
            _selected = null;
            txtArrivalSearch.Clear();

            btnCheckInMode.BackColor = checkIn ? Navy : Color.White;
            btnCheckInMode.ForeColor = checkIn ? Color.White : Navy;
            btnCheckOutMode.BackColor = checkIn ? Color.White : Navy;
            btnCheckOutMode.ForeColor = checkIn ? Navy : Color.White;

            lblExpectedArrivals.Text = checkIn ? "Expected Arrivals Today" : "In-House Guests";
            btnCompleteCheckIn.Text = checkIn ? "Complete Check-in" : "Complete Check-out";

            chkGuestIDVerified.Text = checkIn ? "Guest ID verified" : "Room inspected";
            chkRegistrationSigned.Text = checkIn ? "Registration card signed" : "Keys returned";
            chkDepositCollected.Text = checkIn ? "Deposit collected" : "Balance settled";

            // ID / arrival fields only matter when checking in
            cmbIDType.Enabled = txtIDNumber.Enabled = txtArrivalTime.Enabled = cmbKeyCardsIssued.Enabled = checkIn;
            btnPrintRegistration.Enabled = checkIn;

            try
            {
                _list = checkIn
                    ? _bookings.GetArrivals(DateTime.Today)
                        .Where(b => b.Status is BookingStatus.Pending or BookingStatus.Confirmed).ToList()
                    : _bookings.GetInHouse();
            }
            catch (Exception ex)
            {
                _list = new List<Booking>();
                MessageBox.Show("Could not load the list:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ShowList();
        }


        // ---------- left list ----------
        private void ShowList()
        {
            string t = txtArrivalSearch.Text.Trim();
            var shown = _list.Where(b =>
                t.Length == 0
                || b.GuestName.Contains(t, StringComparison.OrdinalIgnoreCase)
                || b.BookingNo.Contains(t, StringComparison.OrdinalIgnoreCase)
                || b.RoomNumber.Contains(t, StringComparison.OrdinalIgnoreCase)).ToList();

            int? keep = _selected?.BookingID;

            flpArrivalGuests.SuspendLayout();
            foreach (var old in _cards) { flpArrivalGuests.Controls.Remove(old); old.Dispose(); }
            _cards.Clear();

            foreach (var b in shown)
            {
                var card = BuildCard(b);
                _cards.Add(card);
                flpArrivalGuests.Controls.Add(card);
            }
            flpArrivalGuests.ResumeLayout();

            var pick = _cards.FirstOrDefault(c => ((Booking)c.Tag!).BookingID == keep) ?? _cards.FirstOrDefault();
            if (pick != null) SelectCard(pick);
            else ShowDetail(null);
        }

        private Panel BuildCard(Booking b)
        {
            int width = flpArrivalGuests.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 6;
            var card = new Panel
            {
                Width = Math.Max(width, 260),
                Height = 56,
                Margin = new Padding(0, 0, 0, 7),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                Tag = b
            };

            var initials = new Label
            {
                Text = StatusStyle.Initials(b.GuestName),
                BackColor = Navy,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(8, 8),
                Size = new Size(38, 38)
            };
            var name = new Label
            {
                Text = b.GuestName,
                AutoSize = true,
                ForeColor = Navy,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(54, 8)
            };
            var info = new Label
            {
                Text = $"{b.BookingNo} · {b.RoomTypeName}",
                AutoSize = true,
                ForeColor = Color.FromArgb(105, 119, 139),
                Font = new Font("Segoe UI", 8F),
                Location = new Point(54, 30)
            };
            var room = new Label
            {
                Text = "Room " + b.RoomNumber,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Navy,
                Size = new Size(90, 20),
                Location = new Point(card.Width - 100, 8),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            var sub = new Label
            {
                Text = _checkInMode ? "Arriving today" : $"Out {b.CheckOutDate:d MMM}",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(105, 119, 139),
                Size = new Size(90, 18),
                Location = new Point(card.Width - 100, 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            card.Controls.AddRange(new Control[] { initials, name, info, room, sub });

            card.Click += (s, a) => SelectCard(card);
            foreach (Control c in card.Controls) { c.Cursor = Cursors.Hand; c.Click += (s, a) => SelectCard(card); }
            return card;
        }
        private void SelectCard(Panel selected)
        {
            foreach (var c in _cards) c.BackColor = c == selected ? Cream : Color.White;
            ShowDetail((Booking)selected.Tag!);
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        // ---------- right panel ----------
        private void ShowDetail(Booking? b)
        {
            _selected = b;
            chkGuestIDVerified.Checked = chkRegistrationSigned.Checked = chkDepositCollected.Checked = false;

            if (b == null)
            {
                lblCheckInGuestInitials.Text = "";
                lblCheckInGuestName.Text = _checkInMode ? "No arrivals waiting" : "No guests in the house";
                lblCheckInBookingNumber.Text = "";
                lblStayRoomValue.Text = lblStayDatesValue.Text = lblStayBalanceValue.Text = "-";
                cmbIDType.SelectedIndex = -1;
                txtIDNumber.Clear();
                txtArrivalTime.Clear();
                lblCheckInReadiness.Text = "";
                lblCheckInReadiness.BackColor = Color.Transparent;
                btnCompleteCheckIn.Enabled = false;
                return;
            }

            btnCompleteCheckIn.Enabled = true;
            lblCheckInGuestInitials.Text = StatusStyle.Initials(b.GuestName);
            lblCheckInGuestName.Text = b.GuestName;
            lblCheckInBookingNumber.Text = $"{b.BookingNo} · {b.GuestPhone}";

            lblStayRoomValue.Text = $"{b.RoomNumber} · {b.RoomTypeName}";
            lblStayDatesValue.Text = $"{b.CheckInDate:d MMM} to {b.CheckOutDate:d MMM} · {b.Nights} night{(b.Nights == 1 ? "" : "s")}";
            lblStayBalanceValue.Text = Money.Format(b.Balance);
            lblStayBalanceValue.ForeColor = b.Balance > 0 ? Color.FromArgb(184, 58, 50) : Color.FromArgb(31, 112, 83);

            var guest = _guests.GetById(b.GuestID);
            cmbIDType.SelectedIndex = cmbIDType.FindStringExact(guest?.IdType ?? "");
            txtIDNumber.Text = guest?.IdNumber ?? "";
            txtArrivalTime.Text = _checkInMode ? DateTime.Now.ToString("HH:mm") : (b.ActualCheckIn?.ToString("HH:mm") ?? "");
            cmbKeyCardsIssued.SelectedIndex = 0;

            UpdateReadiness();
        }


        private void UpdateReadiness()
        {
            if (_selected == null) return;
            bool ready = chkGuestIDVerified.Checked && chkRegistrationSigned.Checked;
            lblCheckInReadiness.Text = ready
                ? (_checkInMode ? "Ready to check in" : "Ready to check out")
                : "Checks pending";
            lblCheckInReadiness.BackColor = ready ? Color.FromArgb(225, 241, 232) : Color.FromArgb(252, 240, 214);
            lblCheckInReadiness.ForeColor = ready ? Color.FromArgb(31, 112, 83) : Color.FromArgb(150, 100, 20);
        }
        private void tlpCheckInOutMain_Paint(object sender, PaintEventArgs e)
        {

        }



        // ---------- complete ----------
        private void btnComplete_Click(object? sender, EventArgs e)
        {
            if (_selected == null) return;

            if (!chkGuestIDVerified.Checked || !chkRegistrationSigned.Checked)
            {
                MessageBox.Show(_checkInMode
                    ? "Tick 'Guest ID verified' and 'Registration card signed' first."
                    : "Tick 'Room inspected' and 'Keys returned' first.", "Checks pending");
                return;
            }

            try
            {
                if (_checkInMode) DoCheckIn(_selected);
                else DoCheckOut(_selected);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Cannot continue");
                SetMode(_checkInMode);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void DoCheckIn(Booking b)
        {
            if (cmbIDType.SelectedIndex < 0 || txtIDNumber.Text.Trim().Length == 0)
            {
                MessageBox.Show("Choose the ID type and enter the ID number.");
                return;
            }
            if (!TimeSpan.TryParse(txtArrivalTime.Text.Trim(), out var time) || time < TimeSpan.Zero || time >= TimeSpan.FromDays(1))
            {
                MessageBox.Show("Enter the arrival time like 14:30.");
                return;
            }

            // save the ID on the guest record so it is there next visit
            var guest = _guests.GetById(b.GuestID);
            if (guest != null)
            {
                guest.IdType = cmbIDType.Text;
                guest.IdNumber = txtIDNumber.Text.Trim();
                _guests.Update(guest);
            }

            _bookings.CheckIn(b.BookingID, DateTime.Today + time);
            MessageBox.Show($"{b.GuestName} is checked in to room {b.RoomNumber}.", "Checked in",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            SetMode(true);
        }

        private void DoCheckOut(Booking b)
        {
            if (b.Balance > 0)
            {
                var answer = MessageBox.Show(
                    $"{b.GuestName} still owes {Money.Format(b.Balance)}.\nCheck out anyway?",
                    "Outstanding balance", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (answer != DialogResult.Yes) return;
            }

            _bookings.CheckOut(b.BookingID, DateTime.Now);
            MessageBox.Show($"{b.GuestName} is checked out. Room {b.RoomNumber} is now marked Cleaning.", "Checked out",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            SetMode(false);
        }

    }
}
