using Microsoft.Data.SqlClient;
using MovieBooking.DataAccessLayer;
using MovieBooking.Models;
using MovieBooking.Models.DTO;
using System;
using System.Data;

namespace MovieBooking.Repository
{
    internal class MovieService : IMovieService
    {
        private readonly MoviesDAL movies_dal;
        public MovieService()
        {
            movies_dal = new MoviesDAL();
        }
        public List<Movies> GetAllMovies()
        {
            DataSet ds = movies_dal.GetAllMovies();
            List<Movies> moviesList = new List<Movies>();
            if (ds != null && ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                foreach (DataRow row in dt.Rows)
                {
                    Movies movie = new Movies()
                    {
                        MovieId = Convert.ToInt32(row["MovieId"]),
                        Title= row["Title"].ToString(),
                        Language = row["Language"].ToString(),
                        Genre = row["Genre"].ToString(),
                        ReleaseDate = DateOnly.FromDateTime(Convert.ToDateTime((row["ReleaseDate"]))),
                        Director = row["Director"].ToString(),
                        Male_Lead = row["Male_Lead"].ToString(),
                        Female_Lead = row["Female_Lead"].ToString()
                    };

                    moviesList.Add(movie);
                }
            }
            return moviesList;
        }
        public bool AddMovie(Movies movie)
        {
            SqlParameter[] sqlParameters = new SqlParameter[7];
            sqlParameters[0] = new SqlParameter("@title", movie.Title);
            sqlParameters[1] = new SqlParameter("@language", movie.Language);
            sqlParameters[2] = new SqlParameter("@genre", movie.Genre);
            sqlParameters[3] = new SqlParameter("@releasedate", movie.ReleaseDate);
            sqlParameters[4] = new SqlParameter("@director", movie.Director);
            sqlParameters[5] = new SqlParameter("@male_lead", movie.Male_Lead);
            sqlParameters[6] = new SqlParameter("@female_lead", movie.Female_Lead);

            return movies_dal.AddMovie(sqlParameters);
            
        }

        public bool DeleteMovie(int id)
        {
            SqlParameter[] sqlParameters = new SqlParameter[1];
            sqlParameters[0] = new SqlParameter("@movieid", id);

            return movies_dal.DeleteMovie(sqlParameters);
        }
    }
}
