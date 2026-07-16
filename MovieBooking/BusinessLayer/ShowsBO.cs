using System;
using System.Collections.Generic;
using System.Text;
using MovieBooking.Models;
using MovieBooking.Repository;
using MovieBooking.Services;

namespace MovieBooking.BusinessLayer
{
    internal class ShowsBO
    {
        private readonly IShowService showservice = new ShowService();
        public List<Shows> GetAllShows()
        {
            return showservice.GetAllShows();
        }
        public List<Shows> GetShowsByScreenAndMovie(int screenId, int movieId)
        {
            return showservice.GetShowsByScreenAndMovie(screenId, movieId);
        }
        public List<Shows> GetShowsByMovie(int movieId)
        {
            return showservice.GetShowsByMovie(movieId);
        }
        public List<Shows> GetShowsByDate(DateOnly date)
        {
            return showservice.GetShowsByDate(date);
        }
        public List<Shows> GetShowsByTheater(int theaterid)
        {
            return showservice.GetShowsByTheater(theaterid);
        }
        public void AddShow(Shows show)
        {
            bool result = showservice.AddShow(show);
            if (result)
            {
                Console.WriteLine("Show added successfully");
            }
        }
        public void DeleteShow(int id)
        {
            bool result = showservice.DeleteShow(id);
            if (result)
            {
                Console.WriteLine("Show deleted successfully");
            }
        }
    }
}
