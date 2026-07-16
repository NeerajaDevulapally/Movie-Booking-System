using Microsoft.Data.SqlClient;
using MovieBooking.DataAccessLayer;
using MovieBooking.Models;
using System;
using System.Data;
using System.Text;

namespace MovieBooking.Repository
{
    internal class BookingService: IBookingService
    {
        private readonly BookingDAL booking_dal;
        public BookingService()
        {
            booking_dal = new BookingDAL();
        }
        public int BookMovie(Bookings booking)
        {
            SqlParameter[] sqlParameters = new SqlParameter[5];
            sqlParameters[0] = new SqlParameter("@userid", booking.UserId);
            sqlParameters[1] = new SqlParameter("@showid", booking.ShowId);
            sqlParameters[2] = new SqlParameter("@totalamount", booking.TotalAmount);
            sqlParameters[3] = new SqlParameter("@bookingdate", booking.BookingDate);
            sqlParameters[4] = new SqlParameter("@noofseats", booking.NoOfSeats);
            return booking_dal.MakeBooking(sqlParameters);
        }
        public List<Bookings> GetAllBookings()
        {
            DataSet ds = booking_dal.GetAllBookings();
            List<Bookings> bookingList = new List<Bookings>();
            if (ds != null && ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                foreach (DataRow row in dt.Rows)
                {
                    Bookings booking = new Bookings()
                    {
                        BookingId = Convert.ToInt32(row["BookingId"]),
                        UserId = Convert.ToInt32(row["UserId"]),
                        ShowId = Convert.ToInt32(row["ShowId"]),
                        TotalAmount = Convert.ToDecimal(row["TotalAmount"]),
                        BookingDate = DateOnly.FromDateTime(Convert.ToDateTime((row["BookingDate"]))),
                        NoOfSeats = Convert.ToInt32(row["NoOfSeats"])
                    };

                    bookingList.Add(booking);
                }
            }
            return bookingList;
        }
        public bool DeleteBooking(int bookingid)
        {
            SqlParameter[] sqlParameters = new SqlParameter[1];
            sqlParameters[0] = new SqlParameter("@bookingid", bookingid);

            return booking_dal.DeleteBooking(sqlParameters);
        }
    }
}
