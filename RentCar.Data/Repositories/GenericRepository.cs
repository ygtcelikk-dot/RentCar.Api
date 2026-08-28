using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using RentCar.Core.Repositories;
using RentCar.Data.Contexts;
using System.Linq.Expressions;

namespace RentCar.Data.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly RentCarDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(RentCarDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }
        
        public async Task<T?> GetByIdAsync (int id)
        {
            return await _dbSet.FindAsync(id);
        }
        public IQueryable<T> GetAll()
        {
            return _dbSet.AsNoTracking();
        }
        public IQueryable<T> Where(Expression<Func<T, bool>> expression)
        {
            return _dbSet.Where(expression);
        }
        public async Task<bool> AnyAsync(Expression<Func<T, bool>> expression)
        {
            return await _dbSet.AnyAsync(expression);
        }
        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }
        public void Update(T entity)
        {
            _dbSet.Update(entity);
        } 
        public void Remove(T entity)
        {
            _dbSet.Remove(entity);
        }
    }
}

