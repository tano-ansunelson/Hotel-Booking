using Hotel_Booking.Models;
using Hotel_Booking.Repository;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Hotel_Booking.UserControls
{
    public partial class ucGuests : UserControl
    {

        private readonly IGuestRepository _repo = new GuestRepository();
        private List<Guest> _all = new();
        public ucGuests()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
        }

        private void ucGuests_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            btnAddGuest.Click += btnAddGuest_Click;
            btnUpdateGuest.Click += btnUpdateGuest_Click;
            btnClearGuest.Click += (s, a) => ClearForm();
            txtSearchGuests.TextChanged += (s, a) => ApplyFilter();
            dgvGuests.CellClick += dgvGuests_CellClick;

            LoadGuests();
            ClearForm();

        }

        private void LoadGuests()
        {
            _all = _repo.GetAll();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string t = txtSearchGuests.Text.Trim();
            var shown = _all.Where(g =>
                t.Length == 0
                || g.FullName.Contains(t, StringComparison.OrdinalIgnoreCase)
                || g.PhoneNumber.Contains(t)
                || g.GuestID.ToString() == t).ToList();

            dgvGuests.Rows.Clear();
            foreach (var g in shown)
            {
                int i = dgvGuests.Rows.Add(g.GuestID, g.FullName, g.Nationality, g.Stays, g.PhoneNumber, g.Email);
                dgvGuests.Rows[i].Tag = g;
            }
            dgvGuests.ClearSelection();
            lblGuestCount.Text = $"Showing {shown.Count} of {_all.Count} guests";
        }


        private void lblGuestCount_Click(object sender, EventArgs e)
        {

        }

        private void dgvGuests_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvGuests.Rows[e.RowIndex].Tag is Guest g) FillForm(g);

        }




        private void pnlAllGuests_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvGuests_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pnlGuestsHeader_Paint(object sender, PaintEventArgs e)
        {

        }


        private static string? NullIfEmpty(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

        /// <summary>Returns null (after showing a message) when something is wrong.</summary>
        private Guest? ReadForm()
        {
            if (txtFirstName.Text.Trim().Length == 0) { Warn("Enter the first name.", txtFirstName); return null; }
            if (txtLastName.Text.Trim().Length == 0) { Warn("Enter the last name.", txtLastName); return null; }
            if (!Regex.IsMatch(txtPhoneNumber.Text.Trim(), @"^\+?[0-9 ]{7,15}$"))
            {
                Warn("Enter a valid phone number (7 to 15 digits).", txtPhoneNumber);
                return null;
            }
            string email = txtEmail.Text.Trim();
            if (email.Length > 0)
            {
                try { _ = new MailAddress(email); }
                catch { Warn("That email address is not valid.", txtEmail); return null; }
            }

            int.TryParse(txtGuestId.Text, out int id);
            return new Guest
            {
                GuestID = id,
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Email = NullIfEmpty(email),
                IdType = cmbIdType.SelectedItem?.ToString(),
                IdNumber = NullIfEmpty(txtIdNumber.Text),
                Nationality = NullIfEmpty(cmbNationality.Text),
                Address = NullIfEmpty(txtAddress.Text)
            };
        }

        //butons

        private void btnAddGuest_Click(object sender, EventArgs e)
        {
            var g = ReadForm();
            if (g == null) return;
            if (_repo.PhoneExists(g.PhoneNumber))
            {
                Warn("A guest with this phone number already exists.", txtPhoneNumber);
                return;
            }
            try
            {
                _repo.Add(g);
                LoadGuests();
                ClearForm();
                MessageBox.Show("Guest added.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) when (ex.Number is 2627 or 2601)
            {
                MessageBox.Show("A guest with this phone number already exists.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the guest:\n" + ex.Message);
            }
        }

        private void btnUpdateGuest_Click(object? sender, EventArgs e)
        {
            if (txtGuestId.Text.Length == 0)
            {
                MessageBox.Show("Click a guest in the list first.");
                return;
            }
            var g = ReadForm();
            if (g == null) return;

            if (_repo.PhoneExists(g.PhoneNumber, g.GuestID))
            {
                Warn("Another guest already uses this phone number.", txtPhoneNumber);
                return;
            }
            try
            {
                _repo.Update(g);
                LoadGuests();
                ClearForm();
                MessageBox.Show("Guest updated.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) when (ex.Number is 2627 or 2601)
            {
                MessageBox.Show("Another guest already uses this phone number.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update the guest:\n" + ex.Message);
            }
        }

        private void btnDeleteGuest_Click(object sender, EventArgs e)
        {
            if (txtGuestId.Text.Length == 0)
            {
                MessageBox.Show("Click a guest in the list first.");
                return;
            }
            var answer = MessageBox.Show($"Delete {txtFirstName.Text} {txtLastName.Text}? This cannot be undone.",
                "Delete guest", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                _repo.Delete(int.Parse(txtGuestId.Text));
                LoadGuests();
                ClearForm();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("This guest has bookings, so they cannot be deleted.", "Cannot delete");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete the guest:\n" + ex.Message);
            }

        }






        private static void Warn(string message, Control focus)
        {
            MessageBox.Show(message, "Check the form", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focus.Focus();
        }


        private void FillForm(Guest g)
        {
            txtGuestId.Text = g.GuestID.ToString();
            txtFirstName.Text = g.FirstName;
            txtLastName.Text = g.LastName;
            txtPhoneNumber.Text = g.PhoneNumber;
            txtEmail.Text = g.Email;
            cmbIdType.SelectedIndex = cmbIdType.FindStringExact(g.IdType ?? "");
            txtIdNumber.Text = g.IdNumber;
            cmbNationality.Text = g.Nationality ?? "";
            txtAddress.Text = g.Address;
        }

        private void ClearForm()
        {
            txtGuestId.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPhoneNumber.Clear();
            txtEmail.Clear();
            cmbIdType.SelectedIndex = -1;
            txtIdNumber.Clear();
            cmbNationality.SelectedIndex = -1;
            cmbNationality.Text = "";
            txtAddress.Clear();
            dgvGuests.ClearSelection();
            txtFirstName.Focus();
        }



        private void dgvGuests_CellContentClick_1(object sender, DataGridViewCellEventArgs e) { }
        private void lblGuestCount_Click_1(object sender, EventArgs e) { }
        private void pnlGuestsHeader_Paint_1(object sender, PaintEventArgs e) { }
    }
}
