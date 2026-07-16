using MovieBooking.Models;
using MovieBooking.Models.DTO;
using MovieBooking.Repository;
using MovieBooking.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieBooking.BusinessLayer
{
    internal class BookingBO
    {
        private readonly IBookingService bookingservice;
        public BookingBO()
        {
            bookingservice = new BookingService();
        }
       
        public int BookMovie(Bookings booking)
        {
            int bookingId= bookingservice.BookMovie(booking);
            if (bookingId!=0)
            {
                Console.WriteLine("Booking was Created with ID:"+ bookingId);
            }
            return bookingId;
        }
        public List<Bookings> GetAllBookings()
        {
            return bookingservice.GetAllBookings();
        }
        public void DeleteBooking(int bookingid)
        {
            bool result = bookingservice.DeleteBooking(bookingid);
            if (result)
            {
                Console.WriteLine("Show booking successfully");
            }
        }
    }
}
