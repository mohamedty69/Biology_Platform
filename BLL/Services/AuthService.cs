using AutoMapper;
using BLL.DTOs;
using BLL.IServices;
using DAL.Model;
using DAL.Model.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ITokenService _tokenService;
        public readonly IMapper _mapper;

        public AuthService(UserManager<ApplicationUser> userManger,
            SignInManager<ApplicationUser> signInManager,
         
            ITokenService tokenService,
        IMapper mapper)
        {
            _userManager = userManger;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _mapper = mapper;
        }

        public async Task<IdentityResult> RegisterAsync(RegisterDto registerUser)
        {
            try
            {
            var user = await _userManager.FindByEmailAsync(registerUser.Email);
                if(user == null)
                {
                    user = _mapper.Map<ApplicationUser>(registerUser);
                    var result = await _userManager.CreateAsync(user,registerUser.Password);
                    if (result.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(user, "Student");
                        return IdentityResult.Success;
                    }
                }
                return IdentityResult.Failed();
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto loginUser)
        {
            var user = await _userManager.FindByEmailAsync(loginUser.Email);
            if (user != null)
            {
                var checkPass = await _userManager.CheckPasswordAsync(user,loginUser.Password);
                    if (checkPass && (user.AccountStatus == AccountStatus.Approved))
                    {
                        var result = await _tokenService.CreateTokenAsync(user);
                        return result;
                    }   
                    if (user.AccountStatus == AccountStatus.Pending)
                    return new AuthResponseDto
                    {
                        IsAuthenticated = false,
                        Message = "Your request is pending please wait until admin approve it"
                    };
                if (user.AccountStatus == (AccountStatus.Rejected))
                    return new AuthResponseDto
                    {
                        IsAuthenticated = false,
                        Message = "Your request is rejected"
                    };
                if (user.AccountStatus == AccountStatus.Suspended)
                    return new AuthResponseDto
                    {
                        IsAuthenticated = false,
                        Message = "Your account is suspended"
                    };
            }
            return new AuthResponseDto()
            {
                Message = "Invalid Email or Password"
            };

        }
    }
}
