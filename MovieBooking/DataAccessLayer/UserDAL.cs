using Microsoft.Data.SqlClient;
using MovieBooking.Models;
using Microsoft.Data.Sql;
using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

namespace MovieBooking.DataAccessLayer
{
    internal class UserDAL
    {
        private SqlConnection _Sqlconnection;
        private string? _connectionstring;
        private SqlCommand? _Sqlcommand=null;

        public UserDAL()
        {
            _connectionstring = "Data Source=WINDOWS-QA3UCGA; Initial Catalog=MovieBooking; Integrated Security=true;TrustServerCertificate=True";
            _Sqlconnection = new SqlConnection(_connectionstring);
        }
        public bool AddUserDA(SqlParameter[] parameters)
        { 
            bool status = false;
            try
            {
                _Sqlcommand = new SqlCommand("sp_RegisterUser", _Sqlconnection);
                _Sqlcommand.CommandType= CommandType.StoredProcedure;
                _Sqlcommand.Parameters.AddRange(parameters);
                _Sqlconnection.Open();
                _Sqlcommand.ExecuteNonQuery();
                
                status = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error!"+ex);
                status = false;
            }
            finally
            {
                _Sqlconnection.Close();
            }
            return status;
        }
        public Users VerifyUser(SqlParameter[] parameters)
        {
            try
            {
                _Sqlcommand = new SqlCommand("sp_LoginUser", _Sqlconnection);
                _Sqlcommand.CommandType = CommandType.StoredProcedure;
                _Sqlcommand.Parameters.AddRange(parameters);
                _Sqlconnection.Open();

                SqlDataReader reader = _Sqlcommand.ExecuteReader();
                if (reader.Read())
                {
                    return new Users
                    {
                        UserId = Convert.ToInt32(reader["userId"]),
                        Name = reader["Name"].ToString(),
                        Role = reader["Role"].ToString()
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error verifying user", ex);

            }
            finally
            {
                _Sqlconnection.Close();
            }
            return null;
        }
    }
}
