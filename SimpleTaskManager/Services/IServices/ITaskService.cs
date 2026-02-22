using SimpleTaskManager.DTOs.Task;
using SimpleTaskManager.Entities;
using SimpleTaskManager.Models.Responses;

namespace SimpleTaskManager.Services.IServices
{
    public interface ITaskService
    {
        public Task<ServiceOperationResult<IEnumerable<TaskItem>>> GetTasksList();
        public Task<ServiceOperationResult<TaskItem>> GetTaskById(Guid id);
        public Task<ServiceOperationResult<TaskItem>> CreateTask(CreateTaskDto model);
        public Task<ServiceOperationResult> UpdateTask(Guid id, UpdateTaskDto model);
        public Task<ServiceOperationResult> DeleteTask(Guid id);
    }
}
