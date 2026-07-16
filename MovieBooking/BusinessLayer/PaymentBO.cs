using System;
using System.Collections.Generic;
using System.Text;
using MovieBooking.Models;
using MovieBooking.Repository;
using MovieBooking.Services;

namespace MovieBooking.BusinessLayer
{
    internal class PaymentBO
    {
        private readonly IPaymentService paymentservice;
        public PaymentBO()
        {
            paymentservice = new PaymentService();
        }
        public bool MakePayment(Payments payment)
        {
            return paymentservice.MakePayment(payment);
        }
        public List<Payments> GetAllPayments()
        {
            return paymentservice.GetAllPayments();
        }
        public void DeletePayment(int paymentid)
        {
            bool result = paymentservice.DeletePayment(paymentid);
            if (result)
            {
                Console.WriteLine("Payment deleted successfully");
            }
        }
    }
}
