using SimpleTaskManager.Entities;

namespace SimpleTaskManager.Repositories.IRepositories
{
    public interface ITaskRepository: IBaseRepository<TaskItem>
    {
        Task<IEnumerable<TaskItem>> GetAllAsync();
        Task<TaskItem?> GetByIdAsync(Guid id);
    }
}
