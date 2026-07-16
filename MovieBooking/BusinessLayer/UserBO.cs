using MovieBooking.Models;
using MovieBooking.Models.DTO;
using MovieBooking.Repository;
using MovieBooking.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MovieBooking.BusinessLayer
{
    internal class UserBO
    {
        IUserService userService = new UserService();
        public void Register(Users user)
        {
            bool result = userService.UserRegister(user);
            if (result)
            {
                Console.WriteLine("User Registered successfully");
            }
            UserUI.GetLoginDetails();
        }
        public void Login(string email, string password)
        {
            LoginDTO login_dto = new LoginDTO()
            {
                Email = email,
                Password=password
            };

            Users user = userService.UserLogin(login_dto);
            if (user!=null)
            {
                Console.WriteLine("User logged in successfully");
                MenuUI.Menu(user);
            }
            else
            {
                Console.WriteLine("user not found");
            }
        }
    }
}
