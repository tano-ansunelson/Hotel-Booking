using Hotel_Booking.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel_Booking.Repository;

public interface IRoomRepository
{
    int Add(Room room);
    void Update(Room room);
    void Delete(int roomId);
    List<RoomType> GetRoomTypes();
    bool NumberExists(string roomNumber, int? excludeRoomId = null);


    List<Room> GetAll();
    List<Room> GetTodayBoard();   // rooms with their status for today
    List<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut, int adults, string? roomTypeName);
}

