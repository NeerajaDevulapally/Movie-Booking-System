using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;
using System.Text.RegularExpressions;

namespace MovieBooking.UI
{
    internal class Validator
    {
        public static bool IsValidName(string Name)
        {
            return !string.IsNullOrWhiteSpace(Name);
        }
        public static bool IsValidAddress(string Address)
        {
            return !string.IsNullOrWhiteSpace(Address);
        }
        public static bool IsValidRole(string Role)
        {
            return !string.IsNullOrWhiteSpace(Role);
        }
        public static bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
        public static bool IsValidPhone(long phone)
        {
            string phonestr = phone.ToString();
            return Regex.IsMatch(phonestr, @"^[0-9]{10}$");
        }
        public static bool IsValidPassword(string password)
        {
            return password.Length >= 6;
        }
    }
}
