using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace DAL.Model
{
    public class HomeworkSubmission
    {
        public int HomeworkSubmissionId { get; set; }
        [ForeignKey("ApplicationUserId")]
        public ApplicationUser ApplicationUser { get; set; }
        public string ApplicationUserId { get; set; }
        [ForeignKey("TaskId")]
        public Task Task { get; set; }
        public int TaskId { get; set; }
        public string FileUrl { get; set; }
        public string Answer { get; set; } 
        public decimal Grade { get; set; }
        public string Feedback { get; set; }
        public DateTime SubmittedAt { get; set; }
    }
}
