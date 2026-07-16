using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace MovieBooking.DataAccessLayer
{
    internal class PaymentsDAL
    {
        private SqlConnection _Sqlconnection;
        private string? _connectionstring;
        private SqlCommand _Sqlcommand;
        public PaymentsDAL()
        {
            _connectionstring = "Data Source=WINDOWS-QA3UCGA; Initial Catalog=MovieBooking; Integrated Security=true;TrustServerCertificate=True";
            _Sqlconnection = new SqlConnection(_connectionstring);
        }
        public bool AddPayment(SqlParameter[] parameters)
        {
            bool status = false;
            try
            {
                SqlCommand cmd = new SqlCommand("sp_AddPayment", _Sqlconnection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddRange(parameters);

                _Sqlconnection.Open();
                cmd.ExecuteNonQuery();
                status = true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error making payments" + ex.Message);
            }
            finally
            {
                _Sqlconnection.Close();
            }
            return status;
        }
        public DataSet GetAllPayments()
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionstring))
                {
                    using (SqlCommand command = new SqlCommand("sp_GetAllPayments", conn))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        SqlDataAdapter da = new SqlDataAdapter(command);
                        da.Fill(ds);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching payments: " + ex.Message);
            }
            return ds;
        }
        public bool DeletePayment(SqlParameter[] parameters)
        {
            bool status = false;
            try
            {
                SqlCommand cmd = new SqlCommand("sp_DeletePayment", _Sqlconnection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddRange(parameters);
                _Sqlconnection.Open();
                cmd.ExecuteNonQuery();
                status = true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting payment" + ex);
            }
            finally
            {
                _Sqlconnection.Close();
            }
            return status;
        }
    }
}
