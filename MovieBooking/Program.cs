using MovieBooking.Models;
using MovieBooking.UI;

namespace MovieBooking
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("\n**********Movie Booking System**********");
                Console.WriteLine("!. Register\n2. Login\n3. Exit");
                Console.WriteLine("Enter your choice");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1: UserUI.GetUserDetails();
                        break;
                    case 2: UserUI.GetLoginDetails();
                        break;
                    case 3: running=false;
                        break;
                    default: Console.WriteLine("Invalid Choice");
                        break;
                }
            }

        }
    }
}
