using BLL.DTOs;
using BLL.IServices;
using DAL.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Text;

namespace BLL.Services
{
    public class TokenService : ITokenService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        public TokenService(UserManager<ApplicationUser> userManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }

        public async Task<AuthResponseDto> CreateTokenAsync(ApplicationUser user)
        {
            var listOfRoles = await _userManager.GetRolesAsync(user);
            var role = listOfRoles.FirstOrDefault();
            List <Claim> claims = new List<Claim> ();
            claims.Add(new Claim(ClaimTypes.Name,user.FullName));
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id));
            claims.Add(new Claim(ClaimTypes.Role, role));
            claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var createToken = new JwtSecurityToken(
                expires: DateTime.UtcNow.AddHours(4),
                claims: claims,
                signingCredentials: signingCredentials
                );
            var token = new JwtSecurityTokenHandler().WriteToken(createToken);
            return new AuthResponseDto()
            {
               IsAuthenticated = true,
               FullName = user.FullName,
               Message = "Login Successfuly",
               Token = token,
               ExpiresOn = DateTime.UtcNow.AddHours(4),
               Role = role
            };

        }
    }
}
