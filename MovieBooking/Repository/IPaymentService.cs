using System;
using System.Collections.Generic;
using System.Text;
using MovieBooking.Models;

namespace MovieBooking.Repository
{
    internal interface IPaymentService
    {
        bool MakePayment(Payments payment);
        List<Payments> GetAllPayments();
        bool DeletePayment(int paymentid);
    }
}
