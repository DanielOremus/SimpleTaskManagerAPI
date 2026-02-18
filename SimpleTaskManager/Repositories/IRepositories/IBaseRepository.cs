using SimpleTaskManager.Models.Responses;

namespace SimpleTaskManager.Repositories.IRepositories
{
    public interface IBaseRepository<T> where T: class
    {
        Task<OperationDetailsResponse> CreateAsync(T entity);
        Task<OperationDetailsResponse> UpdateAsync(T entity);
        Task<OperationDetailsResponse> DeleteAsync(Guid id);
        IQueryable<T> GetQuery();
    }
}
