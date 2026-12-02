using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel_Booking.Services
{
    public static class Money
    {
        public static string Format(decimal amount) => $"GHS {amount:N2}";
    }
}
