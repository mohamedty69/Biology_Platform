using DAL.Data;
using DAL.IRepositories;
using DAL.Model;
using DAL.Model.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DAL.Repositories
{
    public class PaymentRepo : GenericRepo<Payment> , IPaymentRepo
    {
        private readonly ApplicationDbContext _context;

        public PaymentRepo(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
        public override System.Threading.Tasks.Task Add(Payment entity)
        {
            return base.Add(entity);
        }

        public async Task<IEnumerable<Payment>> GetAllPendingPayments()
        {
            var listOfPendingPayments =  await _context.Payments.Where(p => p.Status == PaymentStatus.Pending).Include( a => a.ApplicationUser).Include(e => e.Enrollments).ThenInclude(c => c.Course).ToListAsync();
            return listOfPendingPayments;
        }
        public override Task<Payment> GetById(int id)
        {
            return base.GetById(id);
        }

        public async Task<Payment> GetPaymentWithEnrollmentAsync(int paymentId)
        {
            var paymentsWithEnrollmentsAndCourse = await _context.Payments.
                Where( p => p.PaymentId == paymentId).
                Include(e => e.Enrollments)
                .ThenInclude(c => c.Course).FirstOrDefaultAsync();
            return paymentsWithEnrollmentsAndCourse;
        }
    }
}
