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

namespace Hotel_Booking
{
    public partial class frmLogin : Form
    {
        private readonly IUserRepository _users = new UserRepository();
        private int _failedAttempts;
        public frmLogin()
        {
            this.Dock = DockStyle.Fill;
            InitializeComponent();
            AcceptButton = btnSignIn;
            lbError.Visible = false;
            Round(pnlLogo, 10);
            Round(btnSignIn, 8);
        }

        private void lblLogoIcon_Click(object sender, EventArgs e)
        {

        }

        private void lblHotelName_Click(object sender, EventArgs e)
        {

        }

        private void lblDescription_Click(object sender, EventArgs e)
        {

        }

        private void lblHotelSubtitle_Click(object sender, EventArgs e)
        {

        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void lnkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username.Length == 0 || password.Length == 0)
            {
                MessageBox.Show("Enter your username and password.");
                return;
            }

            try
            {
                User? user = _users.GetByUsername(username);

                if (user == null)
                {
                    MessageBox.Show("DEBUG: no user named '" + username + "'.");
                    return;
                }
                if (!user.IsActive)
                {
                    MessageBox.Show("DEBUG: this user is inactive.");
                    return;
                }
                if (!PasswordHasher.Verify(password, user.PasswordHash))
                {
                    MessageBox.Show("DEBUG: wrong password.");
                    txtPassword.Clear();
                    return;
                }

                Session.CurrentUser = user;

                var main = new frmMain();               // build first: any error is caught below
                main.FormClosed += (s, args) =>
                {
                    if (main.LoggedOut)
                    {
                        Session.CurrentUser = null;
                        txtPassword.Clear();
                        Show();
                    }
                    else Close();
                };
                main.Show();
                Hide();                                  // hide the login only after main is up
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Sign-in failed");
            }
        }

        //private void btnSignIn_Click(object sender, EventArgs e)
        //{



        //    lbError.Visible = false;
        //    string username = txtUsername.Text.Trim();
        //    string password = txtPassword.Text;


        //    if (username.Length == 0 || password.Length == 0)
        //    {
        //        ShowError("Please enter username and password");
        //        return;
        //    }


        //    if (_failedAttempts >= 5)
        //    {
        //        ShowError("Too many failed attempts. Please try again later.");
        //        return;
        //    }



        //    try
        //    {
        //        User? user = _users.GetByUsername(username);

        //        if (user == null || !user.IsActive || !PasswordHasher.verify(password, user.PasswordHash))
        //        {
        //            _failedAttempts++;
        //            ShowError("Invalid username or password");
        //            txtPassword.Clear();
        //            txtPassword.Focus();
        //            return;
        //        }

        //        _failedAttempts = 0;
        //        Session.CurrentUser = user;
        //        Hide();
        //        var main = new frmMain();
        //        main.FormClosed += (s, args) => Close();                //{
        //        //    //if (main.LoggedOut)
        //        //    //{
        //        //    //    Session.CurrentUser = null;
        //        //    //    txtPassword.Clear();
        //        //    //    Show();
        //        //    //}
        //        //    else Close();
        //        //};
        //        main.Close();
        //    }
        //    catch (Exception ex)
        //    {
        //        ShowError("Cannot reach the database: " + ex.Message);

        //    }
        //}











        private void ShowError(string message)
        {
            lbError.Text = message;
            lbError.Visible = true;
        }



        private static void Round(Control c, int radius)
        {
            int d = radius * 2;
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(c.Width - d, 0, d, d, 270, 90);
            path.AddArc(c.Width - d, c.Height - d, d, d, 0, 90);
            path.AddArc(0, c.Height - d, d, d, 90, 90);
            path.CloseFigure();
            c.Region = new Region(path);
        }

        private void lbError_Click(object sender, EventArgs e)
        {

        }
    }
}
