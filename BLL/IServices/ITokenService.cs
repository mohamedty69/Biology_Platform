using BLL.DTOs;
using DAL.Model;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.IServices
{
    public interface ITokenService
    {
        public Task<AuthResponseDto> CreateTokenAsync(ApplicationUser user);
    }
}
