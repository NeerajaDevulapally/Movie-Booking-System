using System;
using System.Collections.Generic;
using System.Text;
using MovieBooking.Models;

namespace MovieBooking.Repository
{
    internal interface IShowService
    {
        //List<Shows> GetShows(int movieid, int theaterid);
        List<Shows> GetAllShows();
        List<Shows> GetShowsByScreenAndMovie(int screenId, int movieId);
        List<Shows> GetShowsByMovie(int movieId);
        List<Shows> GetShowsByDate(DateOnly date);
        List<Shows> GetShowsByTheater(int theaterId);
        bool AddShow(Shows show);
        bool DeleteShow(int id);
    }
}
