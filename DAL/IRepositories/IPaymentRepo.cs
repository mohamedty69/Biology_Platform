using DAL.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.IRepositories
{
    public interface IPaymentRepo : IGenericRepo<Payment>
    {
        public Task<IEnumerable<Payment>> GetAllPendingPayments();
        public Task<Payment> GetPaymentWithEnrollmentAsync(int paymentId);
    }
}
