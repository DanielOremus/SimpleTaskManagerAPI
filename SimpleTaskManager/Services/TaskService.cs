using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleTaskManager.Data;
using SimpleTaskManager.Models.DBModels;
using SimpleTaskManager.Models.Responses;
using SimpleTaskManager.Models.Task;
using SimpleTaskManager.Repositories.IRepositories;
using SimpleTaskManager.Services.IServices;

namespace SimpleTaskManager.Services
{
    public class TaskService: CRUDService<TaskItem>, ITaskService
    {
        private readonly IBaseRepository<TaskItem> _repository;
        public TaskService(IBaseRepository<TaskItem> repository): base(repository)
        {
            _repository = repository;
        }
        public async Task<List<TaskItem>> GetTasksList()
        {
            return await base.GetItemsList();
        }
        public async Task<TaskItem?> GetTaskById(Guid id)
        {
            return await base.GetItemById(id);
        }
        public async Task<OperationDetailsResponse> CreateTask(CreateTaskRequestModel entity)
        {
            var newTask = new TaskItem { Name = entity.Name, Description = entity.Description, Status = entity.Status };
            return await base.CreateItem(newTask);
        }
        public async Task<OperationDetailsResponse> DeleteTask(Guid id)
        {
            return await base.DeleteItem(id);
        }

    }
}
