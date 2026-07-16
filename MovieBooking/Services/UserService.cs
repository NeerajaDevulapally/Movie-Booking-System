using MovieBooking.Models;
using Microsoft.Data.SqlClient;
using MovieBooking.DataAccessLayer;
using MovieBooking.Models.DTO;

namespace MovieBooking.Repository
{
    internal class UserService : IUserService
    {
        UserDAL user_dal = new UserDAL();
        public bool UserRegister(Users user)
        {
            SqlParameter[] sqlParameters = new SqlParameter[7];
            sqlParameters[0] = new SqlParameter("@name", user.Name);
            sqlParameters[1] = new SqlParameter("@dateofbirth", user.Date_Of_Birth);
            sqlParameters[2] = new SqlParameter("@address", user.Address);
            sqlParameters[3] = new SqlParameter("@phoneNumber", user.PhoneNumber);
            sqlParameters[4] = new SqlParameter("@role", user.Role);
            sqlParameters[5] = new SqlParameter("@email", user.Email);
            sqlParameters[6] = new SqlParameter("@password", user.Password);

            return user_dal.AddUserDA(sqlParameters);
        }
        public Users UserLogin(LoginDTO login_dto)
        {
            SqlParameter[] sqlParameters = new SqlParameter[2];
            sqlParameters[0] = new SqlParameter("@email", login_dto.Email);
            sqlParameters[1] = new SqlParameter("@password", login_dto.Password);

            return user_dal.VerifyUser(sqlParameters);
        }
        public void DeleteUser(Users user)
        {

        }
    }
}
