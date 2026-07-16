using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace MovieBooking.DataAccessLayer
{
    internal class ScreensDAL
    {
        private SqlConnection _Sqlconnection;
        private string? _connectionstring;
        private SqlCommand? _Sqlcommand = null;
        public ScreensDAL()
        {
            _connectionstring = "Data Source=WINDOWS-QA3UCGA; Initial Catalog=MovieBooking; Integrated Security=true;TrustServerCertificate=True";
            _Sqlconnection = new SqlConnection(_connectionstring);
        }
        public DataSet GetAllScreens()
        {
            DataSet ds = new DataSet();
            try
            {
                _Sqlcommand = new SqlCommand("sp_GetAllScreens", _Sqlconnection);
                _Sqlcommand.CommandType = CommandType.StoredProcedure;
                _Sqlconnection.Open();

                SqlDataAdapter adapter = new SqlDataAdapter();
                adapter.SelectCommand = _Sqlcommand;


                adapter.Fill(ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching screens"+ex.Message);

            }
            finally
            {
                _Sqlconnection.Close();
            }
        }
        public DataSet GetScreensByTheaterAndMovie(SqlParameter[] parameters)
        {
            DataSet ds = new DataSet();

            try
            {
                _Sqlcommand = new SqlCommand("sp_GetScreensByTheaterAndMovie", _Sqlconnection);
                _Sqlcommand.CommandType = CommandType.StoredProcedure;
                _Sqlconnection.Open();

                _Sqlcommand.Parameters.AddRange(parameters);
                SqlDataAdapter adapter = new SqlDataAdapter(_Sqlcommand);
                adapter.Fill(ds);
                   
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching screens: " + ex.Message);
            }
            finally
            {
                _Sqlconnection.Close();
            }

            return ds;
        }
        public DataSet GetScreensByTheater(SqlParameter[] parameters)
        {
            DataSet ds = new DataSet();

            try
            {
                _Sqlcommand = new SqlCommand("sp_GetScreensByTheater", _Sqlconnection);
                _Sqlcommand.CommandType = CommandType.StoredProcedure;
                _Sqlconnection.Open();

                _Sqlcommand.Parameters.AddRange(parameters);
                SqlDataAdapter adapter = new SqlDataAdapter(_Sqlcommand);
                adapter.Fill(ds);

            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching screens: " + ex.Message);
            }
            finally
            {
                _Sqlconnection.Close();
            }

            return ds;
        }
        public bool AddScreen(SqlParameter[] parameters)
        {
            bool status = false;
            try
            {
                SqlCommand cmd = new SqlCommand("sp_AddScreen", _Sqlconnection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddRange(parameters);

                _Sqlconnection.Open();
                cmd.ExecuteNonQuery();
                status = true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding screens" + ex.Message);
            }
            finally
            {
                _Sqlconnection.Close();
            }
            return status;
        }

        public bool DeleteScreen(SqlParameter[] parameters)
        {
            bool status = false;
            try
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteScreen", _Sqlconnection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddRange(parameters);

                _Sqlconnection.Open();
                cmd.ExecuteNonQuery();
                status = true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting screens" + ex.Message);
            }
            finally
            {
                _Sqlconnection.Close();
            }
            return status;
        }
    }
}
