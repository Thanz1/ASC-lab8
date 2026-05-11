using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ASC.DataAccess.Interfaces;
using ASC.Model.BaseTypes;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
namespace ASC.DataAccess
{
    public class Repository<T> : IRepository<T> where T : BaseEntity, new()
    {
        private DbContext dbContext;

        public Repository(DbContext _dbContext)
        {
            this.dbContext = _dbContext;
        }

        public async Task<T> AddAsync(T entity)
        {
            var entityToInsert = entity as BaseEntity;
            entityToInsert.CreatedDate = DateTime.UtcNow;
            entityToInsert.UpdatedDate = DateTime.UtcNow;
            var result = await dbContext.Set<T>().AddAsync(entity);
            return result.Entity;
        }

        public void Update(T entity)
        {
            var entityToUpdate = entity as BaseEntity;
            entityToUpdate.UpdatedDate = DateTime.UtcNow;
            dbContext.Set<T>().Update(entity);
        }
        public async Task UpdateAsync(T entity, string partitionKey, string rowKey)
        {
            var entityToUpdate = entity as BaseEntity;
            entityToUpdate.UpdatedDate = DateTime.UtcNow;

            // Trong EF Core, lệnh Update sẽ đánh dấu các thay đổi của thực thể
            dbContext.Set<T>().Update(entity);

            // Vì Update của EF Core là đồng bộ, chúng ta dùng Task.CompletedTask để khớp với kiểu async
            await Task.CompletedTask;
        }
        public void Delete(T entity)
        {
            var entityToDelete = entity as BaseEntity;
            entityToDelete.UpdatedDate = DateTime.UtcNow;
            entityToDelete.IsDeleted = true;
            dbContext.Set<T>().Remove(entity);
        }

        public async Task<T> FindAsync(string partitionKey, string rowKey)
        {
            var result = await dbContext.Set<T>().FindAsync(partitionKey, rowKey);
            return result;
        }

        public async Task<IEnumerable<T>> FindAllByPartitionKeyAsync(string partitionkey)
        {
            var result = await dbContext.Set<T>().Where(t => t.PartitionKey == partitionkey).ToListAsync();
            return result;
        }

        public async Task<IEnumerable<T>> FindAllAsync()
        {
            var result = await dbContext.Set<T>().ToListAsync();
            return result;
        }

        public async Task<IEnumerable<T>> FindAllByAsync(Expression<Func<T, bool>> predicate)
        {
            return await dbContext.Set<T>().Where(predicate).ToListAsync();
        }
    }
}