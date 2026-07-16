using MovieBooking.Models;
using MovieBooking.BusinessLayer;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieBooking.UI
{
    internal class UserUI
    {
        public static void GetUserDetails()
        {
            UserBO userbo = new UserBO();

            Console.WriteLine("***********Registration**************");
            Console.WriteLine("Enter user details for Registration");
            string? name;
            do
            {
                Console.Write("Enter your Name:");
                name = Console.ReadLine();
                if (!Validator.IsValidName(name))
                    Console.WriteLine("Name cannot be null|empty");
            } while (!Validator.IsValidName(name));

            DateOnly dob;
            while (true)
            {
                Console.Write("Enter your Date Of Birth (yyyy-mm-dd): ");
                if (DateOnly.TryParse(Console.ReadLine(), out dob))
                    break;
                else
                    Console.WriteLine("Invalid DOB format");
            }
            string? address;
            do
            {
                Console.Write("Enter your Address: ");
                address = Console.ReadLine();

                if (!Validator.IsValidAddress(address))
                    Console.WriteLine("Address cannot be empty");
            } while (!Validator.IsValidAddress(address));

            long phoneNumber;
            while (true)
            {
                Console.Write("Enter your Phone Number: ");
                if (long.TryParse(Console.ReadLine(), out phoneNumber))
                {
                    if (Validator.IsValidPhone(phoneNumber))
                        break;
                    else
                        Console.WriteLine("Phone must be 10 digits");
                }
                else
                {
                    Console.WriteLine("Enter numeric value only");
                }
            }

            string? role;
            do
            {
                Console.Write("Enter your Role: ");
                role = Console.ReadLine();

                if (!Validator.IsValidRole(role))
                {
                    // || !(role.Equals("User", StringComparison.OrdinalIgnoreCase) ||
                    //  role.Equals("Admin", StringComparison.OrdinalIgnoreCase)))

                    Console.WriteLine("Role cannot be null | empty");
                    role = null;
                }
            } while (string.IsNullOrWhiteSpace(role));

            string? email;
            do
            {
                Console.Write("Enter your Email Id: ");
                email = Console.ReadLine();

                if (!Validator.IsValidEmail(email))
                    Console.WriteLine("Invalid email format");

            } while (!Validator.IsValidEmail(email));

            string? password;
            do
            {
                Console.Write("Enter your Password: ");
                password = Console.ReadLine();

                if (!Validator.IsValidPassword(password))
                    Console.WriteLine("Password must be at least 6 characters");

            } while (!Validator.IsValidPassword(password));
            
            Users user = new Users(name, dob, address, phoneNumber, role, email, password);
   
            userbo.Register(user);
        }
        public static void GetLoginDetails()
        {
            UserBO userbo = new UserBO();

            Console.WriteLine("***********Login***********");
            string? email;
            do
            {
                Console.Write("Enter your Email Id for Login: ");
                email = Console.ReadLine();

                if (!Validator.IsValidEmail(email))
                    Console.WriteLine("Invalid email format");

            } while (!Validator.IsValidEmail(email));

            Console.Write("Enter your Password: ");
            string? password = Console.ReadLine();

            userbo.Login(email, password);
        }
    }
}
