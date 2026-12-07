using Hotel_Booking.Models;
using Hotel_Booking.Repository;
using Hotel_Booking.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Hotel_Booking.UserControls
{
    public partial class ucPayments : UserControl
    {
        private readonly IPaymentRepository _payment = new PaymentRepository();
        private readonly IBookingRepository _booking = new BookingRepository();

        // your amount box and "paid so far" value still have their default names
        private TextBox AmountBox => textBox1;
        private Label PaidValue => label1;

        private List<Booking> _open = new();       // bookings that still owe money
        private List<Payment> _history = new();
        private PaymentMethod _method = PaymentMethod.Cash;
        private bool _loading;

        private static readonly Color Navy = Color.FromArgb(20, 43, 70);

        /// <summary>Set by frmMain (before the page is shown) to jump straight to one booking.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? PreselectBookingId { get; set; }

        // lets the ComboBox show readable text for each booking
        private sealed record BookingItem(Booking Booking)
        {
            public string Text => $"{Booking.BookingNo} · {Booking.GuestName} · Room {Booking.RoomNumber}";
        }

        public ucPayments()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
        }

        private void ucPayments_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            cmbPaymentBooking.DropDownStyle = ComboBoxStyle.DropDownList;

            btnMethodCash.Click += (s, a) => SetMethod(PaymentMethod.Cash);
            btnMethodCard.Click += (s, a) => SetMethod(PaymentMethod.Card);
            btnMethodMobileMoney.Click += (s, a) => SetMethod(PaymentMethod.MobileMoney);
            btnMethodBankTransfer.Click += (s, a) => SetMethod(PaymentMethod.BankTransfer);

            cmbPaymentBooking.SelectedIndexChanged += (s, a) => ShowBill();
            txtPaymentSearch.TextChanged += (s, a) => ShowHistory();
            btnSavePayment.Click += btnSavePayment_Click;
            btnPrintReceipt.Click += (s, a) =>
                MessageBox.Show("Printing the receipt comes in the next step.", "Coming soon");

            SetMethod(PaymentMethod.Cash);
            LoadAll(PreselectBookingId);

            if (PreselectBookingId != null && !_open.Any(b => b.BookingID == PreselectBookingId))
                MessageBox.Show("That booking has nothing left to pay.", "Fully paid");
        }
        private void LoadAll(int? selectBookingId = null)
        {
            try
            {
                _loading = true;

                var all = _booking.Search("", null, null, null);
                _open = all.Where(b => b.Status != BookingStatus.Cancelled && b.Balance > 0)
                           .OrderBy(b => b.CheckInDate).ToList();

                cmbPaymentBooking.DataSource = _open.Select(b => new BookingItem(b)).ToList();
                cmbPaymentBooking.DisplayMember = nameof(BookingItem.Text);

                int idx = selectBookingId == null ? (_open.Count > 0 ? 0 : -1)
                                                  : _open.FindIndex(b => b.BookingID == selectBookingId);
                cmbPaymentBooking.SelectedIndex = idx;
                _loading = false;

                _history = _payment.GetAll();

                var today = DateTime.Today;
                var monthStart = new DateTime(today.Year, today.Month, 1);
                lblCollectedTodayAmount.Text = Money.Format(_payment.CollectedBetween(today, today.AddDays(1)));
                lblCollectedMonthAmount.Text = Money.Format(_payment.CollectedBetween(monthStart, monthStart.AddMonths(1)));
                lblOutstandingBalancesAmount.Text = Money.Format(
                    all.Where(b => b.Status != BookingStatus.Cancelled && b.Balance > 0).Sum(b => b.Balance));

                ShowBill();
                ShowHistory();
            }
            catch (Exception ex)
            {
                _loading = false;
                MessageBox.Show("Could not load payments:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- bill ----------
        private Booking? Current => (cmbPaymentBooking.SelectedItem as BookingItem)?.Booking;

        private void ShowBill()
        {
            if (_loading) return;

            var b = Current;
            txtPaymentReference.Clear();

            if (b == null)
            {
                lblPaymentTotalBillValue.Text = PaidValue.Text = lblPaymentBalanceDueValue.Text = "-";
                AmountBox.Clear();
                btnSavePayment.Enabled = false;
                return;
            }

            lblPaymentTotalBillValue.Text = Money.Format(b.Total);
            PaidValue.Text = Money.Format(b.PaidAmount);
            lblPaymentBalanceDueValue.Text = Money.Format(b.Balance);
            AmountBox.Text = b.Balance.ToString("N2");     // one click settles the full balance
            btnSavePayment.Enabled = true;
        }
        // ---------- method buttons ----------
        private void SetMethod(PaymentMethod method)
        {
            _method = method;
            var map = new (Button Btn, PaymentMethod M)[]
            {
                (btnMethodCash, PaymentMethod.Cash), (btnMethodCard, PaymentMethod.Card),
                (btnMethodMobileMoney, PaymentMethod.MobileMoney), (btnMethodBankTransfer, PaymentMethod.BankTransfer)
            };
            foreach (var (btn, m) in map)
            {
                bool active = m == method;
                btn.BackColor = active ? Navy : Color.White;
                btn.ForeColor = active ? Color.White : Navy;
            }
        }

        private void lblPaymentsTitle_Click(object sender, EventArgs e)
        {

        }



        // ---------- save ----------
        private void btnSavePayment_Click(object? sender, EventArgs e)
        {
            var b = Current;
            if (b == null) { MessageBox.Show("Choose a booking first."); return; }

            if (!decimal.TryParse(AmountBox.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal amount)
                || amount <= 0)
            {
                Warn("Enter a valid amount greater than zero.", AmountBox);
                return;
            }
            amount = Math.Round(amount, 2);

            if (amount > b.Balance)
            {
                Warn($"The amount is more than the balance due ({Money.Format(b.Balance)}).", AmountBox);
                return;
            }

            string reference = txtPaymentReference.Text.Trim();
            if (_method != PaymentMethod.Cash && reference.Length == 0)
            {
                Warn("Enter the reference for card, mobile money or bank transfer payments.", txtPaymentReference);
                return;
            }
            if (reference.Length > 50) { Warn("The reference is too long (50 characters at most).", txtPaymentReference); return; }

            var payment = new Payment
            {
                BookingID = b.BookingID,
                Amount = amount,
                Method = _method,
                Reference = reference.Length == 0 ? null : reference,
                ReceivedBy = Session.UserId
            };

            try
            {
                int id = _payment.Add(payment);
                MessageBox.Show($"Payment of {Money.Format(amount)} saved.\nReceipt RC-{id:D4}", "Payment saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAll();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Cannot save the payment");
                LoadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the payment:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private static void Warn(string message, Control focus)
        {
            MessageBox.Show(message, "Check the form", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focus.Focus();
        }



        private static string MethodText(PaymentMethod m) =>
          Regex.Replace(m.ToString(), "(?<=[a-z])(?=[A-Z])", " ");   // MobileMoney -> Mobile Money

        private void ShowHistory()
        {
            string t = txtPaymentSearch.Text.Trim();
            var shown = _history.Where(p =>
                t.Length == 0
                || p.ReceiptNo.Contains(t, StringComparison.OrdinalIgnoreCase)
                || p.GuestName.Contains(t, StringComparison.OrdinalIgnoreCase)
                || p.BookingNo.Contains(t, StringComparison.OrdinalIgnoreCase)
                || (p.Reference?.Contains(t, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();

            dgvPaymentHistory.Rows.Clear();
            foreach (var p in shown)
            {
                dgvPaymentHistory.Rows.Add(
                    p.ReceiptNo, p.GuestName, p.BookingNo, MethodText(p.Method),
                    p.Amount.ToString("N2"), p.PaidAt.ToString("dd MMM yyyy"));
            }
            dgvPaymentHistory.ClearSelection();
            lblPaymentHistoryCount.Text = $"Showing {shown.Count} of {_history.Count} payments";
        }
    }
}
