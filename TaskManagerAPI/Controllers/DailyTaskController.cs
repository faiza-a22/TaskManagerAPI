using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.Data;
using TaskManagerAPI.Models;
using TaskManagerAPI.Models.Entities;

namespace TaskManagerAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DailyTaskController : ControllerBase
    {
        private readonly AppDbContext dbContext;

        public DailyTaskController(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllTasks()
        {
            try
            {
                var allTasks = dbContext.Tasks.ToList();

                return Ok(new ApiResponse<List<DailyTask>>(allTasks));
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "An error occurred while retrieving tasks.");
            }
            
        }

        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetTaskById(Guid id)
        {
            try
            {
                var task = dbContext.Tasks.Find(id);

                if (task is null)
                
                    return NotFound(new ApiResponse<string>("Task not found", 404));
                
                return Ok(new ApiResponse<DailyTask>(task));
            }
            catch 
            {
                return StatusCode(500, new ApiResponse<string>("An error occurred while retrieving the task.", 500));
            }
            
        }

        [HttpPut("{id:guid}")]
        public IActionResult UpdateTask(Guid id, UpdateTaskDto updateTaskDto)
        {
            if (id == Guid.Empty || updateTaskDto == null)
                return BadRequest(new ApiResponse<string>("Invalid input", 400));

            try
            {
                var task = dbContext.Tasks.Find(id);

                if (task is null)
                {
                    return NotFound(new ApiResponse<string>("Task not found", 404));
                }

                task.Title = updateTaskDto.Title;
                task.Description = updateTaskDto.Description;
                task.IsCompleted = updateTaskDto.IsCompleted;
                task.Priority = updateTaskDto.Priority;
                task.Deadline = updateTaskDto.Deadline;

                dbContext.SaveChanges();
                return Ok(new ApiResponse<DailyTask>(task, "Task updated successfully"));
            }
            catch
            {
                return StatusCode(500, new ApiResponse<string>("An error occurred while updating the task.", 500));
            }
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)] 
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public IActionResult AddTask(AddTaskDto addTaskDto)
        {
            try
            {
                var taskEntity = new DailyTask()
                {
                    Id = addTaskDto.Id,
                    Title = addTaskDto.Title,
                    Description = addTaskDto.Description,
                    IsCompleted = addTaskDto.IsCompleted,
                    Priority = addTaskDto.Priority,
                    Deadline = addTaskDto.Deadline
                };

                dbContext.Tasks.Add(taskEntity);
                dbContext.SaveChanges();

                return CreatedAtAction(nameof(GetTaskById), new { id = taskEntity.Id }, new ApiResponse<DailyTask>(taskEntity, "Task created successfully", 201));
            }
            catch
            {
                return StatusCode(500, new ApiResponse<string>("An error occurred while creating the task.", 500));

            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteTask(Guid id)
        {
            try
            {
                var task = await dbContext.Tasks.FindAsync(id);
                if (task == null)
                    return NotFound(new ApiResponse<string>("Task not found", 404));

                dbContext.Tasks.Remove(task);
                await dbContext.SaveChangesAsync();

                return Ok(new ApiResponse<string>("Task deleted successfully", 200));
            }
            catch
            {
                return StatusCode(500, new ApiResponse<string>("An error occurred while deleting the task.", 500));
            };
            
        }
    }
}
