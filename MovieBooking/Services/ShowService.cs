using Microsoft.Data.SqlClient;
using MovieBooking.DataAccessLayer;
using MovieBooking.Models;
using MovieBooking.Models.DTO;
using MovieBooking.Repository;
using System;
using System.Data;

namespace MovieBooking.Services
{
    internal class ShowService: IShowService
    {
        private readonly ShowsDAL shows_dal;
        public ShowService()
        {
            shows_dal = new ShowsDAL();
        }
        public List<Shows> GetAllShows()
        {
            DataSet ds = shows_dal.GetAllShows();
            List<Shows> showList = new List<Shows>();
            if (ds != null && ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                foreach (DataRow row in dt.Rows)
                {
                    Shows show = new Shows()
                    {
                        ShowId = Convert.ToInt32(row["ShowId"]),
                        MovieId = Convert.ToInt32(row["MovieId"]),
                        TheaterId = Convert.ToInt32(row["TheaterId"]),
                        ScreenId = Convert.ToInt32(row["ScreenId"]),
                   
                        ShowDate = DateOnly.FromDateTime(Convert.ToDateTime((row["ShowDate"]))),
                        ShowTime =TimeOnly.FromTimeSpan((TimeSpan)row["ShowTime"]),
                        Price = Convert.ToDecimal(row["Price"])
                    };

                    showList.Add(show);
                }
            }
            return showList;
        }
        public List<Shows> GetShowsByScreenAndMovie(int screenId, int movieId)
        {
            SqlParameter[] sqlParameters = new SqlParameter[2];
            sqlParameters[0] = new SqlParameter("@ScreenId", screenId);
            sqlParameters[1] = new SqlParameter("@MovieId", movieId);

            DataSet ds = shows_dal.GetShowsByScreenAndMovie(sqlParameters);
            List<Shows> showList = new List<Shows>();
            if (ds != null && ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                foreach (DataRow row in dt.Rows)
                {
                    Shows show = new Shows()
                    {
                        ShowId = Convert.ToInt32(row["ShowId"]),
                        MovieId = Convert.ToInt32(row["MovieId"]),
                        TheaterId = Convert.ToInt32(row["TheaterId"]),
                        ScreenId = Convert.ToInt32(row["ScreenId"]),

                        ShowDate = DateOnly.FromDateTime(Convert.ToDateTime((row["ShowDate"]))),
                        ShowTime = TimeOnly.FromTimeSpan((TimeSpan)row["ShowTime"]),
                        Price = Convert.ToDecimal(row["Price"])
                    };

                    showList.Add(show);
                }
            }
            return showList;
        }
        public List<Shows> GetShowsByDate(DateOnly date)
        {
            SqlParameter[] sqlParameters = new SqlParameter[1];
            sqlParameters[0] = new SqlParameter("@ShowDate", date);

            DataSet ds = shows_dal.GetShowsByDate(sqlParameters);
            List<Shows> showList = new List<Shows>();
            if (ds != null && ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                foreach (DataRow row in dt.Rows)
                {
                    Shows show = new Shows()
                    {
                        ShowId = Convert.ToInt32(row["ShowId"]),
                        MovieId = Convert.ToInt32(row["MovieId"]),
                        TheaterId = Convert.ToInt32(row["TheaterId"]),
                        ScreenId = Convert.ToInt32(row["ScreenId"]),

                        ShowDate = DateOnly.FromDateTime(Convert.ToDateTime((row["ShowDate"]))),
                        ShowTime = TimeOnly.FromTimeSpan((TimeSpan)row["ShowTime"]),
                        Price = Convert.ToDecimal(row["Price"])
                    };

                    showList.Add(show);
                }
            }
            return showList;
        }
        public List<Shows> GetShowsByTheater(int theaterId)
        {
            SqlParameter[] sqlParameters = new SqlParameter[1];
            sqlParameters[0] = new SqlParameter("@TheaterId", theaterId);

            DataSet ds = shows_dal.GetShowsByTheater(sqlParameters);
            List<Shows> showList = new List<Shows>();
            if (ds != null && ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                foreach (DataRow row in dt.Rows)
                {
                    Shows show = new Shows()
                    {
                        ShowId = Convert.ToInt32(row["ShowId"]),
                        MovieId = Convert.ToInt32(row["MovieId"]),
                        TheaterId = Convert.ToInt32(row["TheaterId"]),
                        ScreenId = Convert.ToInt32(row["ScreenId"]),

                        ShowDate = DateOnly.FromDateTime(Convert.ToDateTime((row["ShowDate"]))),
                        ShowTime = TimeOnly.FromTimeSpan((TimeSpan)row["ShowTime"]),
                        Price = Convert.ToDecimal(row["Price"])
                    };

                    showList.Add(show);
                }
            }
            return showList;
        }
        public List<Shows> GetShowsByMovie(int movieid)
        {
            SqlParameter[] sqlParameters = new SqlParameter[1];
            sqlParameters[0] = new SqlParameter("@MovieId", movieid);

            DataSet ds = shows_dal.GetShowsByMovie(sqlParameters);
            List<Shows> showList = new List<Shows>();
            if (ds != null && ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                foreach (DataRow row in dt.Rows)
                {
                    Shows show = new Shows()
                    {
                        ShowId = Convert.ToInt32(row["ShowId"]),
                        MovieId = Convert.ToInt32(row["MovieId"]),
                        TheaterId = Convert.ToInt32(row["TheaterId"]),
                        ScreenId = Convert.ToInt32(row["ScreenId"]),

                        ShowDate = DateOnly.FromDateTime(Convert.ToDateTime((row["ShowDate"]))),
                        ShowTime = TimeOnly.FromTimeSpan((TimeSpan)row["ShowTime"]),
                        Price = Convert.ToDecimal(row["Price"])
                    };

                    showList.Add(show);
                }
            }
            return showList;
        }

        public bool AddShow(Shows show)
        {
            SqlParameter[] sqlParameters = new SqlParameter[6];
            sqlParameters[0] = new SqlParameter("@theaterid", show.TheaterId);
            sqlParameters[1] = new SqlParameter("@movieid", show.MovieId);
            sqlParameters[2] = new SqlParameter("@screenid", show.ScreenId);
            sqlParameters[3] = new SqlParameter("@showdate", show.ShowDate);
            sqlParameters[4] = new SqlParameter("@showtime", show.ShowTime);
            sqlParameters[5] = new SqlParameter("@price", show.Price);
            
            return shows_dal.AddShow(sqlParameters);

        }
        public bool DeleteShow(int id)
        {
            SqlParameter[] sqlParameters = new SqlParameter[1];
            sqlParameters[0] = new SqlParameter("@showid", id);

            return shows_dal.DeleteShow(sqlParameters);
        }
    }
}
