using Hotel_Booking.Data;
using Hotel_Booking.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel_Booking.Repository
{
    public class PaymentRepository : IPaymentRepository
    {
        public int Add(Payment payment)
        {
            using var conn = Database.CreateConnection();
            conn.Open();
            using var tx = conn.BeginTransaction(System.Data.IsolationLevel.Serializable);
            try
            {
                // 1. read the booking (locked) and what has been paid so far
                string status;
                DateTime checkIn, checkOut;
                decimal rate, taxRate;
                using (var cmd = new SqlCommand(@"
                    SELECT Status, CheckInDate, CheckOutDate, NightlyRate, TaxRate
                    FROM dbo.Bookings WITH (UPDLOCK, HOLDLOCK) WHERE BookingID = @id", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", payment.BookingID);
                    using var rd = cmd.ExecuteReader();
                    if (!rd.Read()) throw new InvalidOperationException("That booking no longer exists.");
                    status = (string)rd["Status"];
                    checkIn = (DateTime)rd["CheckInDate"];
                    checkOut = (DateTime)rd["CheckOutDate"];
                    rate = (decimal)rd["NightlyRate"];
                    taxRate = (decimal)rd["TaxRate"];
                }
                decimal paid;
                using (var cmd = new SqlCommand(
                    "SELECT ISNULL(SUM(Amount), 0) FROM dbo.Payments WHERE BookingID = @id", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", payment.BookingID);
                    paid = (decimal)cmd.ExecuteScalar()!;
                }

                if (status == "Cancelled")
                    throw new InvalidOperationException("This booking is cancelled, so it cannot take payments.");

                // same formula as Booking.Total
                decimal subtotal = Math.Max((checkOut.Date - checkIn.Date).Days, 0) * rate;
                decimal total = subtotal + Math.Round(subtotal * taxRate / 100m, 2);
                decimal balance = total - paid;

                if (balance <= 0)
                    throw new InvalidOperationException("This booking is already fully paid.");
                if (payment.Amount > balance)
                    throw new InvalidOperationException($"The amount is more than the balance due (GHS {balance:N2}).");

                // 2. save the payment
                using var insert = new SqlCommand(@"
                    INSERT INTO dbo.Payments (BookingID, Amount, Method, Reference, ReceivedBy)
                    OUTPUT INSERTED.PaymentID
                    VALUES (@b, @a, @m, @r, @u)", conn, tx);
                insert.Parameters.AddWithValue("@b", payment.BookingID);
                insert.Parameters.AddWithValue("@a", payment.Amount);
                insert.Parameters.AddWithValue("@m", payment.Method.ToString());
                insert.Parameters.AddWithValue("@r", (object?)payment.Reference ?? DBNull.Value);
                insert.Parameters.AddWithValue("@u", (object?)payment.ReceivedBy ?? DBNull.Value);
                int id = (int)insert.ExecuteScalar()!;

                tx.Commit();
                return id;
            }
            catch
            {
                tx.Rollback();
                throw;
            }

        }

        public decimal CollectedBetween(DateTime from, DateTime toExclusive)
        {

            using var conn = Database.CreateConnection();
            using var cmd = new SqlCommand(
                 "SELECT ISNULL(SUM(Amount), 0) FROM dbo.Payments WHERE PaidAt >= @f AND PaidAt < @t", conn);
            cmd.Parameters.AddWithValue("@f", from);
            cmd.Parameters.AddWithValue("@t", toExclusive);
            conn.Open();
            return (decimal)cmd.ExecuteScalar()!;



            // throw new NotImplementedException();
        }

        public List<Payment> GetAll()
        {
            var list = new List<Payment>();
            using var conn = Database.CreateConnection();
            using var cmd = new SqlCommand(@"
                SELECT p.*, b.BookingNo, g.FirstName + ' ' + g.LastName AS GuestName
                FROM dbo.Payments p
                JOIN dbo.Bookings b ON b.BookingID = p.BookingID
                JOIN dbo.Guests g ON g.GuestID = b.GuestID
                ORDER BY p.PaidAt DESC", conn);
            conn.Open();
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new Payment
                {
                    PaymentID = (int)rd["PaymentID"],
                    BookingID = (int)rd["BookingID"],
                    Amount = (decimal)rd["Amount"],
                    Method = Enum.Parse<PaymentMethod>((string)rd["Method"]),

                    Reference = rd["Reference"] as string,
                    PaidAt = (DateTime)rd["PaidAt"],
                    ReceivedBy = rd["ReceivedBy"] as int?,
                    BookingNo = (string)rd["BookingNo"],
                    GuestName = (string)rd["GuestName"]
                });

            }

            return list;
        }
    }
}
