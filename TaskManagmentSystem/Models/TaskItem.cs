using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManagmentSystem.Models;

public class TaskItem
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Description { get; set; }
    
    public TaskStatus Status { get; set; } = TaskStatus.TODO;
    
    public TaskPriority Priority { get; set; } = TaskPriority.MEDIUM;
    
    public DateTime? DueDate { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    public DateTime UpdatedAt { get; set; }
    
    public int? AssignedToId { get; set; }
    
    [ForeignKey(nameof(AssignedToId))]
    public User? AssignedTo { get; set; }
}
