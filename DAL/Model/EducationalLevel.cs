using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Model
{
    public class EducationalLevel
    {
        public int EducationalLevelId { get; set; }
        public string EducationalLevelName { get; set; }
        public List<ApplicationUser> ApplicationUsers { get; set; }
        public List<Course> Courses { get; set; }
    }
}
