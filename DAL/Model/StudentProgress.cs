using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Model
{
    public class StudentProgress
    {
        public int StudentProgressId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
        public string ApplicationUserId { get; set; }
        public Lesson Lesson { get; set; }
        public int LessonId { get; set; }
        public bool Completed { get; set; } 
        public decimal WatchPercentage { get; set; } 
        public int LastPosition { get; set; }
    }
}
