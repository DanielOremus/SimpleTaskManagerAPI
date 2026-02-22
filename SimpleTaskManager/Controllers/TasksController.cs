using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleTaskManager.Data;
using SimpleTaskManager.DTOs.Task;
using SimpleTaskManager.Entities;
using SimpleTaskManager.Models.Responses;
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
        public async Task<IActionResult> GetTasks()
        {
            var result = await _taskService.GetTasksList();
            return Ok(result.Data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTaskById(Guid id)
        {
            var result = await _taskService.GetTaskById(id);
            if(!result.IsSuccess)
            {
                return NotFound(result.ErrorCode);
            }
            return Ok(result.Data);
        }
        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto taskDto)
        {
            var result = await _taskService.CreateTask(taskDto);
            return CreatedAtAction(nameof(GetTaskById), new { id = result.Data.Id }, result.Data);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(Guid id, [FromBody] UpdateTaskDto taskDto)
        {
            var result = await _taskService.UpdateTask(id, taskDto);
            if (!result.IsSuccess)
            {
                return NotFound(result.ErrorCode);
            }
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTaskById(Guid id)
        {
            var result = await _taskService.DeleteTask(id);
            if (!result.IsSuccess)
            {
                return NotFound(result.ErrorCode);
            }
            return NoContent();
        }
    }
}
