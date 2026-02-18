using Microsoft.EntityFrameworkCore;
using SimpleTaskManager.Data;
using SimpleTaskManager.Models.DBModels.BaseModels;
using SimpleTaskManager.Models.Responses;
using SimpleTaskManager.Repositories.IRepositories;

namespace SimpleTaskManager.Repositories
{
    public class BaseRepository<T>: IBaseRepository<T> where T: BaseModel
    {
        //private DbSet<T> entities;
        private readonly ApplicationDbContext _dbContext;
        protected DbSet<T> Entities => _dbContext.Set<T>();
        public BaseRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public IQueryable<T> GetQuery() => Entities.AsQueryable();
        public virtual async Task<OperationDetailsResponse> CreateAsync(T entity)
        {
            try
            {
                Entities.Add(entity);
                await _dbContext.SaveChangesAsync();
                return new OperationDetailsResponse { Success = true };   
            }
            catch (Exception ex)
            {
                return new OperationDetailsResponse { Success = false, Message = ex.Message };
            }
        }
        public virtual async Task<OperationDetailsResponse> UpdateAsync(T entity)
        {
            try
            {
                var found = await Entities.FindAsync(entity.Id);
                if (found == null)
                {
                    return new OperationDetailsResponse { Success = false, Message = $"Entity of type {typeof(T).Name} with Id {entity.Id} not found!" };
                }
                _dbContext.Entry(found).CurrentValues.SetValues(entity);
                await _dbContext.SaveChangesAsync();
                return new OperationDetailsResponse { Success = true };
            }
            catch (Exception ex)
            {
                return new OperationDetailsResponse { Success = false, Message = ex.Message };
            }
        }
        public virtual async Task<OperationDetailsResponse> DeleteAsync(Guid id)
        {
            try
            {
                var found = await Entities.FirstOrDefaultAsync(i=>i.Id == id);
                if (found == null)
                {
                    return new OperationDetailsResponse { Success = false, Message = $"Entity of type {typeof(T).Name} with Id {id} not found!" };

                }
                Entities.Remove(found);
                await _dbContext.SaveChangesAsync();
                return new OperationDetailsResponse { Success = true };
            }
            catch (Exception ex)
            {
                return new OperationDetailsResponse { Success = false, Message = ex.Message };
            }
        }
    }
}
