using MovieBooking.Models;
using MovieBooking.Models.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieBooking.Repository
{
    internal interface ITheaterService
    {
        List<Theaters> GetTheatersByMovieId(MovieDTO movie_dto);
        List<Theaters> GetAllTheaters();
        bool AddTheater(Theaters theater);
        bool DeleteTheater(int id);
    }
}
