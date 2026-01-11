using TaskManagmentSystem.Constants;
using TaskManagmentSystem.Helpers;
using TaskManagmentSystem.Models;
using TaskManagmentSystem.Models.DTOs;
using TaskManagmentSystem.Repositories;

namespace TaskManagmentSystem.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly IUserRepository _userRepository;

    public TaskService(ITaskRepository taskRepository, IUserRepository userRepository)
    {
        _taskRepository = taskRepository;
        _userRepository = userRepository;
    }

    public async Task<TaskDto?> GetByIdAsync(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        return task?.ToDto();
    }

    public async Task<PaginatedResult<TaskDto>> GetAllAsync(
        int pageNumber, 
        int pageSize, 
        Models.TaskStatus? status = null, 
        Models.TaskPriority? priority = null, 
        int? assignedToId = null)
    {
        pageNumber = pageNumber < 1 ? AppConstants.DefaultPageNumber : pageNumber;
        pageSize = pageSize < 1 ? AppConstants.DefaultPageSize : Math.Min(pageSize, AppConstants.MaxPageSize);

        var (tasks, totalCount) = await _taskRepository.GetAllAsync(pageNumber, pageSize, status, priority, assignedToId);
        
        return new PaginatedResult<TaskDto>
        {
            Data = tasks.Select(t => t.ToDto()),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }

    public async Task<TaskDto> CreateAsync(CreateTaskDto createTaskDto)
    {
        if (createTaskDto.AssignedToId.HasValue)
        {
            var userExists = await _userRepository.GetByIdAsync(createTaskDto.AssignedToId.Value);
            if (userExists == null)
            {
                throw new InvalidOperationException(ErrorMessages.UserNotFound);
            }
        }

        var task = new TaskItem
        {
            Title = createTaskDto.Title,
            Description = createTaskDto.Description,
            Status = createTaskDto.Status,
            Priority = createTaskDto.Priority,
            DueDate = createTaskDto.DueDate,
            AssignedToId = createTaskDto.AssignedToId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var createdTask = await _taskRepository.CreateAsync(task);
        return createdTask.ToDto();
    }

    public async Task<TaskDto> UpdateAsync(int id, UpdateTaskDto updateTaskDto)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task == null)
        {
            throw new InvalidOperationException(ErrorMessages.TaskNotFound);
        }

        if (updateTaskDto.AssignedToId.HasValue)
        {
            var userExists = await _userRepository.GetByIdAsync(updateTaskDto.AssignedToId.Value);
            if (userExists == null)
            {
                throw new InvalidOperationException(ErrorMessages.UserNotFound);
            }
        }

        task.Title = updateTaskDto.Title;
        task.Description = updateTaskDto.Description;
        task.Status = updateTaskDto.Status;
        task.Priority = updateTaskDto.Priority;
        task.DueDate = updateTaskDto.DueDate;
        task.AssignedToId = updateTaskDto.AssignedToId;

        var updatedTask = await _taskRepository.UpdateAsync(task);
        return updatedTask.ToDto();
    }

    public async Task<TaskDto> UpdateStatusAsync(int id, Models.TaskStatus status)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task == null)
        {
            throw new InvalidOperationException(ErrorMessages.TaskNotFound);
        }

        task.Status = status;
        var updatedTask = await _taskRepository.UpdateAsync(task);
        return updatedTask.ToDto();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var exists = await _taskRepository.ExistsAsync(id);
        if (!exists)
        {
            throw new InvalidOperationException(ErrorMessages.TaskNotFound);
        }

        return await _taskRepository.DeleteAsync(id);
    }
}
