using Hotel_Booking.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Hotel_Booking.Data;
using Microsoft.Data.SqlClient;

namespace Hotel_Booking.Repository;

public class RoomRepository : IRoomRepository
{
    private const string Select = @"
    SELECT r.RoomID, r.RoomNumber, r.Floor, r.RoomTypeID, r.Status, r.Notes, r.Amenities,
           t.Name AS RoomTypeName, t.Description, t.PricePerNight, t.Capacity
    FROM dbo.Rooms r
    JOIN dbo.RoomTypes t ON t.RoomTypeID = r.RoomTypeID ";
    public List<Room> GetAll() => Read(Select + "ORDER BY r.RoomNumber", _ => { });



    public List<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut, int adults, string? roomTypeName)
    {
        string sql = Select +
             @"
                WHERE r.Status <> 'OutOfService'
                  AND t.Capacity >= @adults
                  AND (@type IS NULL OR t.Name = @type)
                  AND NOT EXISTS (
                      SELECT 1 FROM dbo.Bookings b
                      WHERE b.RoomID = r.RoomID
                        AND b.Status NOT IN ('Cancelled','CheckedOut')
                        AND @checkIn < b.CheckOutDate AND @checkOut > b.CheckInDate)
                ORDER BY r.RoomNumber";

        return Read(sql, cmd =>
        {
            cmd.Parameters.AddWithValue("@adults", adults);
            cmd.Parameters.AddWithValue("@type", (object?)roomTypeName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@checkIn", checkIn.Date);
            cmd.Parameters.AddWithValue("@checkOut", checkOut.Date);
        });
    }





    //private static List<Room> Read(string sql, Action<SqlCommand> bind)
    //{
    //    var list = new List<Room>();
    //    using var conn = Database.CreateConnection();
    //    using var cmd = new SqlCommand(sql, conn);

    //    bind(cmd);
    //    conn.Open();
    //    using var rd = cmd.ExecuteReader();
    //    while (rd.Read())
    //    {
    //        list.Add(new Room
    //        {
    //            RoomID = (int)rd["RoomID"],
    //            RoomNumber = (string)rd["RoomNumber"],
    //            Floor = (int)rd["Floor"],
    //            RoomTypeID = (int)rd["RoomTypeID"],
    //            Status = Enum.Parse<RoomStatus>((string)rd["Status"]),
    //            Notes = rd["Notes"] as string,
    //            RoomTypeName = (string)rd["RoomTypeName"],
    //            RoomTypeDescription = rd["Description"] as string,
    //            PricePerNight = (decimal)rd["PricePerNight"],
    //            Capacity = (int)rd["Capacity"]
    //        });
    //    }
    //    return list;
    //}

    public List<Room> GetTodayBoard() => Read(@"
    SELECT r.RoomID, r.RoomNumber, r.Floor, r.RoomTypeID, r.Notes, r.Amenities,
           t.Name AS RoomTypeName, t.Description, t.PricePerNight, t.Capacity,
           CASE
             WHEN r.Status IN ('Cleaning','OutOfService') THEN r.Status
             WHEN EXISTS (SELECT 1 FROM dbo.Bookings b WHERE b.RoomID = r.RoomID AND b.Status = 'CheckedIn'
                          AND @today >= b.CheckInDate AND @today < b.CheckOutDate) THEN 'Occupied'
             WHEN EXISTS (SELECT 1 FROM dbo.Bookings b WHERE b.RoomID = r.RoomID AND b.Status IN ('Pending','Confirmed')
                          AND @today >= b.CheckInDate AND @today < b.CheckOutDate) THEN 'Reserved'
             ELSE 'Available'
           END AS Status
    FROM dbo.Rooms r
    JOIN dbo.RoomTypes t ON t.RoomTypeID = r.RoomTypeID
    ORDER BY r.RoomNumber",
      cmd => cmd.Parameters.AddWithValue("@today", DateTime.Today));
    public int Add(Room room)
    {
        using var conn = Database.CreateConnection();
        using var cmd = new SqlCommand(@"
                INSERT INTO dbo.Rooms (RoomNumber, Floor, RoomTypeID, Status, Notes, Amenities)
                OUTPUT INSERTED.RoomID
                VALUES (@n, @f, @t, @s, @no, @am)", conn);
        Bind(cmd, room);
        conn.Open();
        return (int)cmd.ExecuteScalar();

    }

    public void Update(Room room)
    {
        using var conn = Database.CreateConnection();
        using var cmd = new SqlCommand(@"
                UPDATE dbo.Rooms SET RoomNumber=@n, Floor=@f, RoomTypeID=@t, Status=@s, Notes=@no, Amenities=@am
                WHERE RoomID=@id", conn);

        Bind(cmd, room);
        cmd.Parameters.AddWithValue("@id", room.RoomID);
        conn.Open();
        cmd.ExecuteNonQuery();


        // throw new NotImplementedException();
    }

    public void Delete(int roomId)
    {
        using var conn = Database.CreateConnection();
        using var cmd = new SqlCommand("DELETE FROM dbo.Rooms WHERE RoomID=@id", conn);
        cmd.Parameters.AddWithValue("@id", roomId);
        conn.Open();
        cmd.ExecuteNonQuery();   // SqlException 547 if the room has bookings




        // throw new NotImplementedException();
    }

    public List<RoomType> GetRoomTypes()
    {
        var list = new List<RoomType>();
        using var conn = Database.CreateConnection();
        using var cmd = new SqlCommand("SELECT * FROM dbo.RoomTypes ORDER BY PricePerNight", conn);
        conn.Open();
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            list.Add(new RoomType
            {
                RoomTypeID = (int)rd["RoomTypeID"],
                Name = (string)rd["Name"],
                Description = rd["Description"] as string,
                PricePerNight = (decimal)rd["PricePerNight"],
                Capacity = (int)rd["Capacity"]
            });
        }
        return list;
    }

    //throw new NotImplementedException();


    public bool NumberExists(string roomNumber, int? exceptRoomId = null)
    {
        using var conn = Database.CreateConnection();
        using var cmd = new SqlCommand(
            "SELECT COUNT(*) FROM dbo.Rooms WHERE RoomNumber=@n AND (@id IS NULL OR RoomID<>@id)", conn);
        cmd.Parameters.AddWithValue("@n", roomNumber.Trim());
        cmd.Parameters.AddWithValue("@id", (object?)exceptRoomId ?? DBNull.Value);
        conn.Open();
        return (int)cmd.ExecuteScalar()! > 0;

        //throw new NotImplementedException();
    }






    private static void Bind(SqlCommand cmd, Room r)
    {
        cmd.Parameters.AddWithValue("@n", r.RoomNumber.Trim());
        cmd.Parameters.AddWithValue("@f", r.Floor);
        cmd.Parameters.AddWithValue("@t", r.RoomTypeID);
        cmd.Parameters.AddWithValue("@s", r.Status.ToString());
        cmd.Parameters.AddWithValue("@no", (object?)r.Notes ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@am", (object?)r.Amenities ?? DBNull.Value);
    }

    private static List<Room> Read(string sql, Action<SqlCommand> bind)
    {
        var list = new List<Room>();
        using var conn = Database.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        bind(cmd);
        conn.Open();
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            list.Add(new Room
            {
                RoomID = (int)rd["RoomID"],
                RoomNumber = (string)rd["RoomNumber"],
                Floor = (int)rd["Floor"],
                RoomTypeID = (int)rd["RoomTypeID"],
                Status = Enum.Parse<RoomStatus>((string)rd["Status"]),
                Notes = rd["Notes"] as string,
                Amenities = rd["Amenities"] as string,
                RoomTypeName = (string)rd["RoomTypeName"],
                RoomTypeDescription = rd["Description"] as string,
                PricePerNight = (decimal)rd["PricePerNight"],
                Capacity = (int)rd["Capacity"]
            });
        }
        return list;
    }
}

