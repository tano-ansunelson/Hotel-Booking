using Hotel_Booking.Models;
using Hotel_Booking.Repository;
using Hotel_Booking.Services;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Hotel_Booking.UserControls
{
    public partial class ucRooms : UserControl
    {
        private readonly IRoomRepository _repo = new RoomRepository();
        private List<Room> _all = new();
        private List<RoomType> _types = new();
        private RoomStatus? _filter;
        private Room? _selected;
        // the container that holds the cards; created in code so the Designer needs no change
        private readonly FlowLayoutPanel flpRoomCards = new();
        private readonly List<Panel> _cards = new();

        private static readonly Color Navy = Color.FromArgb(25, 45, 68);
        private static readonly Color Cream = Color.FromArgb(250, 242, 222);

        public ucRooms()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
        }

        private (CheckBox Box, string Name)[] AmenityBoxes => new[]
       {
            (chkTelevision, "TV"), (chkBalcony, "Balcony"), (chkWifi, "WiFi"),
            (chkBathtub, "Bathtub"), (chMiniBar, "Minibar"), (chkAirConditioning, "Air conditioning")
        };







        private void ucRooms_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            BuildCardHost();

            cmbFloor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoomStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            txtPricePerNight.ReadOnly = true;
            comboBox1.Enabled = false;   // capacity follows the room type

            _types = _repo.GetRoomTypes();
            cmbRoomType.DataSource = _types;
            cmbRoomType.SelectedIndex = -1;
            cmbFloor.SelectedIndex = -1;

            cmbRoomStatus.Items.Clear();
            cmbRoomStatus.Items.AddRange(new object[] { "Available", "Occupied", "Reserved", "Cleaning", "Out of service" });

            cmbRoomType.SelectedIndexChanged += (s, a) => ShowTypeInfo();

            btnFilterAll.Click += (s, a) => SetFilter(null);
            btnFilterAvailable.Click += (s, a) => SetFilter(RoomStatus.Available);
            btnFilterOccupied.Click += (s, a) => SetFilter(RoomStatus.Occupied);
            btnFilterReserved.Click += (s, a) => SetFilter(RoomStatus.Reserved);
            // btnFilterCleaning is hooked by the designer

            btnAddRoom.Click += btnAddRoom_Click;
            btnUpdateRoom.Click += btnUpdateRoom_Click;
            btnDeleteRoom.Click += btnDeleteRoom_Click;
            btnClearRoom.Click += (s, a) => ClearForm();

            LoadRooms();
            ClearForm();
            StyleFilters();

        }
        // ---------- card container ----------
        // swaps your nine sample cards for an empty, scrolling panel
        private void BuildCardHost()
        {
            tlpRoomCards.Controls.Remove(tlpRoomCardGrid);
            tlpRoomCardGrid.Dispose();          // also disposes pnlRoom201 and panel1..panel8

            flpRoomCards.Dock = DockStyle.Fill;
            flpRoomCards.AutoScroll = true;
            flpRoomCards.WrapContents = true;
            flpRoomCards.FlowDirection = FlowDirection.LeftToRight;
            flpRoomCards.Margin = new Padding(0);
            flpRoomCards.Padding = new Padding(0);
            flpRoomCards.BackColor = Color.FromArgb(245, 242, 236);
            tlpRoomCards.Controls.Add(flpRoomCards, 0, 0);
        }

        private void LoadRooms()
        {
            try
            {
                _all = _repo.GetTodayBoard();
                ShowCards();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load rooms:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ShowCards()
        {
            var shown = _all.Where(r => _filter == null || r.Status == _filter).ToList();

            flpRoomCards.SuspendLayout();
            foreach (var old in _cards) { flpRoomCards.Controls.Remove(old); old.Dispose(); }
            _cards.Clear();

            foreach (var room in shown)
            {
                var card = BuildCard(room);
                card.BackColor = room.RoomID == _selected?.RoomID ? Cream : Color.White;
                _cards.Add(card);
                flpRoomCards.Controls.Add(card);
            }
            flpRoomCards.ResumeLayout();

            lblRoomCount.Text = $"Showing {shown.Count} of {_all.Count} rooms";
        }

        // same layout as your sample cards: Panel > 2x4 table > number, status chip, type, floor line, price
        private Panel BuildCard(Room r)
        {
            var (back, fore) = StatusStyle.Room(r.Status);

            var card = new Panel
            {
                Size = new Size(236, 170),
                Margin = new Padding(0, 0, 12, 12),
                Padding = new Padding(16, 10, 12, 8),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Tag = r
            };

            var tlp = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4,
                Margin = new Padding(0),
                BackColor = Color.Transparent
            };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 24F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 24F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 24F));

            var number = new Label
            {
                Text = r.RoomNumber,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 16.2F, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 43, 70)
            };
            var status = new Label
            {
                Text = StatusStyle.Pretty(r.Status),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 7.2F, FontStyle.Bold),
                BackColor = back,
                ForeColor = fore,
                Margin = new Padding(0, 8, 0, 8)
            };
            var type = new Label
            {
                Text = r.RoomTypeName,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Navy
            };
            var info = new Label
            {
                Text = $"Floor {r.Floor} · {r.RoomTypeDescription}",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 7.8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(105, 119, 139)
            };
            var price = new Label
            {
                Text = $"GHS {r.PricePerNight:N0} / night",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 43, 70)
            };

            tlp.Controls.Add(number, 0, 0);
            tlp.Controls.Add(status, 1, 0);
            tlp.Controls.Add(type, 0, 1);
            tlp.Controls.Add(info, 0, 2);
            tlp.Controls.Add(price, 0, 3);
            tlp.SetColumnSpan(type, 2);
            tlp.SetColumnSpan(info, 2);
            tlp.SetColumnSpan(price, 2);

            card.Controls.Add(tlp);
            WireClicks(card, card);
            return card;
        }


        // a click on the card or on any label inside it selects the room
        private void WireClicks(Control control, Panel card)
        {
            control.Cursor = Cursors.Hand;
            control.Click += (s, a) => OnCardClicked(card);
            foreach (Control child in control.Controls) WireClicks(child, card);
        }

        private void OnCardClicked(Panel clicked)
        {
            _selected = clicked.Tag as Room;
            foreach (var c in _cards) c.BackColor = c == clicked ? Cream : Color.White;
            if (_selected != null) FillForm(_selected);
        }

        // ---------- filters ----------
        private void btnFilterCleaning_Click(object sender, EventArgs e) => SetFilter(RoomStatus.Cleaning);

        private void SetFilter(RoomStatus? status)
        {
            _filter = status;
            StyleFilters();
            ShowCards();
        }
        private void StyleFilters()
        {
            var map = new (Button Btn, RoomStatus? Status)[]
            {
                (btnFilterAll, null), (btnFilterAvailable, RoomStatus.Available), (btnFilterOccupied, RoomStatus.Occupied),
                (btnFilterReserved, RoomStatus.Reserved), (btnFilterCleaning, RoomStatus.Cleaning)
            };
            foreach (var (btn, status) in map)
            {
                bool active = status == _filter;
                btn.BackColor = active ? Color.FromArgb(20, 43, 70) : Color.White;
                btn.ForeColor = active ? Color.White : Navy;
            }
        }

        private void ShowTypeInfo()
        {
            if (cmbRoomType.SelectedItem is RoomType t)
            {
                txtPricePerNight.Text = t.PricePerNight.ToString("N2");
                comboBox1.SelectedIndex = Math.Clamp(t.Capacity, 1, comboBox1.Items.Count) - 1;
            }
            else
            {
                txtPricePerNight.Clear();
                comboBox1.SelectedIndex = -1;
            }
        }
        private void FillForm(Room r)
        {
            txtRoomNumber.Text = r.RoomNumber;
            cmbFloor.SelectedIndex = cmbFloor.FindStringExact(r.Floor.ToString());
            cmbRoomType.SelectedItem = _types.FirstOrDefault(t => t.RoomTypeID == r.RoomTypeID);
            cmbRoomStatus.SelectedIndex = cmbRoomStatus.FindStringExact(StatusStyle.Pretty(r.Status));

            var have = (r.Amenities ?? "").Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            foreach (var (box, name) in AmenityBoxes)
                box.Checked = have.Contains(name, StringComparer.OrdinalIgnoreCase);
        }
        private Room? ReadForm()
        {
            string number = txtRoomNumber.Text.Trim();
            if (number.Length == 0 || number.Length > 10) { Warn("Enter a room number (up to 10 characters).", txtRoomNumber); return null; }
            if (cmbFloor.SelectedIndex < 0) { Warn("Choose a floor.", cmbFloor); return null; }
            if (cmbRoomType.SelectedItem is not RoomType type) { Warn("Choose a room type.", cmbRoomType); return null; }

            // Occupied and Reserved come from bookings automatically, so only these are stored
            RoomStatus status = cmbRoomStatus.Text switch
            {
                "Cleaning" => RoomStatus.Cleaning,
                "Out of service" => RoomStatus.OutOfService,
                _ => RoomStatus.Available
            };

            var picked = AmenityBoxes.Where(a => a.Box.Checked).Select(a => a.Name);

            return new Room
            {
                RoomID = _selected?.RoomID ?? 0,
                RoomNumber = number,
                Floor = int.Parse(cmbFloor.Text),
                RoomTypeID = type.RoomTypeID,
                Status = status,
                Notes = _selected?.Notes,
                Amenities = picked.Any() ? string.Join(", ", picked) : null
            };
        }
        private static void Warn(string message, Control focus)
        {
            MessageBox.Show(message, "Check the form", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focus.Focus();
        }
        //private void btnFilterCleaning_Click(object sender, EventArgs e)
        //{

        //}
        // ---------- buttons ----------
        private void btnAddRoom_Click(object? sender, EventArgs e)
        {
            _selected = null;           // adding always creates a new room
            var r = ReadForm();
            if (r == null) return;

            if (_repo.NumberExists(r.RoomNumber)) { Warn("A room with this number already exists.", txtRoomNumber); return; }
            try
            {
                _repo.Add(r);
                LoadRooms();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add the room:\n" + ex.Message);
            }
        }
        private void btnUpdateRoom_Click(object? sender, EventArgs e)
        {
            if (_selected == null) { MessageBox.Show("Click a room card first."); return; }
            var r = ReadForm();
            if (r == null) return;

            if (_repo.NumberExists(r.RoomNumber, r.RoomID)) { Warn("Another room already uses this number.", txtRoomNumber); return; }
            try
            {
                _repo.Update(r);
                LoadRooms();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update the room:\n" + ex.Message);
            }
        }
        private void ClearForm()
        {
            _selected = null;
            txtRoomNumber.Clear();
            cmbFloor.SelectedIndex = -1;
            cmbRoomType.SelectedIndex = -1;
            cmbRoomStatus.SelectedIndex = 0;
            foreach (var (box, _) in AmenityBoxes) box.Checked = false;
            foreach (var c in _cards) c.BackColor = Color.White;
            txtRoomNumber.Focus();
        }
        private void tlpRoomCardGrid_Paint(object sender, PaintEventArgs e)
        {

        }
        private void btnDeleteRoom_Click(object? sender, EventArgs e)
        {
            if (_selected == null) { MessageBox.Show("Click a room card first."); return; }
            var answer = MessageBox.Show($"Delete room {_selected.RoomNumber}? This cannot be undone.",
                "Delete room", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                _repo.Delete(_selected.RoomID);
                LoadRooms();
                ClearForm();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("This room has bookings, so it cannot be deleted. Set it to Out of service instead.", "Cannot delete");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete the room:\n" + ex.Message);
            }
        }

        private void tableLayoutPanel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbFloor_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbRoomStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tlpRoomsHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        // leave these empty: the designer file still refers to them
        //private void cmbFloor_SelectedIndexChanged(object sender, EventArgs e) { }
        //private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        //private void cmbRoomStatus_SelectedIndexChanged(object sender, EventArgs e) { }
        //private void tableLayoutPanel9_Paint(object sender, PaintEventArgs e) { }
        //private void tlpRoomsHeader_Paint(object sender, PaintEventArgs e) { }
        //private void tlpRoomCardGrid_Paint(object sender, PaintEventArgs e) { }
    }
}
