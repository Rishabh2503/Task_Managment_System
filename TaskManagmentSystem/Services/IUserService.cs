using TaskManagmentSystem.Models.DTOs;

namespace TaskManagmentSystem.Services;

public interface IUserService
{
    Task<UserDto?> GetByIdAsync(int id);
    Task<PaginatedResult<UserDto>> GetAllAsync(int pageNumber, int pageSize);
    Task<UserDto> CreateAsync(CreateUserDto createUserDto);
}
