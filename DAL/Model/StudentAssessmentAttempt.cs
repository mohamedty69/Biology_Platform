using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Model
{
    public class StudentAssessmentAttempt
    {
       public int StudentAssessmentAttemptId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
        public string ApplicationUserId { get; set; }
        public Assessment Assessment { get; set; }
        public int AssessmentId { get; set; }
        public decimal Score { get; set; }
        public bool Passed { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime FinishedAt { get; set; }
    }
}
