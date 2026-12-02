using Hotel_Booking.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel_Booking.Repository;

public interface IGuestRepository
{
    List<Guest> GetAll();
    List<Guest> Search(string text);

    int Add(Guest guest);
    void Update(Guest guest);
    void Delete(int guestId);
    bool PhoneExists(string phone, int? guestId = null);

}

