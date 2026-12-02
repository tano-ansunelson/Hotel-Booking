using Hotel_Booking.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel_Booking.Services
{
    public static class Session
    {
        public static User? CurrentUser { get; set; }
        public static int? UserId => CurrentUser?.UserID;
    }
}
