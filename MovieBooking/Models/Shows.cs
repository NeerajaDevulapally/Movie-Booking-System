using System;
using System.Collections.Generic;
using System.Text;

namespace MovieBooking.Models
{
    internal class Shows
    {
        public int ShowId { get; set; }
        public int MovieId { get; set; }
        public int TheaterId { get; set; }
        public int ScreenId { get; set; }
        public DateOnly ShowDate {  get; set;}
        public TimeOnly ShowTime { get; set; }
        public decimal Price { get; set; }

        public Shows(int showId, int movieId, int theaterId, int screenId, DateOnly showDate, TimeOnly showTime, decimal price)
        {
            ShowId = showId;
            MovieId = movieId;
            TheaterId = theaterId;
            ScreenId = screenId;
            ShowDate = showDate;
            ShowTime = showTime;
            Price = price;
        }
        public Shows() { }
        public override string ToString()
        {
            return $"{ShowId,-5} {MovieId,-8} {TheaterId,-10} {ScreenId,-10} {ShowDate,-12} {ShowTime,-10} {Price,-8}";
        }
    }
}
