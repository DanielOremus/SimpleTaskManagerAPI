using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleTaskManager.Data;
using SimpleTaskManager.DTOs.Task;
using SimpleTaskManager.Entities;
using SimpleTaskManager.Errors;
using SimpleTaskManager.Models.Responses;
using SimpleTaskManager.Repositories.IRepositories;
using SimpleTaskManager.Services.IServices;

namespace SimpleTaskManager.Services
{
    public class TaskService: ITaskService
    {
        private readonly ITaskRepository _repository;
        public TaskService(ITaskRepository repository)
        {
            _repository = repository;
        }
        public async Task<ServiceOperationResult<IEnumerable<TaskItem>>> GetTasksList()
        {
            var tasks = await _repository.GetAllAsync();
            return ServiceOperationResult<IEnumerable<TaskItem>>.Success(tasks);
        }
        public async Task<ServiceOperationResult<TaskItem>> GetTaskById(Guid id)
        {
            var task = await _repository.GetByIdAsync(id);
            if (task == null)
            {
                return ServiceOperationResult<TaskItem>.Failure(TaskErrors.NotFound);
            }
            return ServiceOperationResult<TaskItem>.Success(task);
        }
        public async Task<ServiceOperationResult<TaskItem>> CreateTask(CreateTaskDto model)
        {
            var task = new TaskItem { Name = model.Name, Description = model.Description, Status = model.Status };
            var taskEntity = await _repository.CreateAsync(task);
            return ServiceOperationResult<TaskItem>.Success(taskEntity);
        }
        public async Task<ServiceOperationResult> UpdateTask(Guid id, UpdateTaskDto model)
        {
            var task = new TaskItem { Id = id, Name = model.Name, Description = model.Description, Status = model.Status };
            var isUpdated = await _repository.UpdateAsync(task);
            if (!isUpdated)
            {
                return ServiceOperationResult.Failure(TaskErrors.NotFound);
            }
            return ServiceOperationResult.Success();
        }
        public async Task<ServiceOperationResult> DeleteTask(Guid id)
        {
            var isDeleted = await _repository.DeleteAsync(id);
            if (!isDeleted)
            {
                return ServiceOperationResult.Failure(TaskErrors.NotFound);
            }
            return ServiceOperationResult.Success();
        }

    }
}
