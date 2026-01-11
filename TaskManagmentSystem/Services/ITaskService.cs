using TaskManagmentSystem.Models;
using TaskManagmentSystem.Models.DTOs;

namespace TaskManagmentSystem.Services;

public interface ITaskService
{
    Task<TaskDto?> GetByIdAsync(int id);
    Task<PaginatedResult<TaskDto>> GetAllAsync(
        int pageNumber, 
        int pageSize, 
        Models.TaskStatus? status = null, 
        Models.TaskPriority? priority = null, 
        int? assignedToId = null);
    Task<TaskDto> CreateAsync(CreateTaskDto createTaskDto);
    Task<TaskDto> UpdateAsync(int id, UpdateTaskDto updateTaskDto);
    Task<TaskDto> UpdateStatusAsync(int id, Models.TaskStatus status);
    Task<bool> DeleteAsync(int id);
}
