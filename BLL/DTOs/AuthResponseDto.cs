using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.DTOs
{
    public class AuthResponseDto
    {
        public bool IsAuthenticated { get; set; }
        public string? Message { get; set; }
        public string? Token { get; set; }
        public DateTime? ExpiresOn { get; set; }
        public string? FullName { get; set; }
        public string Role { get; set; }
    }
}
