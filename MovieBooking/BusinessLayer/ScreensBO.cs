using System;
using System.Collections.Generic;
using System.Text;
using MovieBooking.Models;
using MovieBooking.Repository;
using MovieBooking.Services;

namespace MovieBooking.BusinessLayer
{
    internal class ScreensBO
    {
        private readonly IScreenService screenservice = new ScreenService();
        public List<Screens> GetAllScreens()
        {
            return screenservice.GetAllScreens(); ;
        }
        public List<Screens> GetScreensByTheaterAndMovie(int theaterId, int movieId)
        {
            return screenservice.GetScreensByTheaterAndMovie(theaterId, movieId);
        }
        public List<Screens> GetScreensByTheater(int theaterId)
        {
            return screenservice.GetScreensByTheater(theaterId);
        }
        public void AddScreen(Screens screen)
        {
            bool result = screenservice.AddScreen(screen);
            if (result)
            {
                Console.WriteLine("Screen added successfully");
            }
        }
        public void DeleteScreen(int id)
        {
            bool result = screenservice.DeleteScreen(id);
            if (result)
            {
                Console.WriteLine("Screen deleted successfully");
            }
        }
    }
}
