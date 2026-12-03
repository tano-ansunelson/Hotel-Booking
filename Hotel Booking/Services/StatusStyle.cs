using Hotel_Booking.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel_Booking.Services;

public static class StatusStyle
{
    public static string Pretty(RoomStatus s) => s == RoomStatus.OutOfService ? "Out of service" : s.ToString();

    public static string Pretty(BookingStatus s) => s switch
    {
        BookingStatus.CheckedIn => "Checked In",
        BookingStatus.CheckedOut => "Checked Out",
        _ => s.ToString()

    };
    public static (Color Back, Color Fore) Booking(BookingStatus s) => s switch
    {
        BookingStatus.Confirmed => (Color.FromArgb(225, 236, 250), Color.FromArgb(30, 80, 140)),
        BookingStatus.Pending => (Color.FromArgb(252, 240, 214), Color.FromArgb(150, 100, 20)),
        BookingStatus.CheckedIn => (Color.FromArgb(225, 241, 232), Color.FromArgb(31, 112, 83)),
        BookingStatus.CheckedOut => (Color.FromArgb(236, 236, 236), Color.FromArgb(90, 100, 115)),
        _ => (Color.FromArgb(250, 226, 222), Color.FromArgb(184, 58, 50))   // Cancelled
    };

    public static (Color Back, Color Fore) Room(RoomStatus s) => s switch
    {
        RoomStatus.Available => (Color.FromArgb(220, 239, 229), Color.FromArgb(36, 107, 72)),
        RoomStatus.Occupied => (Color.FromArgb(250, 226, 222), Color.FromArgb(184, 58, 50)),
        RoomStatus.Reserved => (Color.FromArgb(252, 240, 214), Color.FromArgb(150, 100, 20)),
        RoomStatus.Cleaning => (Color.FromArgb(222, 234, 250), Color.FromArgb(45, 90, 150)),
        _ => (Color.FromArgb(230, 230, 230), Color.FromArgb(100, 110, 120))   // OutOfService
    };


    public static string Initials(string fullName)
    {
        var p = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return p.Length switch
        {
            0 => "?",
            1 => p[0][..1].ToUpper(),
            _ => (p[0][..1] + p[^1][..1]).ToUpper()
        };
    }



}


