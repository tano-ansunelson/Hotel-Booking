namespace Hotel_Booking
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            if (!Hotel_Booking.Data.Database.TestConnection(out var err))
            {
                MessageBox.Show("Cannot connect to the database:\n" + err);
                return;
            }

            Application.Run(new frmLogin());

            var users = new Hotel_Booking.Repository.UserRepository();
            if (!users.AnyUsers())
            {

                users.Add(new Hotel_Booking.Models.User
                {
                    Username = "admin",
                    PasswordHash = Hotel_Booking.Services.PasswordHasher.Hash("Admin@123"),
                    FullName = "System Administrator",
                    Role = Hotel_Booking.Models.UserRole.Admin
                });
                users.Add(new Hotel_Booking.Models.User
                {
                    Username = "ama",
                    PasswordHash = Hotel_Booking.Services.PasswordHasher.Hash("Ama@123"),
                    FullName = "Ama Mensah",
                    Role = Hotel_Booking.Models.UserRole.Receptionist
                });
            }
        }
    }
}

