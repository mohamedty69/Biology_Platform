using DAL.Model.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BLL.DTOs.Payment
{
    public class PaymentRequestDto
    {
        public int CourseId { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        [Required]
        [MaxLength(11)]
        public string SendPhoneNumber { get; set; }
    }
}
