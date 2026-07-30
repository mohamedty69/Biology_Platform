using DAL.Data;
using DAL.IRepositories;
using DAL.Model;
using DAL.Model.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repositories
{
    public class UserRepo : GenericRepo<ApplicationUser>, IUserRepo
    {
        private readonly ApplicationDbContext _context;

        public UserRepo(ApplicationDbContext context) : base(context) 
        {
            _context = context;
        }

        public async Task<IEnumerable<ApplicationUser>> GetAllPendingUsers()
        {
            var listOfPendingUsers = await _context.Users.Where(u => u.AccountStatus == AccountStatus.Pending).Include(e => e.EducationalLevel).ToListAsync();
            return listOfPendingUsers;
        }
    }
}
