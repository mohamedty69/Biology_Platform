using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.IRepositories
{
    public interface IGenericRepo<T> where T : class
    {
        public Task<IEnumerable<T>> GetAllAsync();
        public Task<T> UpdateAsync(T entity);
        public Task<T> GetById(int id);
        public Task Add(T entity);
        public Task<bool> Delete(int id);
    }
}
