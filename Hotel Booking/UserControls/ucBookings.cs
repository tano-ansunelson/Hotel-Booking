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

public partial class ucBookings : UserControl
{
    private readonly IBookingRepository _repo = new BookingRepository();
    private List<Booking> _all = new();
    private Booking? _selected;
    private bool _loading;
    public event Action? NewBookingRequested;
    public event Action<int>? RecordPaymentRequested;
    public ucBookings()
    {
        InitializeComponent();
        this.Dock = DockStyle.Fill;
    }

    private void ucBookings_Load(object sender, EventArgs e)
    {
        if (DesignMode) return;

        cmbBookingStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbBookingStatus.SelectedIndex = 0;
        dtpBookingFrom.Checked = false;
        dtpBookingTo.Checked = false;

        txtSearchBooking.TextChanged += (s, a) => ApplyFilter();
        cmbBookingStatus.SelectedIndexChanged += (s, a) => ApplyFilter();
        dtpBookingFrom.ValueChanged += (s, a) => ApplyFilter();
        dtpBookingTo.ValueChanged += (s, a) => ApplyFilter();
        dgvBookings.SelectionChanged += dgvBookings_SelectionChanged;

        btnNewBooking.Click += (s, a) => NewBookingRequested?.Invoke();
        btnRecordPayment.Click += (s, a) => { if (_selected != null) RecordPaymentRequested?.Invoke(_selected.BookingID); };
        btnCancelBooking.Click += btnCancelBooking_Click;
        btnEditBooking.Click += (s, a) =>
            MessageBox.Show("Editing a booking comes in a later step.", "Coming soon");

        LoadBookings();
    }
    // ---------- list ----------
    private void LoadBookings()
    {
        try
        {
            _all = _repo.Search("", null, null, null);
            ApplyFilter();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not load bookings:\n" + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }


    private void ApplyFilter()
    {
        if (_loading) return;
        _loading = true;

        int? keepId = _selected?.BookingID;
        string t = txtSearchBooking.Text.Trim();
        string? status = cmbBookingStatus.SelectedIndex <= 0 ? null : cmbBookingStatus.Text.Replace("-", "");
        DateTime? from = dtpBookingFrom.Checked ? dtpBookingFrom.Value.Date : null;
        DateTime? to = dtpBookingTo.Checked ? dtpBookingTo.Value.Date : null;

        var shown = _all.Where(b =>
            (t.Length == 0
                || b.GuestName.Contains(t, StringComparison.OrdinalIgnoreCase)
                || b.BookingNo.Contains(t, StringComparison.OrdinalIgnoreCase)
                || b.RoomNumber.Contains(t, StringComparison.OrdinalIgnoreCase))
            && (status == null || b.Status.ToString() == status)
            && (from == null || b.CheckInDate.Date >= from)
            && (to == null || b.CheckInDate.Date <= to)).ToList();

        dgvBookings.Rows.Clear();
        foreach (var b in shown)
        {
            int i = dgvBookings.Rows.Add(
                b.BookingNo, b.GuestName, b.RoomNumber,
                b.CheckInDate.ToString("dd MMM yyyy"), b.CheckOutDate.ToString("dd MMM yyyy"),
                b.Total.ToString("N2"), StatusStyle.Pretty(b.Status));
            dgvBookings.Rows[i].Tag = b;
            dgvBookings.Rows[i].Cells[6].Style.ForeColor = StatusStyle.Booking(b.Status).Fore;
        }
        lblBookingsCount.Text = $"Showing {shown.Count} of {_all.Count} bookings";

        _loading = false;

        // keep the same booking selected if it is still in the list
        dgvBookings.ClearSelection();
        var row = dgvBookings.Rows.Cast<DataGridViewRow>()
            .FirstOrDefault(r => (r.Tag as Booking)?.BookingID == keepId)
            ?? dgvBookings.Rows.Cast<DataGridViewRow>().FirstOrDefault();
        if (row != null) row.Selected = true;
        ShowDetails(row?.Tag as Booking);
    }


    private void dgvBookings_SelectionChanged(object? sender, EventArgs e)
    {
        if (_loading) return;
        ShowDetails(dgvBookings.CurrentRow?.Tag as Booking);
    }
    // ---------- details panel ----------
    private void ShowDetails(Booking? b)
    {
        _selected = b;
        if (b == null)
        {
            lblSelectedBookingNumber.Text = "No booking";
            lblSelectedBookingStatus.Text = "";
            lblSelectedBookingStatus.BackColor = Color.Transparent;
            lblGuestInitials.Text = "";
            lblSelectedGuestName.Text = "Select a booking";
            lblSelectedGuestPhone.Text = "";
            lblDetailRoomValue.Text = lblDetailCheckInValue.Text = lblDetailCheckOutValue.Text = "-";
            lblDetailGuestsValue.Text = lblDetailTotalValue.Text = lblDetailPaidValue.Text = "-";
            lblBookingNote.Text = "";
            btnCancelBooking.Enabled = btnRecordPayment.Enabled = btnEditBooking.Enabled = false;
            return;
        }

        var (back, fore) = StatusStyle.Booking(b.Status);
        lblSelectedBookingNumber.Text = b.BookingNo;
        lblSelectedBookingStatus.Text = StatusStyle.Pretty(b.Status);
        lblSelectedBookingStatus.BackColor = back;
        lblSelectedBookingStatus.ForeColor = fore;

        lblGuestInitials.Text = StatusStyle.Initials(b.GuestName);
        lblSelectedGuestName.Text = b.GuestName;
        lblSelectedGuestPhone.Text = b.GuestPhone;

        lblDetailRoomValue.Text = $"{b.RoomNumber} · {b.RoomTypeName}";
        lblDetailCheckInValue.Text = b.CheckInDate.ToString("dd MMM yyyy");
        lblDetailCheckOutValue.Text = b.CheckOutDate.ToString("dd MMM yyyy");
        lblDetailGuestsValue.Text = b.Adults == 1 ? "1 adult" : $"{b.Adults} adults";
        lblDetailTotalValue.Text = Money.Format(b.Total);
        lblDetailPaidValue.Text = Money.Format(b.PaidAmount);
        lblBookingNote.Text = string.IsNullOrWhiteSpace(b.SpecialRequests) ? "None." : b.SpecialRequests;

        bool open = b.Status is BookingStatus.Pending or BookingStatus.Confirmed;
        btnCancelBooking.Enabled = open;
        btnEditBooking.Enabled = open;
        btnRecordPayment.Enabled = b.Status != BookingStatus.Cancelled && b.Balance > 0;
    }

    // ---------- cancel ----------
    private void btnCancelBooking_Click(object? sender, EventArgs e)
    {
        if (_selected == null) return;

        var answer = MessageBox.Show($"Cancel booking {_selected.BookingNo} for {_selected.GuestName}?",
            "Cancel booking", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        try
        {
            _repo.UpdateStatus(_selected.BookingID, BookingStatus.Cancelled);
            LoadBookings();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not cancel the booking:\n" + ex.Message);
        }
    }
    private void label1_Click(object sender, EventArgs e)
    {

    }

    private void tlpBookingsMain_Paint(object sender, PaintEventArgs e)
    {

    }
}

