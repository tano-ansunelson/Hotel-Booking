using Hotel_Booking.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel_Booking.Repository
{
    public interface IUserRepository
    {
        User? GetByUsername(string username);
        bool AnyUsers();
        int Add(User user);
    }
}
