using SimpleTaskManager.Models.Responses;

namespace SimpleTaskManager.Services.IServices
{
    public interface ICRUDService<T> where T: class
    {
        public Task<List<T>> GetItemsList();
        public Task<T?> GetItemById(Guid id);
        public Task<OperationDetailsResponse> CreateItem(T entity);
        public Task<OperationDetailsResponse> DeleteItem(Guid id);
        public Task<OperationDetailsResponse> UpdateItem(T entity);
        IQueryable<T> GetQuery();
    }
}
