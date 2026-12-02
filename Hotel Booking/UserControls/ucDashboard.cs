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

namespace Hotel_Booking.UserControls;

public partial class ucDashboard : UserControl
{
    private readonly IRoomRepository _rooms = new RoomRepository();
    private readonly IBookingRepository _bookings = new BookingRepository();
    private readonly ToolTip _tip = new();
    public event Action? NewBookingRequested;
    public event Action? BookingsRequested;



    public ucDashboard()
    {
        InitializeComponent();
        CreateRoomButton();
        lblDashboardDate.Text =
            DateTime.Now.ToString("dddd, dd MMM yyyy");
    }

    //private void pnlOccupancy_Paint(object sender, PaintEventArgs e)
    //{

    //}

    //private void pnlAvailableRooms_Paint(object sender, PaintEventArgs e)
    //{

    //}

    private void label1_Click(object sender, EventArgs e)
    {

    }

    private void ucDashboard_Load(object sender, EventArgs e)
    {
        if (DesignMode) return;

        lblDashboardDate.Text = DateTime.Today.ToString("dddd, d MMMM yyyy");
        btnDashboardNewBooking.Click += (s, a) => NewBookingRequested?.Invoke();
        lblViewAllBookings.Click += (s, a) => BookingsRequested?.Invoke();
        try
        {
            var board = _rooms.GetTodayBoard();
            ShowRoomStats(board);
            BuildRoomMap(board);
            ShowArrivalsAndDepartures();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not load the dashboard:\n" + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }


    }
    // ---------- stat cards + legend ----------
    private void ShowRoomStats(List<Room> board)
    {
        int Count(RoomStatus s) => board.Count(r => r.Status == s);

        int total = board.Count;
        int available = Count(RoomStatus.Available);
        int occupied = Count(RoomStatus.Occupied);
        int reserved = Count(RoomStatus.Reserved);
        int cleaning = Count(RoomStatus.Cleaning);
        int usable = board.Count(r => r.Status != RoomStatus.OutOfService);
        int pct = usable == 0 ? 0 : (int)Math.Round(occupied * 100.0 / usable);

        lblAvailableValue.Text = available.ToString();
        lblAvailableDescription.Text = $"of {total} rooms";
        lblOccupancyValue.Text = pct + "%";
        lblOccupancyDescription.Text = $"{occupied} rooms occupied";

        lblAvailableCount.Text = available.ToString();
        lblOccupiedCount.Text = occupied.ToString();
        lblReservedCount.Text = reserved.ToString();
        lblCleaningCount.Text = cleaning.ToString();

        pnlAvailableIndicator.BackColor = StatusStyle.Room(RoomStatus.Available).Fore;
        pnlOccupiedIndicator.BackColor = StatusStyle.Room(RoomStatus.Occupied).Fore;
        pnlReservedIndicator.BackColor = StatusStyle.Room(RoomStatus.Reserved).Fore;
        pnlCleaningIndicator.BackColor = StatusStyle.Room(RoomStatus.Cleaning).Fore;

        prgOccupancy.Value = Math.Clamp(pct, 0, 100);
        lblOccupancyPercentage.Text = pct + "%";

        if (total > 0)
            lblRoomOverviewSubtitle.Text =
                $"{total} rooms across floors {board.Min(r => r.Floor)} to {board.Max(r => r.Floor)}";
    }


    private void CreateRoomButton()
    {
        tlpRoomButtons.Controls.Clear();

        for (int floor = 1; floor <= 4; floor++)
        {
            for (int room = 1; room <= 10; room++)
            {
                int roomNumber = (floor * 100) + room;

                Button btn = new Button();

                btn.Name = $"btnRoom{roomNumber}";
                btn.Text = roomNumber.ToString();
                btn.Dock = DockStyle.Fill;
                btn.Margin = new Padding(2);

                btn.FlatStyle = FlatStyle.Flat;

                btn.FlatAppearance.BorderSize = 1;
                btn.Font = new Font("Segoe UI", 8F);
                btn.Cursor = Cursors.Hand;

                //temporary sample room statuses

                int status = roomNumber % 4;

                switch (status)
                {
                    case 0:
                        btn.BackColor = Color.FromArgb(220, 239, 229);
                        btn.ForeColor = Color.FromArgb(36, 107, 72);
                        break;

                    case 1:
                        btn.BackColor = Color.FromArgb(249, 225, 222);
                        btn.ForeColor = Color.FromArgb(168, 61, 53);
                        break;

                    case 2:
                        btn.BackColor = Color.FromArgb(251, 236, 207);
                        btn.ForeColor = Color.FromArgb(147, 101, 27);
                        break;

                    default:
                        btn.BackColor = Color.FromArgb(223, 235, 248);
                        btn.ForeColor = Color.FromArgb(49, 95, 145);
                        break;
                }

                btn.Click += (sender, e) =>
                {
                    MessageBox.Show(
                        $"You selected room{roomNumber}",
                        "Room Overview",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                        );
                };

                tlpRoomButtons.Controls.Add(btn);

            }


        }
    }
    // ---------- room map ----------
    private void BuildRoomMap(List<Room> board)
    {
        tlpRoomButtons.SuspendLayout();

        foreach (Control c in tlpRoomButtons.Controls.OfType<Control>().ToList())
        {
            tlpRoomButtons.Controls.Remove(c);
            c.Dispose();            // removes the designer's btnRoom101
        }

        int rows = Math.Max(4, (int)Math.Ceiling(board.Count / 10.0));
        tlpRoomButtons.RowStyles.Clear();
        tlpRoomButtons.RowCount = rows;
        for (int r = 0; r < rows; r++)
            tlpRoomButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rows));

        for (int i = 0; i < board.Count; i++)
        {
            var room = board[i];
            var (back, fore) = StatusStyle.Room(room.Status);
            var btn = new Button
            {
                Text = room.RoomNumber,
                Dock = DockStyle.Fill,
                Margin = new Padding(2),
                FlatStyle = FlatStyle.Flat,
                BackColor = back,
                ForeColor = fore,
                Font = new Font("Segoe UI", 8F),
                Cursor = Cursors.Hand,
                Tag = room
            };
            btn.FlatAppearance.BorderSize = 0;
            _tip.SetToolTip(btn, $"Room {room.RoomNumber} · {room.RoomTypeName} · {room.Status}");
            tlpRoomButtons.Controls.Add(btn, i % 10, i / 10);
        }
        tlpRoomButtons.ResumeLayout();
    }
    // ---------- arrivals table + check-in/out cards ----------
    private void ShowArrivalsAndDepartures()
    {
        var today = DateTime.Today;
        var arrivals = _bookings.GetArrivals(today);
        var departures = _bookings.GetDepartures(today);

        dgvTodayArrivals.Rows.Clear();
        foreach (var b in arrivals)
        {
            dgvTodayArrivals.Rows.Add(
                b.GuestName,
                b.RoomNumber,
                b.ActualCheckIn?.ToString("HH:mm") ?? "-",
                StatusStyle.Pretty(b.Status));
        }
        dgvTodayArrivals.ClearSelection();
        lblArrivalsFooter.Text = arrivals.Count == 1 ? "1 arrival today" : $"{arrivals.Count} arrivals today";

        int inDone = arrivals.Count(b => b.Status is BookingStatus.CheckedIn or BookingStatus.CheckedOut);
        lblCheckInsValue.Text = arrivals.Count.ToString();
        lblCheckInsDescription.Text = $"{inDone} completed, {arrivals.Count - inDone} expected";

        int outDone = departures.Count(b => b.Status == BookingStatus.CheckedOut);
        lblCheckOutsValue.Text = departures.Count.ToString();
        lblCheckOutsDescription.Text = $"{outDone} completed, {departures.Count - outDone} expected";
    }

    //private void dgvTodayArrivals_CellContentClick(object sender, DataGridViewCellEventArgs e)
    //{

    //}

    //private void lblAvailableStatus_Click(object sender, EventArgs e)
    //{

    //}

    //private void lblOccupancyPercentage_Click(object sender, EventArgs e)
    //{

    //}
    // leave these empty: the designer file still refers to them
    private void pnlAvailableRooms_Paint(object sender, PaintEventArgs e) { }
    private void pnlOccupancy_Paint(object sender, PaintEventArgs e) { }
    private void dgvTodayArrivals_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    private void lblAvailableStatus_Click(object sender, EventArgs e) { }
    private void lblOccupancyPercentage_Click(object sender, EventArgs e) { }

}

