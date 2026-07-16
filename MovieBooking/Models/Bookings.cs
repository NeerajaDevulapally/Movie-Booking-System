using System;
using System.Collections.Generic;
using System.Text;

namespace MovieBooking.Models
{
    internal class Bookings
    {
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public int ShowId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateOnly BookingDate { get; set; }
        public int NoOfSeats { get; set; }

        public Bookings(int bookingId, int userId, int showId, decimal totalAmount, DateOnly bookingDate, int noOfSeats)
        {
            BookingId = bookingId;
            UserId = userId;
            ShowId = showId;
            TotalAmount = totalAmount;
            BookingDate = bookingDate;
            NoOfSeats = noOfSeats;
        }
        public Bookings() { }
        public override string ToString()
        {
            return $"{BookingId,-5} {UserId,-8} {ShowId,-8} {TotalAmount,-12} {BookingDate,-12} {NoOfSeats,-10}";
        }
    }
}
