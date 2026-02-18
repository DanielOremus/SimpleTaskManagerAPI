using SimpleTaskManager.Data;
using SimpleTaskManager.Models.DBModels;
using SimpleTaskManager.Models.Responses;
using SimpleTaskManager.Repositories.IRepositories;

namespace SimpleTaskManager.Repositories
{
    public class TaskRepository: BaseRepository<TaskItem>
    {
        public TaskRepository(ApplicationDbContext dbContext): base(dbContext) { }
        public override Task<OperationDetailsResponse> DeleteAsync(Guid id)
        {
            return base.DeleteAsync(id);
        }
    }
}
