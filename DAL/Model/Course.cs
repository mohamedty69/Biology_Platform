using System;
using System.Collections.Generic;

namespace DAL.Model
{
    public class Course
    {    
        public int CourseId { get; set; } 
        public string Title { get; set; }
        public string Description { get; set; }
        public EducationalLevel EducationalLevel { get; set; }
        public int EducationalLevelId { get; set; }
        public decimal Price { get; set; }
        public bool IsPublished { get; set; }
        public List<Chapter> Chapters { get; set; }
        public Assessment? Assessment { get; set; }
        public List<Enrollment> Enrollments { get; set; }
    }
}
