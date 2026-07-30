using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.DTOs.Payment
{
    public class PendingPaymentDto
    {
        public int PaymentId { get; set; }
        public string ReferenceNumber { get; set; }
        public string StudentFullName { get; set; }
        public string StudentAccountPhone { get; set; }
        public string CourseTitle { get; set; } 
        public decimal Amount { get; set; } 
        public string PaymentMethod { get; set; }
        public string SenderPhoneNumber { get; set; }
        public DateTime PaidAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; }
    }
}
