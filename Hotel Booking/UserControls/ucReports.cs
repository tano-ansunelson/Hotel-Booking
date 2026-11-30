using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Hotel_Booking.UserControls
{
    public partial class ucReports : UserControl
    {
        public ucReports()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            cmbReportPeriod.SelectedIndex = 2;
        }

        private void ucReports_Load(object sender, EventArgs e)
        {

        }

        private void tlpReportsMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cmbReportPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
