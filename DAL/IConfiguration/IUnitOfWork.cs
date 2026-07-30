using DAL.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.IConfiguration
{
    
    public interface IUnitOfWork
    {
        public ICourseRepo CourseRepo { get; }
        public IEnrollmentRepo EnrollmentRepo { get; }
        public IPaymentRepo PaymentRepo { get; }
        public IUserRepo UserRepo { get; }
        public Task CompleteAsync();
    }
}
