using MovieBooking.BusinessLayer;
using MovieBooking.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieBooking.UI
{
    internal class MenuUI
    {
        public static void Menu(Users user)
        {
            BookingUI bookingUI = new BookingUI();
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("***********MENU************");

                if (user.Role == "user")
                {
                    Console.WriteLine("1. Display Available Movies\n2. Display Available Theaters for a Movie\n3. Display Avaliable Shows for a Movie");
                    Console.WriteLine("4. Display Available Shows By Date\n5. Display Available Shows for a Theater\n6. Book Movie\n7. Logout");
                    
                    int choice = Convert.ToInt32(Console.ReadLine());
                    switch (choice)
                    {
                        case 1:
                            bookingUI.DisplayMovies();
                            break;
                        case 2:
                            bookingUI.DisplayMovies();
                            Console.WriteLine("Select a Movie:");
                            int movieid = Convert.ToInt32(Console.ReadLine());
                            bookingUI.DisplayTheatersForMovie(movieid);
                            break;
                        case 3:
                            bookingUI.DisplayShowsForMovie();
                            break;
                        case 4:
                            Console.WriteLine("Enter a Date:");
                            DateOnly date = DateOnly.Parse(Console.ReadLine());
                            bookingUI.DisplayShowsByDate(date);
                            break;
                        case 5:
                            bookingUI.DisplayTheaters();
                            Console.WriteLine("Enter a Theater id:");
                            int theaterId = Convert.ToInt32(Console.ReadLine());
                            bookingUI.DisplayShowsForTheater(theaterId);
                            break;
                        case 6:
                            bookingUI.BookMovies(user);
                            break;
                        case 7:
                            exit = true;
                            break;
                        default:
                            Console.WriteLine("Invalid Choice");
                            break;
                    }
                }

                else if (user.Role == "theater owner")
                {
                    exit= !AdminUI.ShowMenu();
                }
            }
        }
    }
}
      
