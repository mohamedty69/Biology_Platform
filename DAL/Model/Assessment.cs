using DAL.Model.Enums;
using System;
using System.Collections.Generic;

namespace DAL.Model
{
    public class Assessment
    {
        public int AssessmentId { get; set; }

        public AssessmentType Type { get; set; }
        public string Title { get; set; } = string.Empty;

        public int? LessonId { get; set; }
        public Lesson? Lesson { get; set; }

        public int? ChapterId { get; set; }
        public Chapter? Chapter { get; set; }

        public int? CourseId { get; set; }
        public Course? Course { get; set; }

        public decimal PassingScore { get; set; }
        public int Duration { get; set; }

        public List<Question> Questions { get; set; } = new List<Question>();
        public List<StudentAssessmentAttempt> StudentAssessmentAttempts { get; set; } = new List<StudentAssessmentAttempt>();
    }
}
