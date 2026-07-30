using DAL.Model.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace DAL.Model
{
    public class Task
    {
        public int TaskId { get; set; }
        [ForeignKey("LessonId")]
        public Lesson Lesson { get; set; }
        public int LessonId { get; set; }
        public List<HomeworkSubmission> HomeworkSubmissions { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }
        public SubmissionType SubmissionType { get; set; }
    }
}
