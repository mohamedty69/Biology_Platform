using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.DTOs.User
{
    public class PendingUsersDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Status { get; set; }
        public string EducationLevel { get; set; }
    }
}
