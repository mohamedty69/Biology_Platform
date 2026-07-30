using DAL.Model.Enums;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Text;

namespace DAL.Model
{
    public class Enrollment
    {
        public int EnrollmentId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
        public string ApplicationUserId { get; set; }
        public Course Course { get; set; }
        public int CourseId { get; set; }
        public EnrollmentType EnrollmentType { get; set; }
        public EnrollmentStatus Status { get; set; }
        public Payment? Payment { get; set; }
        public int? PaymentId { get; set; }
    }
}
