using DAL.Model.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Model
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
        public string ApplicationUserId { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public PaymentStatus Status { get; set; }
        public string SenderNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime PaidAt { get; set; }
        public List<Enrollment> Enrollments { get; set; }
    } 
}
