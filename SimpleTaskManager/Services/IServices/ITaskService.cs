using Microsoft.AspNetCore.Mvc;
using SimpleTaskManager.Models.DBModels;
using SimpleTaskManager.Models.Responses;
using SimpleTaskManager.Models.Task;

namespace SimpleTaskManager.Services.IServices
{
    public interface ITaskService
    {
        public Task<List<TaskItem>> GetTasksList();
        public Task<TaskItem?> GetTaskById(Guid id);
        public Task<OperationDetailsResponse> DeleteTask(Guid id);
        public Task<OperationDetailsResponse> CreateTask(CreateTaskRequestModel entity);
    }
}
