using Microsoft.EntityFrameworkCore;
using SimpleTaskManager.Data;
using SimpleTaskManager.Entities;
using SimpleTaskManager.Repositories.IRepositories;

namespace SimpleTaskManager.Repositories
{
    public class BaseRepository<T>: IBaseRepository<T> where T: BaseEntity
    {
        protected readonly ApplicationDbContext _dbContext;
        protected DbSet<T> Entities => _dbContext.Set<T>();
        protected ILogger<BaseRepository<T>> _logger;
        public BaseRepository(ApplicationDbContext dbContext, ILogger<BaseRepository<T>> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }
        public IQueryable<T> GetQuery() => Entities.AsQueryable();
        public virtual async Task<T> CreateAsync(T entity)
        {
                await Entities.AddAsync(entity);
                await _dbContext.SaveChangesAsync();
                return entity;   
        }
        public virtual async Task<bool> UpdateAsync(T entity)
        {
            var found = await Entities.FirstOrDefaultAsync(i => i.Id == entity.Id);
            if (found == null)
            {
                return false;
            }
            _dbContext.Entry(found).CurrentValues.SetValues(entity);
            await _dbContext.SaveChangesAsync();
            return true;
        }                    
        public virtual async Task<bool> DeleteAsync(Guid id)
        {
            var found = await Entities.FirstOrDefaultAsync(i => i.Id == id);
            if (found == null)
            {
                return false;
            }
            Entities.Remove(found);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
