using Hotel_Booking.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel_Booking.Repository
{
    public interface IBookingRepository
    {
        int Create(Booking booking);
        List<Booking> Search(string text, string? status, DateTime? from, DateTime? to);
        void UpdateStatus(int bookingId, BookingStatus status);
        List<Booking> GetArrivals(DateTime date);
        List<Booking> GetDepartures(DateTime date);
        // void UpdateStatus(int bookingId, BookingStatus cancelled);
    }
}
