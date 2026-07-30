using DAL.Model.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace DAL.Model
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public string ParentPhone { get; set; }
        public string Governorate { get; set; }
        public EducationalLevel EducationalLevel { get; set; }
        public int EducationalLevelId { get; set; }
        public Gender Gender { get; set; }
        public UserRole Role { get; set; }
        public AccountStatus AccountStatus { get; set; } = AccountStatus.Pending;
        public DateTime DateOfBirth { get; set; }
        public string VerificationImage { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<HomeworkSubmission> HomeworkSubmissions { get; set; }
        public List<StudentAssessmentAttempt> StudentAssessmentAttempts { get; set; }
        public List<StudentProgress> StudentProgresses { get; set; }
        public List<Enrollment> Enrollments { get; set; }
        public List<Payment> Payments { get; set; }
    }
}
