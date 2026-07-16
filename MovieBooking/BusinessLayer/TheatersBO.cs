using MovieBooking.Models;
using MovieBooking.Models.DTO;
using MovieBooking.Repository;
using MovieBooking.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieBooking.BusinessLayer
{
    internal class TheatersBO
    {
        private readonly ITheaterService theaterservice;
        public TheatersBO()
        {
            theaterservice = new TheaterService();
        }
        public List<Theaters> GetTheatersByMovieId(int selectedMovieId)
        {
            MovieDTO movie_dto = new MovieDTO()
            {
                SelectedMovieId = selectedMovieId
            };
            return theaterservice.GetTheatersByMovieId(movie_dto);
        }
        public List<Theaters> GetAllTheaters()
        {
            return theaterservice.GetAllTheaters();
        }
        public void AddTheater(Theaters theater)
        {
            bool result = theaterservice.AddTheater(theater);
            if (result)
            {
                Console.WriteLine("New Theater Added Successfully");
            }
        }
        public void DeleteTheater(int id)
        {
            bool result = theaterservice.DeleteTheater(id);
            if (result)
            {
                Console.WriteLine("Theater Deleted Successfully");
            }
        }
    }
}
