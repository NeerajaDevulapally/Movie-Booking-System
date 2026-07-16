using System;
using System.Collections.Generic;
using System.Text;

namespace MovieBooking.Models
{
    internal class Screens
    {
        public int TheaterId { get; set; }
        public int ScreenId { get; set; }
        public string? ScreenName { get; set; }
        public int NoOfShows { get; set; }
        public string? ShowTimings { get; set; }
        public int Capacity { get; set; }

        public Screens(int theaterId, int screenId, string screenName, int noOfShows, string showTimings, int capacity)
        {
            TheaterId = theaterId;
            ScreenId = screenId;
            ScreenName = screenName;
            NoOfShows = noOfShows;
            ShowTimings = showTimings;
            Capacity = capacity;
        }
        public Screens() { }
        public override string ToString()
        {
            return $"{ScreenId,-5} {ScreenName,-15} {TheaterId,-10} {NoOfShows,-12} {ShowTimings,-25} {Capacity,-10}";
        }
    }
}
