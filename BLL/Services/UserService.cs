using AutoMapper;
using BLL.DTOs.User;
using BLL.IServices;
using DAL.IConfiguration;
using DAL.Model;
using DAL.Model.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserService(IUnitOfWork unitOfWork, IMapper mapper, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userManager = userManager;
        }

        public async Task<IEnumerable<PendingUsersDto>> GetAllPendingUsers()
        {
            var listOfPendingUsers = await _unitOfWork.UserRepo.GetAllPendingUsers();
            var mappingListOfPendingUsers = _mapper.Map<IEnumerable<PendingUsersDto>>(listOfPendingUsers);
            return mappingListOfPendingUsers;
        }
        public async System.Threading.Tasks.Task ApproveAccountUser(string Email)
        {
            var user = await _userManager.FindByEmailAsync(Email);
            if (user == null)
                throw new NullReferenceException("User is not found");
            if (user.AccountStatus == AccountStatus.Approved)
                throw new InvalidOperationException("User is already approved");
            if (user.AccountStatus == AccountStatus.Rejected)
                throw new InvalidOperationException("User is already rejected");
            user.AccountStatus = AccountStatus.Approved;
            await _unitOfWork.CompleteAsync();
        }
        public async System.Threading.Tasks.Task RejectAccountUser(string Email)
        {
            var user = await _userManager.FindByEmailAsync(Email);
            if (user == null)
                throw new NullReferenceException("User is not found");
            if (user.AccountStatus == AccountStatus.Approved)
                throw new InvalidOperationException("User is already approved");
            if (user.AccountStatus == AccountStatus.Rejected)
                throw new InvalidOperationException("User is already rejected");
            user.AccountStatus = AccountStatus.Rejected;
            await _unitOfWork.CompleteAsync();
        }
    }
}
