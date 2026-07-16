using MovieBooking.Models;
using MovieBooking.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieBooking.BusinessLayer
{
    internal class MoviesBO
    {
        private readonly IMovieService movieservice = new MovieService();
        public List<Movies> GetAllMovies()
        {
            return movieservice.GetAllMovies();
        }
        public void AddMovie(Movies movie)
        {
            bool result=movieservice.AddMovie(movie);
            if (result)
            {
                Console.WriteLine("Movie added successfully");
            }   
        }

        public void DeleteMovie(int id)
        {
            bool result = movieservice.DeleteMovie(id);
            if (result)
            {
                Console.WriteLine("Movie deleted successfully");
            }
        }
    }
}
