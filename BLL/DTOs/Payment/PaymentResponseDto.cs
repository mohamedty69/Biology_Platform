using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.DTOs.Payment
{
    public class PaymentResponseDto
    {
        public int PaymentId { get; set; }
        public string ReferenceNumber { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } 
        public string Instructions { get; set; }
    }
}
