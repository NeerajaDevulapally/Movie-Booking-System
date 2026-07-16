using MovieBooking.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieBooking.Repository
{
    internal interface IBookingService
    {
        int BookMovie(Bookings booking);
        List<Bookings> GetAllBookings();
        bool DeleteBooking(int bookingid);
    }
}
