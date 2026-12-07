using Hotel_Booking.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel_Booking.Repository
{
    public interface IPaymentRepository
    {

        int Add(Payment payment);
        List<Payment> GetAll();
        decimal CollectedBetween(DateTime from, DateTime toExclusive);
    }
}
