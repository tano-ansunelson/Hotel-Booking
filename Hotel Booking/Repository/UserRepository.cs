using Hotel_Booking.Data;
using Hotel_Booking.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel_Booking.Repository
{
    public class UserRepository : IUserRepository
    {
        public int Add(User u)
        {
            using var conn = Database.CreateConnection();
            using var cmd = new SqlCommand(@"
                INSERT INTO dbo.Users (Username, PasswordHash, FullName, Role, IsActive)
                OUTPUT INSERTED.UserID
                VALUES (@u, @p, @f, @r, @a)", conn);
            cmd.Parameters.AddWithValue("@u", u.Username.Trim());
            cmd.Parameters.AddWithValue("@p", u.PasswordHash);
            cmd.Parameters.AddWithValue("@f", u.FullName);
            cmd.Parameters.AddWithValue("@r", u.Role.ToString());
            cmd.Parameters.AddWithValue("@a", u.IsActive);
            conn.Open();
            return (int)cmd.ExecuteScalar()!;
        }

        public bool AnyUsers()
        {
            using var conn = Database.CreateConnection();
            using var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Users", conn);
            conn.Open();
            return (int)cmd.ExecuteScalar() > 0;
        }

        public User? GetByUsername(string username)
        {
            using var conn = Database.CreateConnection();
            using var cmd = new SqlCommand
                ("SELECT * FROM dbo.Users WHERE Username = @u", conn);

            cmd.Parameters.AddWithValue("@u", username.Trim());
            conn.Open();

            using var rd = cmd.ExecuteReader();
            if (!rd.Read())
                return null;

            return new User
            {
                UserID = (int)rd["UserID"],
                Username = (string)rd["Username"],
                PasswordHash = (string)rd["PasswordHash"],
                FullName = (string)rd["FullName"],
                Role = Enum.Parse<UserRole>((string)rd["Role"]),
                IsActive = (bool)rd["IsActive"],
                CreatedAt = (DateTime)rd["CreatedAt"]
            };
        }
    }
}
