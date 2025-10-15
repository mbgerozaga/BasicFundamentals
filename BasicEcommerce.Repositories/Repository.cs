using BasicEcommerce.DataAccess.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BasicEcommerce.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly BasicCommerceDbContext _db;
        internal DbSet<T> dbSet;
        public Repository(BasicCommerceDbContext db)
        {
            _db = db;
            this.dbSet = _db.Set<T>();
        }

        public async virtual Task<T> Add(T entity)
        {
            var result = await dbSet.AddAsync(entity);

            if (result.State == EntityState.Added)
            {
                return result.Entity;
            }
            else
            {
                return null;
            }
        }

        public async virtual Task Remove(T entity)
        {
            await Task.FromResult(dbSet.Remove(entity));
        }

        public virtual void RemoveRange(IEnumerable<T> entities)
        {
            dbSet.RemoveRange(entities);
        }

        public async Task<T> Get(Expression<Func<T, bool>> filter)
        {
            IQueryable<T> query = dbSet;
            query = query.Where(filter);
            return await query.FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<T>> GetAll(string? includeProperties = null)
        {
            IQueryable<T> query = dbSet;
            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProp in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp);
                }
            }

            return await query.ToListAsync();
        }

        public async Task Update(T entity)
        {
            await Task.FromResult(dbSet.Update(entity));
        }

        public async Task<int> Save()
        {
            return await _db.SaveChangesAsync();
        }
    }
}
