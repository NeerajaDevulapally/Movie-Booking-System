using System;
using System.Collections.Generic;
using System.Text;

namespace MovieBooking.Models
{
    internal class Users
    {
        public int UserId { get; set; }
        public string? Name { get; set; }
        public DateOnly Date_Of_Birth { get; set; }
        public string? Address { get; set; }
        public long PhoneNumber { get; set; }
        public string? Role { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }

        public Users(string name, DateOnly date_Of_Birth, string address, long phoneNumber, string role, string email, string password)
        {
            Name = name;
            Date_Of_Birth = date_Of_Birth;
            Address = address;
            PhoneNumber = phoneNumber;
            Role = role;
            Email = email;
            Password = password;
        }
        public Users() { }
    }
}
