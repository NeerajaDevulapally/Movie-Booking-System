using System;
using System.Collections.Generic;
using System.Text;

namespace MovieBooking.Models
{
    internal class Theaters
    {
        public int TheaterId { get; set; }
        public string? TheaterName { get; set; }
        public string? Location { get; set; }
        public string? City { get; set; }
        public int UserId { get; set; }

        public Theaters(int theaterId, string theaterName, string location, string city, int userId)
        {
            TheaterId = theaterId;
            TheaterName = theaterName;
            Location = location;
            City = city;
            UserId = userId;
        }
        public Theaters() { }
        public override string ToString()
        {
            return $"{TheaterId,-5} {TheaterName,-20} {Location,-15} {City,-15}";
        }
    }
}
