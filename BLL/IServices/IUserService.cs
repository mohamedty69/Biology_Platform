using BLL.DTOs.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.IServices
{
    public interface IUserService
    {
        public Task<IEnumerable<PendingUsersDto>> GetAllPendingUsers();
        public Task ApproveAccountUser(string Email);
        public Task RejectAccountUser(string Email);

    }
}
