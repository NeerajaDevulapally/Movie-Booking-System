using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace MovieBooking.DataAccessLayer
{
    internal class TheatersDAL
    {
        private SqlConnection _Sqlconnection;
        private string? _connectionstring;
        private SqlCommand? _Sqlcommand = null;
        public TheatersDAL()
        {
            _connectionstring = "Data Source=WINDOWS-QA3UCGA; Initial Catalog=MovieBooking; Integrated Security=true;TrustServerCertificate=True";
            _Sqlconnection = new SqlConnection(_connectionstring);
        }
        public DataSet GetAllTheaters()
        {
            DataSet ds = new DataSet();
            try
            {
                _Sqlcommand = new SqlCommand("sp_GetAllTheaters", _Sqlconnection);
                _Sqlcommand.CommandType = CommandType.StoredProcedure;
                _Sqlconnection.Open();

                SqlDataAdapter adapter = new SqlDataAdapter();
                adapter.SelectCommand = _Sqlcommand;


                adapter.Fill(ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching theaters", ex);

            }
            finally
            {
                _Sqlconnection.Close();
            }
        }
        public DataSet GetTheatersByMovieId(SqlParameter[] parameters)
        {
            DataSet ds = new DataSet();

            try
            {
                _Sqlcommand = new SqlCommand("sp_GetTheatersByMovie", _Sqlconnection);
                _Sqlcommand.CommandType = CommandType.StoredProcedure;
                _Sqlcommand.Parameters.AddRange(parameters);
                _Sqlconnection.Open();

                SqlDataAdapter adapter = new SqlDataAdapter();
                adapter.SelectCommand = _Sqlcommand;


                adapter.Fill(ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching Theaters" + ex);
            }
            finally
            {
                _Sqlconnection.Close();
            }

        }
        public bool AddTheater(SqlParameter[] parameters)
        {
            bool status = false;
            try
            {
                SqlCommand cmd = new SqlCommand("sp_AddTheater", _Sqlconnection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddRange(parameters);

                _Sqlconnection.Open();
                cmd.ExecuteNonQuery();
                status = true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding Theaters" + ex);
            }
            finally
            {
                _Sqlconnection.Close();
            }
            return status;
        }

        public bool DeleteTheater(SqlParameter[] parameters)
        {
            bool status = false;
            try
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteTheater", _Sqlconnection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddRange(parameters);

                _Sqlconnection.Open();
                cmd.ExecuteNonQuery();
                status = true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting Theaters" + ex);
            }
            finally
            {
                _Sqlconnection.Close();
            }
            return status;
        }
    }
}

