using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Model
{
    public class Lesson
    {
        public int LessonId { get; set; }

        [ForeignKey("ChapterId")]
        public Chapter Chapter { get; set; } = null!;
        public int ChapterId { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string VideoUrl { get; set; } = string.Empty;
        public int Duration { get; set; }
        public int OrderNo { get; set; }
        public bool IsPreview { get; set; }

        public List<Task> Tasks { get; set; } = new List<Task>();
        public Assessment? Assessment { get; set; }
        public List<StudentProgress> StudentProgresses { get; set; } = new List<StudentProgress>();
    }
}
