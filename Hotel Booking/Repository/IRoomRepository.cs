using Hotel_Booking.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel_Booking.Repository;

public interface IRoomRepository
{


    List<Room> GetAll();
    List<Room> GetTodayBoard();   // rooms with their status for today
    List<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut, int adults, string? roomTypeName);
}

