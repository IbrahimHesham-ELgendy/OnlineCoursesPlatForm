using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Infrastructure.Data;
using System.Linq.Expressions;

namespace OnlineCoursesPlatForm.Infrastructure.Repositories
{
    public class GenericRepository<T> : Core.Interfaces.IGenericRepository<T> where T : BaseEntity
    {
        protected readonly OcpDbContext Context;
        protected readonly DbSet<T> DbSet;

        public GenericRepository(OcpDbContext context)
        {
            Context = context;
            DbSet = context.Set<T>();
        }

        public virtual async Task<T?> GetByIdAsync(Guid id) =>
            await DbSet.FirstOrDefaultAsync(e => e.Id == id);

        public virtual async Task<IReadOnlyList<T>> GetAllAsync() =>
            await DbSet.ToListAsync();

        public virtual async Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate) =>
            await DbSet.Where(predicate).ToListAsync();

        public virtual async Task<T?> SingleOrDefaultAsync(Expression<Func<T, bool>> predicate) =>
            await DbSet.SingleOrDefaultAsync(predicate);

        public virtual async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate) =>
            await DbSet.AnyAsync(predicate);

        public virtual async Task AddAsync(T entity) => await DbSet.AddAsync(entity);

        public virtual void Update(T entity) => DbSet.Update(entity);

        public virtual void Remove(T entity)
        {
            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.UtcNow;
            DbSet.Update(entity);
        }

        public virtual IQueryable<T> Query() => DbSet.AsQueryable();
    }
}
