using DAL.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.IRepositories
{
    public interface IUserRepo : IGenericRepo<ApplicationUser>
    {
        public Task<IEnumerable<ApplicationUser>> GetAllPendingUsers();
    }
}
