using BLL.DTOs;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.IServices
{
    public interface IAuthService
    {
        public Task<IdentityResult> RegisterAsync(RegisterDto registerUser);
        public Task<AuthResponseDto> LoginAsync(LoginDto loginUser);
    }
}
