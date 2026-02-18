using Microsoft.EntityFrameworkCore;
using SimpleTaskManager.Models.DBModels.BaseModels;
using SimpleTaskManager.Models.Responses;
using SimpleTaskManager.Repositories.IRepositories;
using SimpleTaskManager.Services.IServices;

namespace SimpleTaskManager.Services
{
    public class CRUDService<T>: ICRUDService<T> where T: BaseModel
    {
        private readonly IBaseRepository<T> _repository;
        public CRUDService(IBaseRepository<T> repository)
        {
            _repository = repository;
        }
        public async Task<List<T>> GetItemsList()
        {
            return await _repository.GetQuery().ToListAsync();
        }
        public async Task<T?> GetItemById(Guid id)
        {
            return await _repository.GetQuery().FirstOrDefaultAsync(i => i.Id == id);
        }
        public async Task<OperationDetailsResponse> CreateItem(T item)
        {
            return await _repository.CreateAsync(item);
        }
        public async Task<OperationDetailsResponse> UpdateItem(T item)
        {
            return await _repository.UpdateAsync(item);
        }
        public async Task<OperationDetailsResponse> DeleteItem(Guid id)
        {
            return await _repository.DeleteAsync(id);
        }
        public IQueryable<T> GetQuery() => _repository.GetQuery();
    }
}
