using MovieBooking.Models;
using MovieBooking.BusinessLayer;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieBooking.UI
{
    public static class AdminUI
    {
        private static BookingUI bookingUI = new BookingUI();
        private static MoviesBO _movieBO = new MoviesBO();
        private static TheatersBO _theaterBO = new TheatersBO();
        private static ScreensBO _screenBO = new ScreensBO();
        private static ShowsBO _showBO = new ShowsBO();
        private static BookingBO _bookingBO = new BookingBO();
        private static PaymentBO _paymentBO = new PaymentBO();
        public static bool ShowMenu()
        {
            while (true)
            {
                Console.WriteLine("\n===== ADMIN MENU =====");
                Console.WriteLine("1. Display Movies\n2. Add Movie\n3. Delete Movie");
                Console.WriteLine("4. Display Theaters\n5. Add Theater\n6. Delete Theater");
                Console.WriteLine("7. Display Screens\n8. Add Screen\n9. Delete Screen");
                Console.WriteLine("10. Display Shows\n11. Add Show\n12. Delete Show");
                Console.WriteLine("13. Display Bookings\n14. Delete Booking");
                Console.WriteLine("15. Display Payments\n16. Delete Payment");
                Console.WriteLine("17. Logout");

                Console.Write("Enter choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1: DisplayMovies(); break;
                    case 2: AddMovie(); break;
                    case 3: DeleteMovie(); break;
                    case 4: DisplayTheaters(); break;
                    case 5: AddTheater(); break;
                    case 6: DeleteTheater(); break;
                    case 7: DisplayScreens(); break;
                    case 8: AddScreen(); break;
                    case 9: DeleteScreen(); break;
                    case 10: DisplayShows(); break;
                    case 11: AddShow(); break;
                    case 12: DeleteShow(); break;
                    case 13: DisplayBookings(); break;
                    case 14: DeleteBooking(); break;
                    case 15: DisplayPayments(); break;
                    case 16: DeletePayment(); break;
                    case 17: Console.WriteLine("Logged out");
                        return false;
                    default: Console.WriteLine("Invalid choice"); break;
                }
            }
        }
        public static void AddMovie()
        {
            Movies movie = new Movies();

            Console.Write("Title: ");
            movie.Title = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(movie.Title))
            {
                Console.WriteLine("Title is required");
                return;
            }
            Console.Write("Language: ");
            movie.Language = Console.ReadLine();
            Console.Write("Genre: ");
            movie.Genre = Console.ReadLine();
            Console.Write("Release Date (yyyy-mm-dd): ");
            if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly date))
            {
                Console.WriteLine("Invalid date");
                return;
            }
            movie.ReleaseDate = date;

            Console.Write("Director: ");
            movie.Director = Console.ReadLine();
            Console.Write("Male Lead: ");
            movie.Male_Lead = Console.ReadLine();
            Console.Write("Female Lead: ");
            movie.Female_Lead = Console.ReadLine();

            _movieBO.AddMovie(movie);
        }
        public static void DeleteMovie()
        {
            DisplayMovies();
            Console.Write("Enter Movie ID From Above To Be Deleted: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID");
                return;
            }
            _movieBO.DeleteMovie(id);
        }
        private static void DisplayMovies()
        {
            List<Movies> movies = _movieBO.GetAllMovies();
            bookingUI.DisplayFormatMovies(movies);
        }
        private static void AddTheater()
        {
            Theaters theater = new Theaters();
            Console.Write("Theater Name: ");
            theater.TheaterName = Console.ReadLine();
            Console.Write("Location: ");
            theater.Location = Console.ReadLine();
            Console.Write("City: ");
            theater.City = Console.ReadLine();
            Console.Write("Your Userid: ");
            theater.UserId = Convert.ToInt32(Console.ReadLine());

            _theaterBO.AddTheater(theater);
        }
        private static void DeleteTheater()
        {
            DisplayTheaters();
            Console.Write("Enter Theater ID From Above Theaters To Be Deleted: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID");
            }
            
            _theaterBO.DeleteTheater(id);
        }
        private static void DisplayTheaters()
        {
            List<Theaters> theaters = _theaterBO.GetAllTheaters();
            bookingUI.DisplayFormatTheaters(theaters);
        }
        private static void AddScreen()
        {
            DisplayTheaters();
            Screens screen = new Screens();
            Console.Write("For Which Theater From Above to add Screen(Theater ID): ");
            screen.TheaterId = Convert.ToInt32(Console.ReadLine());
            Console.Write("Screen Name: ");
            screen.ScreenName = Console.ReadLine();
            Console.Write("Number Of Shows: ");
            screen.NoOfShows = Convert.ToInt32(Console.ReadLine());
            Console.Write("Show Timings: ");
            screen.ShowTimings = Console.ReadLine();
            Console.Write("Capacity of the screen: ");
            screen.Capacity = Convert.ToInt32(Console.ReadLine());

            _screenBO.AddScreen(screen);
        }
        private static void DeleteScreen()
        {
            DisplayScreens();
            
            Console.Write("Enter Screen ID From Above Screens To Be Deleted: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID");
            }

            _screenBO.DeleteScreen(id);
        }
        private static void DisplayScreens()
        {
            List<Screens> screens = _screenBO.GetAllScreens();
            bookingUI.DisplayFormatScreens(screens);
        }
        private static void AddShow()
        {
            Shows show = new Shows();
            Console.Write("For Which Movie Below to Add Show(Movie ID): ");
            DisplayMovies();
            int movieId = Convert.ToInt32(Console.ReadLine());
            show.MovieId = movieId;

            Console.Write("For Which Theater Below to Add Show(Theater ID): ");
            List<Theaters> theaters= _theaterBO.GetTheatersByMovieId(movieId);
            bookingUI.DisplayFormatTheaters(theaters);
            int theaterId = Convert.ToInt32(Console.ReadLine());
            show.TheaterId = theaterId;
            Console.Write("For Which Screen Below to Add Show(Screen ID): ");
            List<Screens> screens = _screenBO.GetScreensByTheater(theaterId);
      
            bookingUI.DisplayFormatScreens(screens);
            show.ScreenId = Convert.ToInt32(Console.ReadLine());
            Console.Write("Show Date: ");
            show.ShowDate = DateOnly.Parse(Console.ReadLine());
            Console.Write("Show Time: ");
            show.ShowTime = TimeOnly.Parse(Console.ReadLine());
            Console.Write("Price of Ticket: ");
            show.Price = decimal.Parse(Console.ReadLine());
            
            _showBO.AddShow(show);
        }
        private static void DeleteShow()
        {
            DisplayShows();
            Console.Write("Enter Show ID From Above Shows To Be Deleted: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID");
            }
            _showBO.DeleteShow(id);
        }
        private static void DisplayShows()
        {
            List<Shows> shows = _showBO.GetAllShows();
            bookingUI.DisplayFormatShows(shows);
        }
        private static void DisplayBookings()
        {
            List<Bookings> bookings = _bookingBO.GetAllBookings();
            bookingUI.DisplayFormatBookings(bookings);
        }
        private static void DeleteBooking()
        {
            DisplayBookings();
            Console.Write("Enter Booking ID From Above Bookings To Be Deleted: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID");
            }
            _bookingBO.DeleteBooking(id);
        }
        private static void DisplayPayments()
        {
            List<Payments> payments = _paymentBO.GetAllPayments();
            bookingUI.DisplayFormatPayments(payments);
        }
        private static void DeletePayment()
        {
            DisplayPayments();
            Console.Write("Enter Payment ID From Above Payments To Be Deleted: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID");
            }
            _paymentBO.DeletePayment(id);
        }
    }
}
