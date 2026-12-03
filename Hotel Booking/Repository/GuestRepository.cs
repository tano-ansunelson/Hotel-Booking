using Hotel_Booking.Data;
using Hotel_Booking.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel_Booking.Repository;

public class GuestRepository : IGuestRepository
{
    public int Add(Guest guest)
    {
        using var conn = Database.CreateConnection();
        using var cmd = new SqlCommand(@"
                INSERT INTO dbo.Guests (FirstName, LastName, PhoneNumber, Email, IdType, IdNumber, Nationality, Address)
                OUTPUT INSERTED.GuestID
                VALUES (@fn, @ln, @ph, @em, @it, @in, @na, @ad)", conn);
        Bind(cmd, guest);
        conn.Open();
        return (int)cmd.ExecuteScalar()!;
    }

    public void Delete(int guestId)
    {
        using var conn = Database.CreateConnection();
        using var cmd = new SqlCommand("DELETE FROM dbo.Guests WHERE GuestID=@id", conn);
        cmd.Parameters.AddWithValue("@id", guestId);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public List<Guest> GetAll() => Search("");


    public bool PhoneExists(string phone, int? exceptGuestId = null)
    {
        using var conn = Database.CreateConnection();
        using var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Guests WHERE PhoneNumber=@p AND (@id IS NULL OR GuestID<>@id)", conn);
        cmd.Parameters.AddWithValue("@p", phone.Trim());
        cmd.Parameters.AddWithValue("@id", (object?)exceptGuestId ?? DBNull.Value);
        conn.Open();
        return (int)cmd.ExecuteScalar() > 0;
    }

    public List<Guest> Search(string text)
    {
        var list = new List<Guest>();
        using var conn = Database.CreateConnection();
        using var cmd = new SqlCommand(@"
        SELECT g.*,
               (SELECT COUNT(*) FROM dbo.Bookings b WHERE b.GuestID = g.GuestID AND b.Status <> 'Cancelled') AS Stays
        FROM dbo.Guests g
        WHERE @t = '' OR g.FirstName LIKE @like OR g.LastName LIKE @like
           OR g.PhoneNumber LIKE @like OR CAST(g.GuestID AS NVARCHAR(10)) = @t
        ORDER BY g.FirstName, g.LastName", conn);
        cmd.Parameters.AddWithValue("@t", text.Trim());
        cmd.Parameters.AddWithValue("@like", "%" + text.Trim() + "%");
        conn.Open();
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            list.Add(new Guest
            {
                GuestID = (int)rd["GuestID"],
                FirstName = (string)rd["FirstName"],
                LastName = (string)rd["LastName"],
                PhoneNumber = (string)rd["PhoneNumber"],
                Email = rd["Email"] as string,
                IdType = rd["IdType"] as string,
                IdNumber = rd["IdNumber"] as string,
                Nationality = rd["Nationality"] as string,
                Address = rd["Address"] as string,
                CreatedAt = (DateTime)rd["CreatedAt"],
                Stays = (int)rd["Stays"]
            });
        }
        return list;
    }

    public void Update(Guest guest)
    {
        using var conn = Database.CreateConnection();
        using var cmd = new SqlCommand(@"
                UPDATE dbo.Guests SET FirstName=@fn, LastName=@ln, PhoneNumber=@ph, Email=@em,
                       IdType=@it, IdNumber=@in, Nationality=@na, Address=@ad
                WHERE GuestID=@id", conn);
        Bind(cmd, guest);

        cmd.Parameters.AddWithValue("@id", guest.GuestID);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    // guests who have no active booking overlapping these dates
    public List<Guest> GetAvailableForStay(DateTime checkIn, DateTime checkOut)
    {
        var list = new List<Guest>();
        using var conn = Database.CreateConnection();
        using var cmd = new SqlCommand(@"
        SELECT g.* FROM dbo.Guests g
        WHERE NOT EXISTS (
            SELECT 1 FROM dbo.Bookings b
            WHERE b.GuestID = g.GuestID
              AND b.Status NOT IN ('Cancelled','CheckedOut')
              AND @in < b.CheckOutDate AND @out > b.CheckInDate)
        ORDER BY g.FirstName, g.LastName", conn);
        cmd.Parameters.AddWithValue("@in", checkIn.Date);
        cmd.Parameters.AddWithValue("@out", checkOut.Date);
        conn.Open();
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            list.Add(new Guest
            {
                GuestID = (int)rd["GuestID"],
                FirstName = (string)rd["FirstName"],
                LastName = (string)rd["LastName"],
                PhoneNumber = (string)rd["PhoneNumber"],
                Email = rd["Email"] as string,
                IdType = rd["IdType"] as string,
                IdNumber = rd["IdNumber"] as string,
                Nationality = rd["Nationality"] as string,
                Address = rd["Address"] as string,
                CreatedAt = (DateTime)rd["CreatedAt"]
            });
        }
        return list;
    }


    public Guest? GetById(int id) =>
    Search(id.ToString()).FirstOrDefault(g => g.GuestID == id);


    private static void Bind(SqlCommand cmd, Guest g)
    {
        cmd.Parameters.AddWithValue("@fn", g.FirstName.Trim());
        cmd.Parameters.AddWithValue("@ln", g.LastName.Trim());
        cmd.Parameters.AddWithValue("@ph", g.PhoneNumber.Trim());
        cmd.Parameters.AddWithValue("@em", (object?)g.Email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@it", (object?)g.IdType ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@in", (object?)g.IdNumber ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@na", (object?)g.Nationality ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@ad", (object?)g.Address ?? DBNull.Value);
    }

}

