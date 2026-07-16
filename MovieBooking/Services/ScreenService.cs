using Microsoft.Data.SqlClient;
using MovieBooking.DataAccessLayer;
using MovieBooking.Models;
using MovieBooking.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace MovieBooking.Services
{
    internal class ScreenService: IScreenService
    {
        private readonly ScreensDAL screens_dal;
        public ScreenService()
        {
            screens_dal = new ScreensDAL();
        }
        public List<Screens> GetAllScreens()
        {
            DataSet ds = screens_dal.GetAllScreens();
            List<Screens> screensList = new List<Screens>();
            if (ds != null && ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                foreach (DataRow row in dt.Rows)
                {
                    Screens screen = new Screens()
                    {
                        TheaterId = Convert.ToInt32(row["TheaterId"]),
                        ScreenId = Convert.ToInt32(row["ScreenId"]),
                        ScreenName = row["ScreenName"].ToString(),
                        NoOfShows = Convert.ToInt32(row["NumberOfShows"]),
                        ShowTimings = row["ShowTimings"].ToString(),
                        Capacity = Convert.ToInt32(row["Capacity"])
                    };

                    screensList.Add(screen);
                }
            }
            return screensList;
        }
        public List<Screens> GetScreensByTheaterAndMovie(int theaterId, int movieId)
        {
            SqlParameter[] sqlParameters = new SqlParameter[2];
            sqlParameters[0] = new SqlParameter("@TheaterId", theaterId);
            sqlParameters[1] = new SqlParameter("@MovieId", movieId);

            DataSet ds = screens_dal.GetScreensByTheaterAndMovie(sqlParameters);
            List<Screens> screensList = new List<Screens>();
            if (ds != null && ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                foreach (DataRow row in dt.Rows)
                {
                    Screens screen = new Screens()
                    {
                        ScreenId = Convert.ToInt32(row["ScreenId"]),
                        ScreenName = row["ScreenName"].ToString(),
                        NoOfShows = Convert.ToInt32(row["NumberOfShows"]),
                        ShowTimings = row["ShowTimings"].ToString(),
                        Capacity = Convert.ToInt32(row["Capacity"])
                    };

                    screensList.Add(screen);
                }
            }
            return screensList;
        }
        public List<Screens> GetScreensByTheater(int theaterId)
        {
            SqlParameter[] sqlParameters = new SqlParameter[1];
            sqlParameters[0] = new SqlParameter("@TheaterId", theaterId);
         
            DataSet ds = screens_dal.GetScreensByTheater(sqlParameters);
            List<Screens> screensList = new List<Screens>();
            if (ds != null && ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                foreach (DataRow row in dt.Rows)
                {
                    Screens screen = new Screens()
                    {
                        ScreenId = Convert.ToInt32(row["ScreenId"]),
                        ScreenName = row["ScreenName"].ToString(),
                        NoOfShows = Convert.ToInt32(row["NumberOfShows"]),
                        ShowTimings = row["ShowTimings"].ToString(),
                        Capacity = Convert.ToInt32(row["Capacity"])
                    };

                    screensList.Add(screen);
                }
            }
            return screensList;
        }
        public bool AddScreen(Screens screen)
        {
            SqlParameter[] sqlParameters = new SqlParameter[5];
            sqlParameters[0] = new SqlParameter("@theaterid", screen.TheaterId);
            sqlParameters[1] = new SqlParameter("@screenname", screen.ScreenName);
            sqlParameters[2] = new SqlParameter("@noofshows", screen.NoOfShows);
            sqlParameters[3] = new SqlParameter("@showtimings", screen.ShowTimings);
            sqlParameters[4] = new SqlParameter("@capacity", screen.Capacity);
            
            return screens_dal.AddScreen(sqlParameters);

        }

        public bool DeleteScreen(int screenid)
        {
            SqlParameter[] sqlParameters = new SqlParameter[1];
            sqlParameters[0] = new SqlParameter("@screenid", screenid);

            return screens_dal.DeleteScreen(sqlParameters);
        }
    }
}
