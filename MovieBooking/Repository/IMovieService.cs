using System;
using System.Collections.Generic;
using System.Text;
using MovieBooking.Models;
using MovieBooking.Models.DTO;

namespace MovieBooking.Repository
{
    internal interface IMovieService
    {
        List<Movies> GetAllMovies();
        bool AddMovie(Movies movie);
        bool DeleteMovie(int id);
    }
}
