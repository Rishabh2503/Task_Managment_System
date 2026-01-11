using TaskManagmentSystem.Models;

namespace TaskManagmentSystem.Repositories;

public interface ITaskRepository
{
    Task<TaskItem?> GetByIdAsync(int id);
    Task<(IEnumerable<TaskItem> Tasks, int TotalCount)> GetAllAsync(
        int pageNumber, 
        int pageSize, 
        Models.TaskStatus? status = null, 
        Models.TaskPriority? priority = null, 
        int? assignedToId = null);
    Task<TaskItem> CreateAsync(TaskItem task);
    Task<TaskItem> UpdateAsync(TaskItem task);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
