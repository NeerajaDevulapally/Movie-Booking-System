using Microsoft.Data.SqlClient;
using MovieBooking.DataAccessLayer;
using MovieBooking.Models;
using MovieBooking.Repository;
using System.Data;
using System.Collections.Generic;
using System.Text;

namespace MovieBooking.Services
{
    internal class PaymentService: IPaymentService
    {
        private readonly PaymentsDAL payment_dal;
        public PaymentService()
        {
            payment_dal = new PaymentsDAL();
        }
        public bool MakePayment(Payments payment)
        {
            SqlParameter[] sqlParameters = new SqlParameter[4];
            sqlParameters[0] = new SqlParameter("@bookingid", payment.BookingId);
            sqlParameters[1] = new SqlParameter("@paymentmethod", payment.PaymentMethod);
            sqlParameters[2] = new SqlParameter("@paymentstatus", payment.PaymentStatus);
            sqlParameters[3] = new SqlParameter("@paymentdate", payment.PaymentDate);
            return payment_dal.AddPayment(sqlParameters);
        }
        public List<Payments> GetAllPayments()
        {
            DataSet ds = payment_dal.GetAllPayments();
            List<Payments> paymentList = new List<Payments>();
            if (ds != null && ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                foreach (DataRow row in dt.Rows)
                {
                    Payments payment = new Payments()
                    {
                        PaymentId = Convert.ToInt32(row["PaymentId"]),
                        BookingId = Convert.ToInt32(row["BookingId"]),
                        PaymentMethod = row["PaymentMethod"].ToString(),
                        PaymentStatus = row["PaymentStatus"].ToString(),
                        PaymentDate = DateOnly.FromDateTime(Convert.ToDateTime((row["PaymentDate"])))
                    };

                    paymentList.Add(payment);
                }
            }
            return paymentList;
        }
        public bool DeletePayment(int paymentid)
        {
            SqlParameter[] sqlParameters = new SqlParameter[1];
            sqlParameters[0] = new SqlParameter("@paymentid", paymentid);

            return payment_dal.DeletePayment(sqlParameters);
        }
    }
}
