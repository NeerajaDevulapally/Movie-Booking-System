using Microsoft.Data.SqlClient;
using MovieBooking.Models;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace MovieBooking.DataAccessLayer
{
    internal class ShowsDAL
    {
        private SqlConnection _Sqlconnection;
        private string? _connectionstring;
        private SqlCommand? _Sqlcommand = null;
        public ShowsDAL()
        {
            _connectionstring = "Data Source=WINDOWS-QA3UCGA; Initial Catalog=MovieBooking; Integrated Security=true;TrustServerCertificate=True";
            _Sqlconnection = new SqlConnection(_connectionstring);
        }
        public DataSet GetShowsByScreenAndMovie(SqlParameter[] parameters)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionstring))
                {
                    using (SqlCommand command = new SqlCommand("sp_GetShowsByScreenAndMovie", conn))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddRange(parameters);

                        SqlDataAdapter da = new SqlDataAdapter(command);
                        da.Fill(ds);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching shows: " + ex.Message);
            }
            return ds;
        }
        public DataSet GetShowsByMovie(SqlParameter[] parameters)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionstring))
                {
                    using (SqlCommand command = new SqlCommand("sp_GetAvailableShowsByMovie", conn))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddRange(parameters);

                        SqlDataAdapter da = new SqlDataAdapter(command);
                        da.Fill(ds);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching shows: " + ex.Message);
            }
            return ds;
        }
        public DataSet GetShowsByDate(SqlParameter[] parameters)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionstring))
                {
                    using (SqlCommand command = new SqlCommand("sp_GetShowsByDate", conn))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddRange(parameters);

                        SqlDataAdapter da = new SqlDataAdapter(command);
                        da.Fill(ds);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching shows: " + ex.Message);
            }
            return ds;
        }
        public DataSet GetShowsByTheater(SqlParameter[] parameters)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionstring))
                {
                    using (SqlCommand command = new SqlCommand("sp_GetAvailableShowsByTheater", conn))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddRange(parameters);

                        SqlDataAdapter da = new SqlDataAdapter(command);
                        da.Fill(ds);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching shows: " + ex.Message);
            }
            return ds;
        }
        // Get All Shows
        public DataSet GetAllShows()
        {
            DataSet ds = new DataSet();
            try
            {
                _Sqlcommand = new SqlCommand("sp_GetAllShows", _Sqlconnection);
                _Sqlcommand.CommandType = CommandType.StoredProcedure;
                _Sqlconnection.Open();

                SqlDataAdapter adapter = new SqlDataAdapter();
                adapter.SelectCommand = _Sqlcommand;


                adapter.Fill(ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching shows", ex);

            }
            finally
            {
                _Sqlconnection.Close();
            }
        }
        public bool AddShow(SqlParameter[] parameters)
        {
            bool status = false;
            try
            {
                SqlCommand cmd = new SqlCommand("sp_AddShow", _Sqlconnection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddRange(parameters);

                _Sqlconnection.Open();
                cmd.ExecuteNonQuery();
                status = true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding shows" + ex);
            }
            finally
            {
                _Sqlconnection.Close();
            }
            return status;
        }

        public bool DeleteShow(SqlParameter[] parameters)
        {
            bool status = false;
            try
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteShow", _Sqlconnection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddRange(parameters);

                _Sqlconnection.Open();
                cmd.ExecuteNonQuery();
                status = true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting shows" + ex);
            }
            finally
            {
                _Sqlconnection.Close();
            }
            return status;
        }
        // Get Shows of movies ID
    }
}
