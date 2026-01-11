using Microsoft.AspNetCore.Mvc;
using TaskManagmentSystem.Constants;
using TaskManagmentSystem.Models;
using TaskManagmentSystem.Models.DTOs;
using TaskManagmentSystem.Services;

namespace TaskManagmentSystem.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto createTaskDto)
    {
        try
        {
            var task = await _taskService.CreateAsync(createTaskDto);
            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
        }
        catch (InvalidOperationException ex) when (ex.Message == ErrorMessages.UserNotFound)
        {
            return BadRequest(new ErrorResponse { Message = ex.Message });
        }
    }

    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResult<TaskDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTasks(
        [FromQuery] int pageNumber = AppConstants.DefaultPageNumber,
        [FromQuery] int pageSize = AppConstants.DefaultPageSize,
        [FromQuery] Models.TaskStatus? status = null,
        [FromQuery] Models.TaskPriority? priority = null,
        [FromQuery] int? assignedToId = null)
    {
        var result = await _taskService.GetAllAsync(pageNumber, pageSize, status, priority, assignedToId);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTask(int id)
    {
        var task = await _taskService.GetByIdAsync(id);
        if (task == null)
        {
            return NotFound(new ErrorResponse { Message = ErrorMessages.TaskNotFound });
        }
        
        return Ok(task);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTask(int id, [FromBody] UpdateTaskDto updateTaskDto)
    {
        try
        {
            var task = await _taskService.UpdateAsync(id, updateTaskDto);
            return Ok(task);
        }
        catch (InvalidOperationException ex) when (ex.Message == ErrorMessages.TaskNotFound)
        {
            return NotFound(new ErrorResponse { Message = ex.Message });
        }
        catch (InvalidOperationException ex) when (ex.Message == ErrorMessages.UserNotFound)
        {
            return BadRequest(new ErrorResponse { Message = ex.Message });
        }
    }

    [HttpPatch("{id}/status")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTaskStatus(int id, [FromBody] UpdateTaskStatusDto updateStatusDto)
    {
        try
        {
            var task = await _taskService.UpdateStatusAsync(id, updateStatusDto.Status);
            return Ok(task);
        }
        catch (InvalidOperationException ex) when (ex.Message == ErrorMessages.TaskNotFound)
        {
            return NotFound(new ErrorResponse { Message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTask(int id)
    {
        try
        {
            await _taskService.DeleteAsync(id);
            return NoContent();
        }
        catch (InvalidOperationException ex) when (ex.Message == ErrorMessages.TaskNotFound)
        {
            return NotFound(new ErrorResponse { Message = ex.Message });
        }
    }
}
