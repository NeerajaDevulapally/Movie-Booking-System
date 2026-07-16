using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace MovieBooking.DataAccessLayer
{
    internal class BookingDAL
    {
        private SqlConnection _Sqlconnection;
        private string? _connectionstring;
        private SqlCommand? _Sqlcommand = null;
        public BookingDAL()
        {
            _connectionstring = "Data Source=WINDOWS-QA3UCGA; Initial Catalog=MovieBooking; Integrated Security=true;TrustServerCertificate=True";
            _Sqlconnection = new SqlConnection(_connectionstring);
        }
        public int MakeBooking(SqlParameter[] parameters)
        {
            int bookingId = 0;
            try
            {
                SqlCommand cmd = new SqlCommand("sp_AddBooking", _Sqlconnection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddRange(parameters);

                _Sqlconnection.Open();
                bookingId= Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                throw new Exception("Error making booking" + ex.Message);
            }
            finally
            {
                _Sqlconnection.Close();
            }
            return bookingId;
        }
        public DataSet GetAllBookings()
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionstring))
                {
                    using (SqlCommand command = new SqlCommand("sp_GetAllBookings", conn))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        SqlDataAdapter da = new SqlDataAdapter(command);
                        da.Fill(ds);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching bookings: " + ex.Message);
            }
            return ds;
        }
        public bool DeleteBooking(SqlParameter[] parameters)
        {
            bool status = false;
            try
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteBooking", _Sqlconnection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddRange(parameters);
                _Sqlconnection.Open();
                cmd.ExecuteNonQuery();
                status = true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting booking" + ex);
            }
            finally
            {
                _Sqlconnection.Close();
            }
            return status;
        }
    }

}
