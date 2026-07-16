using Microsoft.Data.SqlClient;
using Microsoft.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;


namespace MovieBooking.DataAccessLayer
{
    internal class MoviesDAL
    {
        private SqlConnection _Sqlconnection;
        private string? _connectionstring;
        private SqlCommand? _Sqlcommand = null;
        public MoviesDAL()
        {
            _connectionstring = "Data Source=WINDOWS-QA3UCGA; Initial Catalog=MovieBooking; Integrated Security=true;TrustServerCertificate=True";
            _Sqlconnection = new SqlConnection(_connectionstring);
        }
        public DataSet GetAllMovies()
        {
            DataSet ds = new DataSet();
            try
            {
                _Sqlcommand = new SqlCommand("sp_GetMovies", _Sqlconnection);
                _Sqlcommand.CommandType = CommandType.StoredProcedure;
                _Sqlconnection.Open();

                SqlDataAdapter adapter = new SqlDataAdapter();
                adapter.SelectCommand = _Sqlcommand;

           
                adapter.Fill(ds);
                return ds;
            }
            catch (Exception ex)
            { 
                throw new Exception("Error fetching movies", ex);

            }
            finally
            {
                _Sqlconnection.Close();
            }
        }
   
        public bool AddMovie(SqlParameter[] parameters)
        {
            bool Status = false;
            try
            {
                SqlCommand cmd = new SqlCommand("sp_AddMovie", _Sqlconnection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddRange(parameters);
                
                _Sqlconnection.Open();
                cmd.ExecuteNonQuery();
                Status = true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding Movies" + ex);
            }
            finally
            {
                _Sqlconnection.Close();
            }
            return Status;
        }

        public bool DeleteMovie(SqlParameter[] parameters)
        {
            bool status = false;
            try
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteMovie", _Sqlconnection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddRange(parameters);

                _Sqlconnection.Open();
                cmd.ExecuteNonQuery();
                status = true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting Movies" + ex);
            }
            finally
            {
                _Sqlconnection.Close();
            }
            return status;
        }
    }
}
