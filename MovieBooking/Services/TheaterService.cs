using Microsoft.Data.SqlClient;
using MovieBooking.DataAccessLayer;
using MovieBooking.Models;
using MovieBooking.Models.DTO;
using MovieBooking.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace MovieBooking.Services
{
    internal class TheaterService : ITheaterService
    {
        private readonly TheatersDAL theaters_dal;
        public TheaterService()
        {
            theaters_dal = new TheatersDAL();
        }
        public List<Theaters> GetTheatersByMovieId(MovieDTO movie_dto)
        {
            SqlParameter[] sqlParameters = new SqlParameter[1];
            sqlParameters[0] = new SqlParameter("@movieid", movie_dto.SelectedMovieId);

            DataSet ds = theaters_dal.GetTheatersByMovieId(sqlParameters);
            List<Theaters> theaterList = new List<Theaters>();
            if (ds != null && ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                foreach (DataRow row in dt.Rows)
                {
                    Theaters theater = new Theaters()
                    {
                        TheaterId = Convert.ToInt32(row["TheaterId"]),
                        TheaterName = row["TheaterName"].ToString(),
                        Location = row["Location"].ToString(),
                        City = row["City"].ToString()

                    };

                    theaterList.Add(theater);
                }
            }
            return theaterList;
        }
        public List<Theaters> GetAllTheaters()
        {
            DataSet ds = theaters_dal.GetAllTheaters();
            List<Theaters> theaterList = new List<Theaters>();
            if (ds != null && ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                foreach (DataRow row in dt.Rows)
                {
                    Theaters theater = new Theaters()
                    {
                        TheaterId = Convert.ToInt32(row["TheaterId"]),
                        TheaterName = row["TheaterName"].ToString(),
                        Location = row["Location"].ToString(),
                        City = row["City"].ToString()

                    };

                    theaterList.Add(theater);
                }
            }
            return theaterList;
        }
        public bool AddTheater(Theaters theater)
        {
            SqlParameter[] sqlParameters = new SqlParameter[4];
            sqlParameters[0] = new SqlParameter("@theatername", theater.TheaterName);
            sqlParameters[1] = new SqlParameter("@location", theater.Location);
            sqlParameters[2] = new SqlParameter("@city", theater.City);
            sqlParameters[3] = new SqlParameter("@userid", theater.UserId);
            
            return theaters_dal.AddTheater(sqlParameters);
        }
        public bool DeleteTheater(int id)
        {
            SqlParameter[] sqlParameters = new SqlParameter[1];
            sqlParameters[0] = new SqlParameter("@theaterid", id);

            return theaters_dal.DeleteTheater(sqlParameters);
        }
    }
}
