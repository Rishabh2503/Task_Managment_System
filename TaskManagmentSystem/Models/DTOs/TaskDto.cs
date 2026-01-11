using System.ComponentModel.DataAnnotations;
using TaskManagmentSystem.Constants;

namespace TaskManagmentSystem.Models.DTOs;

public class CreateTaskDto
{
    [Required(ErrorMessage = "Title is required")]
    [StringLength(AppConstants.TaskTitleMaxLength, MinimumLength = AppConstants.TaskTitleMinLength, 
        ErrorMessage = "Title must be between 3 and 100 characters")]
    public string Title { get; set; } = string.Empty;
    
    [StringLength(AppConstants.TaskDescriptionMaxLength, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; }
    
    public TaskStatus Status { get; set; } = TaskStatus.TODO;
    
    public TaskPriority Priority { get; set; } = TaskPriority.MEDIUM;
    
    public DateTime? DueDate { get; set; }
    
    public int? AssignedToId { get; set; }
}

public class UpdateTaskDto
{
    [Required(ErrorMessage = "Title is required")]
    [StringLength(AppConstants.TaskTitleMaxLength, MinimumLength = AppConstants.TaskTitleMinLength, 
        ErrorMessage = "Title must be between 3 and 100 characters")]
    public string Title { get; set; } = string.Empty;
    
    [StringLength(AppConstants.TaskDescriptionMaxLength, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; }
    
    public TaskStatus Status { get; set; }
    
    public TaskPriority Priority { get; set; }
    
    public DateTime? DueDate { get; set; }
    
    public int? AssignedToId { get; set; }
}

public class UpdateTaskStatusDto
{
    [Required(ErrorMessage = "Status is required")]
    public TaskStatus Status { get; set; }
}

public class TaskDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskStatus Status { get; set; }
    public TaskPriority Priority { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int? AssignedToId { get; set; }
    public string? AssignedToName { get; set; }
}
