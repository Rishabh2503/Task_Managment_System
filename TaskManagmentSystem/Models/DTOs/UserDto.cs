using System.ComponentModel.DataAnnotations;
using TaskManagmentSystem.Constants;

namespace TaskManagmentSystem.Models.DTOs;

public class CreateUserDto
{
    [Required(ErrorMessage = "Name is required")]
    [MinLength(AppConstants.UserNameMinLength, ErrorMessage = "Name must be at least 2 characters")]
    public string Name { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;
}

public class UserDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
