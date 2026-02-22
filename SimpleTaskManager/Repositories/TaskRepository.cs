using Microsoft.EntityFrameworkCore;
using SimpleTaskManager.Data;
using SimpleTaskManager.Entities;
using SimpleTaskManager.Models.Responses;
using SimpleTaskManager.Repositories.IRepositories;

namespace SimpleTaskManager.Repositories
{
    public class TaskRepository: BaseRepository<TaskItem>, ITaskRepository
    {
        public TaskRepository(ApplicationDbContext dbContext, ILogger<BaseRepository<TaskItem>> logger): base(dbContext, logger) { }
        public async Task<IEnumerable<TaskItem>> GetAllAsync()
        {
            return await GetQuery().ToListAsync();
        }
        public async Task<TaskItem?> GetByIdAsync(Guid id)
        {
            return await GetQuery().FirstOrDefaultAsync(task=>task.Id == id);
        }
    }
}
