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

public partial class ucNewBooking : UserControl
{
    private readonly IBookingRepository _bookings = new BookingRepository();
    private readonly IRoomRepository _rooms = new RoomRepository();
    private readonly IGuestRepository _guests = new GuestRepository();

    private Room? _selectedRoom;
    private const decimal TaxRate = 15m; // 12% tax rate
    public event Action? BookingSaved;
    public ucNewBooking()
    {
        InitializeComponent();
        StyleAvailableRooms();
        //LoadSampleAvailableRooms();

        this.Dock = DockStyle.Fill;

    }

    private void ucNewBooking_Load(object sender, EventArgs e)
    {
        if (DesignMode) return;

        dtpCheckIn.MinDate = DateTime.Today;
        dtpCheckIn.Value = DateTime.Today;

        dtpCheckOut.MinDate = DateTime.Today.AddDays(1);
        dtpCheckOut.Value = DateTime.Today.AddDays(3);


        cmbAdults.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbBookingGuest.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbAdults.SelectedIndex = 1;
        cmbRoomType.SelectedIndex = 0;


        dtpCheckIn.ValueChanged += dtpCheckIn_ValueChanged;

        LoadGuests();
        UpdateNights();
        ClearSelection();
        SearchRooms();





    }

    private void label1_Click(object sender, EventArgs e)
    {

    }

    private void lblAdults_Click(object sender, EventArgs e)
    {

    }

    private void dgvAvailableRooms_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != colSelectRoom.Index) return;
        _selectedRoom = dgvAvailableRooms.Rows[e.RowIndex].Tag as Room;
        UpdateSummary();

    }


    private void dtpCheckIn_ValueChanged(object sender, EventArgs e)
    {
        DateTime minOut = dtpCheckIn.Value.Date.AddDays(1);
        if (dtpCheckOut.Value.Date < minOut) dtpCheckOut.Value = minOut;
        dtpCheckOut.MinDate = minOut;
        UpdateNights();
        ClearSelection();
        LoadGuests();

    }


    private void StyleAvailableRooms()
    {
        dgvAvailableRooms.EnableHeadersVisualStyles = false;

        dgvAvailableRooms.ColumnHeadersDefaultCellStyle.BackColor =
            Color.FromArgb(245, 242, 236);

        dgvAvailableRooms.ColumnHeadersDefaultCellStyle.ForeColor =
            Color.FromArgb(85, 100, 120);

        dgvAvailableRooms.ColumnHeadersDefaultCellStyle.Font =
            new Font("Segoe UI", 9, FontStyle.Bold);

        dgvAvailableRooms.DefaultCellStyle.Font =
            new Font("Segoe UI", 9);

        dgvAvailableRooms.DefaultCellStyle.ForeColor =
            Color.FromArgb(25, 45, 68);

        dgvAvailableRooms.DefaultCellStyle.BackColor = Color.White;

        dgvAvailableRooms.DefaultCellStyle.SelectionBackColor =
            Color.FromArgb(250, 242, 222);

        dgvAvailableRooms.DefaultCellStyle.SelectionForeColor =
            Color.FromArgb(25, 45, 68);

        dgvAvailableRooms.RowTemplate.Height = 48;

        dgvAvailableRooms.ColumnHeadersHeight = 38;
    }

    private void dtpCheckOut_ValueChanged(object sender, EventArgs e)
    {
        UpdateNights();
        ClearSelection();
    }

    private void btnSearchRooms_Click(object sender, EventArgs e) => SearchRooms();

    private void SearchRooms()
    {
        try
        {
            int adults = int.Parse(cmbAdults.Text);
            string? type = cmbRoomType.SelectedIndex <= 0 ? null : cmbRoomType.Text;

            var rooms = _rooms.GetAvailableRooms(dtpCheckIn.Value, dtpCheckOut.Value, adults, type);

            dgvAvailableRooms.Rows.Clear();
            foreach (var r in rooms)
            {
                int i = dgvAvailableRooms.Rows.Add(
                    r.RoomNumber, r.RoomTypeName, r.RoomTypeDescription, Money.Format(r.PricePerNight));
                dgvAvailableRooms.Rows[i].Tag = r;
            }
            lblAvailableRoomsCount.Text = $"{rooms.Count} available";
            ClearSelection();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not search rooms:\n" + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void tlpBookingMain_Paint(object sender, PaintEventArgs e)
    {

    }

    private void UpdateSummary()
    {
        if (_selectedRoom == null) { ClearSummary(); return; }

        decimal subtotal = Nights * _selectedRoom.PricePerNight;
        decimal tax = Math.Round(subtotal * TaxRate / 100m, 2);

        lblSummaryRoomValue.Text = $"{_selectedRoom.RoomNumber} · {_selectedRoom.RoomTypeName}";
        lblSummaryStayValue.Text =
            $"{dtpCheckIn.Value:d MMM} to {dtpCheckOut.Value:d MMM} ({Nights} night{(Nights == 1 ? "" : "s")})";
        lblSummaryRateValue.Text = $"{Money.Format(_selectedRoom.PricePerNight)} × {Nights}";
        lblSummarySubtotalValue.Text = Money.Format(subtotal);
        lblSummaryTaxValue.Text = Money.Format(tax);
        lblSummaryTotalValue.Text = Money.Format(subtotal + tax);
    }





    private void LoadGuests()
    {
        if (Nights < 1) return;

        int? keep = (cmbBookingGuest.SelectedItem as Guest)?.GuestID;
        var available = _guests.GetAvailableForStay(dtpCheckIn.Value, dtpCheckOut.Value);

        cmbBookingGuest.DataSource = available;
        cmbBookingGuest.SelectedIndex = keep == null ? -1 : available.FindIndex(g => g.GuestID == keep);
    }

    private void ClearSummary()
    {
        lblSummaryRoomValue.Text = "No room selected";
        lblSummaryStayValue.Text = "-";
        lblSummaryRateValue.Text = "-";
        lblSummarySubtotalValue.Text = Money.Format(0);
        lblSummaryTaxValue.Text = Money.Format(0);
        lblSummaryTotalValue.Text = Money.Format(0);
    }

    private void ClearSelection()
    {
        _selectedRoom = null;
        ClearSummary();
    }
    private void UpdateNights()
    {
        lblNightsCount.Text = Nights == 1 ? "1 night" : $"{Nights} nights";
    }
    private int Nights => (dtpCheckOut.Value.Date - dtpCheckIn.Value.Date).Days;


    private void ResetForm()
    {
        LoadGuests();
        cmbBookingGuest.SelectedIndex = -1;
        txtSpecialRequests.Clear();
        SearchRooms();
    }

    private void btnConfirmBooking_Click_1(object sender, EventArgs e)
    {
        if (_selectedRoom == null)
        {
            MessageBox.Show("Choose a room first (click Select in the list).");
            return;
        }
        if (cmbBookingGuest.SelectedItem is not Guest guest)
        {
            MessageBox.Show("Choose a guest first.");
            return;
        }
        if (Nights < 1)
        {
            MessageBox.Show("Check-out must be after check-in.");
            return;
        }

        var booking = new Booking
        {
            GuestID = guest.GuestID,
            RoomID = _selectedRoom.RoomID,
            CheckInDate = dtpCheckIn.Value.Date,
            CheckOutDate = dtpCheckOut.Value.Date,
            Adults = int.Parse(cmbAdults.Text),
            NightlyRate = _selectedRoom.PricePerNight,   // frozen on the booking
            TaxRate = TaxRate,
            Status = BookingStatus.Confirmed,
            SpecialRequests = string.IsNullOrWhiteSpace(txtSpecialRequests.Text) ? null : txtSpecialRequests.Text.Trim(),
            CreatedBy = Session.UserId
        };

        try
        {
            _bookings.Create(booking);
            MessageBox.Show($"Booking confirmed for {guest.FullName}, room {_selectedRoom.RoomNumber}.",
                "Booking saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ResetForm();
            BookingSaved?.Invoke();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Room not available");
            LoadGuests();
            SearchRooms();

        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not save the booking:\n" + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnCancelBooking_Click(object sender, EventArgs e) => ResetForm();

    //////private void btnConfirmBooking_Click_1(object sender, EventArgs e)
    //////{

    //////}
}


