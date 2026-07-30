using DAL.Model;
using DAL.Model.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BLL.DTOs
{
    public class RegisterDto
    {
        [Required]
        [MaxLength(20)]
        public string FirstName { get; set; }
        [Required]
        [MaxLength(20)]
        public string LastName { get; set; }
        [DataType(DataType.PhoneNumber)]
        [MaxLength(11)]
        [RegularExpression(pattern: @"^[0-9]+$", ErrorMessage = "Invalid phone number Phone number need to contains numbers.")]
        public string PhoneNumber { get; set; }
        [DataType(DataType.PhoneNumber)]
        [MaxLength(11)]
        [RegularExpression(pattern: @"^[0-9]+$", ErrorMessage = "Invalid phone number Phone number need to contains numbers.")] 
        public string ParentPhone { get; set; }
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required,DataType(DataType.Password)]
        [Compare("Password", ErrorMessage ="The passwords does not match")]
        public string ConfirmPassword { get; set; }
        [MaxLength(20)]
        [Required]
        public string Governorate { get; set; }
        public Gender Gender { get; set; }
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }
        public string VerificationImage { get; set; }
        public int EducationalLevelId { get; set; }
    }
}
