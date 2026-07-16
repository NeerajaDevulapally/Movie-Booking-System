using System;
using System.Collections.Generic;
using System.Text;

namespace MovieBooking.Models.DTO
{
    internal class LoginDTO
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
        //public LoginDTO(string email, string password)
        //{
        //    Email = email;
        //    Password = password;
        //}
    }
}
