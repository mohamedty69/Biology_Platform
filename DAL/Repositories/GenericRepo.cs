using DAL.Data;
using DAL.IRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repositories
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class 
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<T> _dbSet;
        public GenericRepo(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }
        public virtual async Task Add(T entity)
        {
             await _dbSet.AddAsync(entity);
             return;
        }
        public Task<bool> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            var listOfentity = await _dbSet.ToListAsync();
            return listOfentity;
        }

        public virtual async Task<T> GetById(int id)
        {
            try
            {
                var etntity = await _dbSet.FindAsync(id);
                if (etntity != null)
                    return etntity;
                throw new NullReferenceException("The entity can not be found");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            
        }


        public Task<T> UpdateAsync(T entity)
        {
            throw new NotImplementedException();
        }
    }
}
