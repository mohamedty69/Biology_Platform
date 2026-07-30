using DAL.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.IRepositories
{
    public interface IEnrollmentRepo : IGenericRepo<Enrollment>
    {
        public Task<Enrollment> GetStudentEnrollmentAsync(string studentId,int courseId);
    }
}
