using Hotel_Booking.Data;
using Hotel_Booking.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Hotel_Booking.Repository;

public class BookingRepository : IBookingRepository
{
    private const string Select = @"
            SELECT b.*, g.FirstName + ' ' + g.LastName AS GuestName, g.PhoneNumber AS GuestPhone,
                   r.RoomNumber, t.Name AS RoomTypeName,
                   ISNULL((SELECT SUM(p.Amount) FROM dbo.Payments p WHERE p.BookingID = b.BookingID), 0) AS PaidAmount
            FROM dbo.Bookings b
            JOIN dbo.Guests g ON g.GuestID = b.GuestID
            JOIN dbo.Rooms r ON r.RoomID = b.RoomID
            JOIN dbo.RoomTypes t ON t.RoomTypeID = r.RoomTypeID ";


    public int Create(Booking b)
    {
        using var conn = Database.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction(System.Data.IsolationLevel.Serializable);
        try
        {
            using (var check = new SqlCommand(@"
              SELECT COUNT(*) FROM dbo.Bookings
                    WHERE RoomID = @room AND Status NOT IN('Cancelled', 'CheckedOut')
                      AND @in < CheckOutDate AND @out > CheckInDate", conn, tx))
            {
                check.Parameters.AddWithValue("@room", b.RoomID);
                check.Parameters.AddWithValue("@in", b.CheckInDate.Date);
                check.Parameters.AddWithValue("@out", b.CheckOutDate.Date);
                if ((int)check.ExecuteScalar()! > 0)
                    throw new InvalidOperationException("That room was just booked for these dates. Please search again.");
            }

            // the same guest cannot hold two rooms for overlapping dates
            using (var guestCheck = new SqlCommand(@"
    SELECT TOP 1 r.RoomNumber
    FROM dbo.Bookings b
    JOIN dbo.Rooms r ON r.RoomID = b.RoomID
    WHERE b.GuestID = @g AND b.Status NOT IN ('Cancelled','CheckedOut')
      AND @in < b.CheckOutDate AND @out > b.CheckInDate", conn, tx))
            {
                guestCheck.Parameters.AddWithValue("@g", b.GuestID);
                guestCheck.Parameters.AddWithValue("@in", b.CheckInDate.Date);
                guestCheck.Parameters.AddWithValue("@out", b.CheckOutDate.Date);
                if (guestCheck.ExecuteScalar() is string existingRoom)
                    throw new InvalidOperationException(
                        $"This guest already has a booking for these dates (room {existingRoom}).");
            }


            // 2. Save it
            using var cmd = new SqlCommand(@"
                    INSERT INTO dbo.Bookings
                        (GuestID, RoomID, CheckInDate, CheckOutDate, Adults, NightlyRate, TaxRate, Status, SpecialRequests, CreatedBy)
                    OUTPUT INSERTED.BookingID
                    VALUES (@g, @room, @in, @out, @ad, @rate, @tax, @st, @sr, @by)", conn, tx);
            cmd.Parameters.AddWithValue("@g", b.GuestID);
            cmd.Parameters.AddWithValue("@room", b.RoomID);
            cmd.Parameters.AddWithValue("@in", b.CheckInDate.Date);
            cmd.Parameters.AddWithValue("@out", b.CheckOutDate.Date);
            cmd.Parameters.AddWithValue("@ad", b.Adults);
            cmd.Parameters.AddWithValue("@rate", b.NightlyRate);
            cmd.Parameters.AddWithValue("@tax", b.TaxRate);
            cmd.Parameters.AddWithValue("@st", b.Status.ToString());
            cmd.Parameters.AddWithValue("@sr", (object?)b.SpecialRequests ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@by", (object?)b.CreatedBy ?? DBNull.Value);
            int id = (int)cmd.ExecuteScalar()!;

            tx.Commit();
            return id;


        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public List<Booking> Search(string text, string? status, DateTime? from, DateTime? to)
    {
        var list = new List<Booking>();
        using var conn = Database.CreateConnection();
        using var cmd = new SqlCommand(@"
                SELECT b.*, g.FirstName + ' ' + g.LastName AS GuestName, r.RoomNumber, t.Name AS RoomTypeName,
                       ISNULL((SELECT SUM(p.Amount) FROM dbo.Payments p WHERE p.BookingID = b.BookingID), 0) AS PaidAmount
                FROM dbo.Bookings b
                JOIN dbo.Guests g ON g.GuestID = b.GuestID
                JOIN dbo.Rooms r ON r.RoomID = b.RoomID
                JOIN dbo.RoomTypes t ON t.RoomTypeID = r.RoomTypeID
                WHERE (@t = '' OR g.FirstName + ' ' + g.LastName LIKE @like OR b.BookingNo LIKE @like OR r.RoomNumber LIKE @like)
                  AND (@st IS NULL OR b.Status = @st)
                  AND (@from IS NULL OR b.CheckInDate >= @from)
                  AND (@to IS NULL OR b.CheckInDate <= @to)
                ORDER BY b.CreatedAt DESC", conn);
        cmd.Parameters.AddWithValue("@t", text.Trim());
        cmd.Parameters.AddWithValue("@like", "%" + text.Trim() + "%");
        cmd.Parameters.AddWithValue("@st", (object?)status ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@from", (object?)from?.Date ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@to", (object?)to?.Date ?? DBNull.Value);
        conn.Open();
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            list.Add(new Booking
            {
                BookingID = (int)rd["BookingID"],
                BookingNo = (string)rd["BookingNo"],
                GuestID = (int)rd["GuestID"],
                RoomID = (int)rd["RoomID"],
                CheckInDate = (DateTime)rd["CheckInDate"],
                CheckOutDate = (DateTime)rd["CheckOutDate"],
                Adults = (int)rd["Adults"],
                NightlyRate = (decimal)rd["NightlyRate"],
                TaxRate = (decimal)rd["TaxRate"],
                Status = Enum.Parse<BookingStatus>((string)rd["Status"]),
                SpecialRequests = rd["SpecialRequests"] as string,
                CreatedAt = (DateTime)rd["CreatedAt"],
                GuestName = (string)rd["GuestName"],
                RoomNumber = (string)rd["RoomNumber"],
                RoomTypeName = (string)rd["RoomTypeName"],
                PaidAmount = (decimal)rd["PaidAmount"]
            });
        }
        return list;
    }

    //public void UpdateStatus(int bookingId, string status)
    //{
    //    using var conn = Database.CreateConnection();
    //    using var cmd = new SqlCommand("UPDATE dbo.Bookings SET Status=@s WHERE BookingID=@id", conn);
    //    cmd.Parameters.AddWithValue("@s", status.ToString());
    //    cmd.Parameters.AddWithValue("@id", bookingId);
    //    conn.Open();
    //    cmd.ExecuteNonQuery();
    //}

    public List<Booking> GetArrivals(DateTime date) =>
            Run(Select + "WHERE b.CheckInDate = @d AND b.Status <> 'Cancelled' ORDER BY g.FirstName",
                cmd => cmd.Parameters.AddWithValue("@d", date.Date));

    public List<Booking> GetDepartures(DateTime date) =>
        Run(Select + "WHERE b.CheckOutDate = @d AND b.Status IN ('CheckedIn','CheckedOut') ORDER BY g.FirstName",
            cmd => cmd.Parameters.AddWithValue("@d", date.Date));




    private static List<Booking> Run(string sql, Action<SqlCommand> bind)
    {
        var list = new List<Booking>();
        using var conn = Database.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        bind(cmd);
        conn.Open();
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            list.Add(new Booking
            {
                BookingID = (int)rd["BookingID"],
                BookingNo = (string)rd["BookingNo"],
                GuestID = (int)rd["GuestID"],
                RoomID = (int)rd["RoomID"],
                CheckInDate = (DateTime)rd["CheckInDate"],
                CheckOutDate = (DateTime)rd["CheckOutDate"],
                Adults = (int)rd["Adults"],
                NightlyRate = (decimal)rd["NightlyRate"],
                TaxRate = (decimal)rd["TaxRate"],
                Status = Enum.Parse<BookingStatus>((string)rd["Status"]),
                SpecialRequests = rd["SpecialRequests"] as string,
                ActualCheckIn = rd["ActualCheckIn"] as DateTime?,
                ActualCheckOut = rd["ActualCheckOut"] as DateTime?,
                CreatedAt = (DateTime)rd["CreatedAt"],
                GuestName = (string)rd["GuestName"],
                GuestPhone = (string)rd["GuestPhone"],
                RoomNumber = (string)rd["RoomNumber"],
                RoomTypeName = (string)rd["RoomTypeName"],
                PaidAmount = (decimal)rd["PaidAmount"]
            });
        }
        return list;
    }

    public void UpdateStatus(int bookingId, BookingStatus status)
    {
        using var conn = Database.CreateConnection();
        using var cmd = new SqlCommand("UPDATE dbo.Bookings SET Status=@s WHERE BookingID=@id", conn);
        cmd.Parameters.AddWithValue("@s", status.ToString());
        cmd.Parameters.AddWithValue("@id", bookingId);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public List<Booking> GetInHouse() =>
     Run(Select + "WHERE b.Status = 'CheckedIn' ORDER BY b.CheckOutDate, g.FirstName", _ => { });

    public void CheckIn(int bookingId, DateTime when)
    {
        using var conn = Database.CreateConnection();
        using var cmd = new SqlCommand(@"
        UPDATE dbo.Bookings SET Status='CheckedIn', ActualCheckIn=@t
        WHERE BookingID=@id AND Status IN ('Pending','Confirmed')", conn);
        cmd.Parameters.AddWithValue("@t", when);
        cmd.Parameters.AddWithValue("@id", bookingId);
        conn.Open();
        if (cmd.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("This booking can no longer be checked in.");
    }

    // marks the booking CheckedOut and sends the room to Cleaning, in one transaction
    public void CheckOut(int bookingId, DateTime when)
    {
        using var conn = Database.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            using (var cmd = new SqlCommand(@"
            UPDATE dbo.Bookings SET Status='CheckedOut', ActualCheckOut=@t
            WHERE BookingID=@id AND Status='CheckedIn'", conn, tx))
            {
                cmd.Parameters.AddWithValue("@t", when);
                cmd.Parameters.AddWithValue("@id", bookingId);
                if (cmd.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("This booking is not checked in.");
            }
            using (var cmd = new SqlCommand(@"
            UPDATE dbo.Rooms SET Status='Cleaning'
            WHERE RoomID = (SELECT RoomID FROM dbo.Bookings WHERE BookingID=@id)", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", bookingId);
                cmd.ExecuteNonQuery();
            }
            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }
}

