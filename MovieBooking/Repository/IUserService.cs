using MovieBooking.Models;
using MovieBooking.Models.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieBooking.Repository
{
    internal interface IUserService
    {
        bool UserRegister(Users user);
        Users UserLogin(LoginDTO login_dto);
        void DeleteUser(Users user);
    }
}
