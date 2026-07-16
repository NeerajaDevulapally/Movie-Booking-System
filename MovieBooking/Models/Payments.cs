using System;
using System.Collections.Generic;
using System.Text;

namespace MovieBooking.Models
{
    internal class Payments
    {
        public int PaymentId { get; set; }
        public int BookingId { get; set; }
        public string? PaymentMethod { get; set; }
        public string? PaymentStatus { get; set; }
        public DateOnly PaymentDate { get; set; }

        public Payments(int paymentId, int bookingId, string paymentMethod, string paymentStatus, DateOnly paymentDate)
        {
            PaymentId = paymentId;
            BookingId = bookingId;
            PaymentMethod = paymentMethod;
            PaymentStatus = paymentStatus;
            PaymentDate = paymentDate;
        }
        public Payments() { }
        public override string ToString()
        {
            return $"{PaymentId,-5} {BookingId,-10} {PaymentMethod,-15} {PaymentStatus,-15} {PaymentDate,-12}";
        }
    }
}
