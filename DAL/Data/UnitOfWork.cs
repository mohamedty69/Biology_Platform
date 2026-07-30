using DAL.IConfiguration;
using DAL.IRepositories;
using DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        public ICourseRepo CourseRepo { get; }
        public IEnrollmentRepo EnrollmentRepo { get; }
        public IPaymentRepo PaymentRepo { get; }
        public IUserRepo UserRepo { get; }
        public UnitOfWork(ApplicationDbContext context)
        {
             _context = context;
            CourseRepo = new CourseRepo(_context);
            EnrollmentRepo = new EnrollmentRepo(_context);
            PaymentRepo = new PaymentRepo(_context);
            UserRepo = new UserRepo(_context);
        }


        public async Task CompleteAsync()
        {
            await _context.SaveChangesAsync();
        }
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
