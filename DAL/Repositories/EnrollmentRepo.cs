using DAL.Data;
using DAL.IRepositories;
using DAL.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repositories
{
    public class EnrollmentRepo : GenericRepo<Enrollment> , IEnrollmentRepo
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentRepo(ApplicationDbContext context) : base(context) 
        {
            _context = context;
        }

        public async Task<Enrollment> GetStudentEnrollmentAsync(string studentId,int courseId)
        {
            var enrollment = await _context.Enrollments.FirstOrDefaultAsync(e => e.CourseId == courseId && e.ApplicationUserId == studentId);
            return enrollment;
        }
        public override System.Threading.Tasks.Task Add(Enrollment entity)
        {
            return base.Add(entity);
        }
        
    }
}
