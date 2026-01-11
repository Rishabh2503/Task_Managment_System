using TaskManagmentSystem.Models;

namespace TaskManagmentSystem.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<(IEnumerable<User> Users, int TotalCount)> GetAllAsync(int pageNumber, int pageSize);
    Task<User> CreateAsync(User user);
    Task<bool> EmailExistsAsync(string email);
}
