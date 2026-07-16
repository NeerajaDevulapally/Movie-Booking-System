using MovieBooking.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieBooking.Repository
{
    internal interface IScreenService
    {
        List<Screens> GetAllScreens();
        List<Screens> GetScreensByTheaterAndMovie(int theaterId, int movieId);
        List<Screens> GetScreensByTheater(int theaterId);
        bool AddScreen(Screens screen);
        bool DeleteScreen(int id);
    }
}
