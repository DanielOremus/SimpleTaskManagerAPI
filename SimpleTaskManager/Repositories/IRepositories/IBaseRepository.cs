using SimpleTaskManager.Models.Responses;

namespace SimpleTaskManager.Repositories.IRepositories
{
    public interface IBaseRepository<T> where T: class
    {
        Task<T> CreateAsync(T entity);
        Task<bool> UpdateAsync(T entity);
        Task<bool> DeleteAsync(Guid id);
        IQueryable<T> GetQuery();
    }
}
