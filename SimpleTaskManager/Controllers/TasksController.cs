using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleTaskManager.Data;
using SimpleTaskManager.Models.DBModels;
using SimpleTaskManager.Models.Responses;
using SimpleTaskManager.Models.Task;
using SimpleTaskManager.Services;
using SimpleTaskManager.Services.IServices;

namespace SimpleTaskManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        //public async Task<ActionResult<IEnumerable<TaskItem>>> Get()
        //{
        //    return await _taskService.GetTasks();
        //}
        public async Task<ActionResult<List<TaskItem>>> GetTasks()
        {
            return Ok(await _taskService.GetTasksList());
        }

        [HttpGet("{id}")]

        public async Task<ActionResult<TaskItem>> GetById(Guid id)
        {
            var task = await _taskService.GetTaskById(id);
            if (task == null)
            {
                return NotFound("Task not found!");
            }
            return Ok(task);
        }
        [HttpPost]

        public async Task<ActionResult<OperationDetailsResponse>> CreateTask([FromBody] CreateTaskRequestModel taskData)
        {
            return await _taskService.CreateTask(taskData);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<OperationDetailsResponse>> DeleteTaskById(Guid id)
        {
            return await _taskService.DeleteTask(id);
        }
    }
}
