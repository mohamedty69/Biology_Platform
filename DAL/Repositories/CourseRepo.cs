using DAL.Data;
using DAL.IRepositories;
using DAL.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repositories
{
    public class CourseRepo : GenericRepo<Course>  , ICourseRepo
    {
        private readonly ApplicationDbContext _context;
        public CourseRepo(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
        public override Task<Course> GetById(int id)
        {
            return base.GetById(id);
        }
    }
}
