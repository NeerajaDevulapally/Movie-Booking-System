using MovieBooking.BusinessLayer;
using MovieBooking.Models;
using MovieBooking.Models.DTO;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace MovieBooking.UI
{
    internal class BookingUI
    {
        MoviesBO moviesbo = new MoviesBO();
        TheatersBO theatersbo = new TheatersBO();
        ScreensBO screenbo = new ScreensBO();
        ShowsBO showbo = new ShowsBO();
        BookingBO bookingbo = new BookingBO();
        PaymentBO paymentbo = new PaymentBO();
        public void BookMovies(Users user)
        {
            DisplayMovies();
            Console.WriteLine("\nSelect a Movie from above listed Movies");
            int SelectedMovieId = Convert.ToInt32(Console.ReadLine());
            DisplayTheatersForMovie(SelectedMovieId);
           
            Console.WriteLine("\nSelect a Theater from above listed Theaters");
            int SelectedTheaterId = Convert.ToInt32(Console.ReadLine());

            List<Screens> screens = screenbo.GetScreensByTheaterAndMovie(SelectedTheaterId, SelectedMovieId);
            DisplayFormatScreens(screens);
            Console.WriteLine("\nSelect a Screen from above listed Screens");
            int selectedscreenid = Convert.ToInt32(Console.ReadLine());

            List<Shows> shows = showbo.GetShowsByScreenAndMovie(selectedscreenid, SelectedMovieId);
            DisplayFormatShows(shows);
            Console.WriteLine("\n Select a Show from above listed Shows");
            int selectedshowid = Convert.ToInt32(Console.ReadLine());

            var selectedShow = shows.FirstOrDefault(s => s.ShowId == selectedshowid);
            if(selectedShow == null)
            {
                Console.WriteLine("Invalid Show Selection");
                return;
            }
            decimal price = selectedShow.Price;
            Console.WriteLine("Enter Number Of Tickets to want to Book");
            int noofseats = Convert.ToInt32(Console.ReadLine());

            decimal total_amount = noofseats * price;
            Console.WriteLine("Your Total Amount is:"+ total_amount);

            Console.WriteLine("Enter a Payment Method for Booking from below options:\n1. Upi\n2. Credit Card");
            string paymentmethod = Console.ReadLine();
            Bookings booking = new Bookings()
            {
                UserId= user.UserId,
                ShowId = selectedshowid,
                TotalAmount = total_amount,
                BookingDate = DateOnly.FromDateTime(DateTime.Now),
                NoOfSeats = noofseats
            };
            int bookingId = bookingbo.BookMovie(booking);

            Payments payment = new Payments()
            {
                BookingId = bookingId,
                PaymentMethod= paymentmethod,
                PaymentStatus = "Completed",
                PaymentDate= DateOnly.FromDateTime(DateTime.Now)
            };
            bool result = paymentbo.MakePayment(payment);
            if (result)
            {
                Console.WriteLine("Payment was Successfull");
                Console.WriteLine("Press any key to return to menu.....");
                Console.ReadKey();

                return;
            }
        }
        public void DisplayMovies()
        {
            List<Movies> movies = moviesbo.GetAllMovies();
            DisplayFormatMovies(movies);
        }
        public void DisplayTheaters()
        {
            List<Theaters> theaters = theatersbo.GetAllTheaters();
            DisplayFormatTheaters(theaters);
        }
        public void DisplayTheatersForMovie(int movieid)
        {
            List<Theaters> theaters = theatersbo.GetTheatersByMovieId(movieid);
            DisplayFormatTheaters(theaters);
        }
        public void DisplayShowsForMovie()
        {
            DisplayMovies();
            Console.WriteLine("Select a Movie:");
            int movieId = Convert.ToInt32(Console.ReadLine());
            List<Shows> shows = showbo.GetShowsByMovie(movieId);
            DisplayFormatShows(shows);
        }
        public void DisplayShowsByDate(DateOnly date)
        {
            List<Shows> shows = showbo.GetShowsByDate(date);
            DisplayFormatShows(shows);
        }
        public void DisplayShowsForTheater(int theaterId)
        {
            List<Shows> shows = showbo.GetShowsByTheater(theaterId);
            DisplayFormatShows(shows);
        }
        public void DisplayFormatMovies(List<Movies> movies)
        {
            if (movies == null || movies.Count == 0)
            {
                Console.WriteLine("No movies available");
                return;
            }
            Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("{0,-5} {1,-15} {2,-10} {3,-10} {4,-12} {5,-20} {6,-20} {7,-20}",
                              "ID", "TITLE", "LANGUAGE", "GENRE", "RELEASEDATE", "DIRECTOR", "MALE LEAD", "FEMALE LEAD");
            Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");
            foreach (var movie in movies)
            {
                Console.WriteLine(movie);
            }
            Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");
        }
        public void DisplayFormatTheaters(List<Theaters> theaters)
        {
            if (theaters == null || theaters.Count == 0)
            {
                Console.WriteLine("No theaters available");
                return;
            }
            Console.WriteLine("------------------------------------------------------------");
            Console.WriteLine("{0,-5} {1,-20} {2,-15} {3,-15}",
                              "ID", "NAME", "LOCATION", "CITY");
            Console.WriteLine("------------------------------------------------------------");
            foreach (var theater in theaters)
            {
                Console.WriteLine(theater);
            }
            Console.WriteLine("------------------------------------------------------------");
        }
        public void DisplayFormatScreens(List<Screens> screens)
        {
            if (screens == null || screens.Count == 0)
            {
                Console.WriteLine("No screens available");
                return;
            }
            Console.WriteLine("-------------------------------------------------------------------------------------------");
            Console.WriteLine("{0,-5} {1,-15} {2,-10} {3,-12} {4,-25} {5,-10}",
                              "ID", "NAME", "THEATER", "NO OF SHOWS", "SHOW TIMINGS", "CAPACITY");
            Console.WriteLine("-------------------------------------------------------------------------------------------");
            foreach (var screen in screens)
            {
                Console.WriteLine(screen);
            }
            Console.WriteLine("-------------------------------------------------------------------------------------------");
        }
        public void DisplayFormatShows(List<Shows> shows)
        {
            if (shows == null || shows.Count == 0)
            {
                Console.WriteLine("No shows available");
                return;
            }
            Console.WriteLine("-------------------------------------------------------------------------------");
            Console.WriteLine("{0,-5} {1,-8} {2,-10} {3,-10} {4,-12} {5,-10} {6,-8}",
                              "ID", "MOVIE", "THEATER", "SCREEN", "DATE", "TIME", "PRICE");
            Console.WriteLine("-------------------------------------------------------------------------------");
            foreach (var show in shows)
            {
                Console.WriteLine(show);
            }
            Console.WriteLine("-------------------------------------------------------------------------------");
        }
        public void DisplayFormatBookings(List<Bookings> bookings)
        {
            if (bookings == null || bookings.Count == 0)
            {
                Console.WriteLine("No bookings available");
                return;
            }
            Console.WriteLine("-------------------------------------------------------------------------------------------");
            Console.WriteLine("{0,-5} {1,-8} {2,-8} {3,-12} {4,-12} {5,-10}",
                              "ID", "USER", "SHOW", "TOTALAMOUNT", "DATE", "NOOFSEATS");
            Console.WriteLine("-------------------------------------------------------------------------------------------");
            foreach (var booking in bookings)
            {
                Console.WriteLine(booking);
            }
            Console.WriteLine("-------------------------------------------------------------------------------------------");
        }
        public void DisplayFormatPayments(List<Payments> payments)
        {
            if (payments == null || payments.Count == 0)
            {
                Console.WriteLine("No payments available");
                return;
            }
            Console.WriteLine("--------------------------------------------------------------------------------");
            Console.WriteLine("{0,-5} {1,-10} {2,-15} {3,-15} {4,-12}",
                              "ID", "BOOKING", "METHOD", "STATUS", "DATE");
            Console.WriteLine("--------------------------------------------------------------------------------");
            foreach (var payment in payments)
            {
                Console.WriteLine(payment);
            }
            Console.WriteLine("--------------------------------------------------------------------------------");
        }
    }
}
