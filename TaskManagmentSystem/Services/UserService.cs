using TaskManagmentSystem.Constants;
using TaskManagmentSystem.Helpers;
using TaskManagmentSystem.Models;
using TaskManagmentSystem.Models.DTOs;
using TaskManagmentSystem.Repositories;

namespace TaskManagmentSystem.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        return user?.ToDto();
    }

    public async Task<PaginatedResult<UserDto>> GetAllAsync(int pageNumber, int pageSize)
    {
        pageNumber = pageNumber < 1 ? AppConstants.DefaultPageNumber : pageNumber;
        pageSize = pageSize < 1 ? AppConstants.DefaultPageSize : Math.Min(pageSize, AppConstants.MaxPageSize);

        var (users, totalCount) = await _userRepository.GetAllAsync(pageNumber, pageSize);
        
        return new PaginatedResult<UserDto>
        {
            Data = users.Select(u => u.ToDto()),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }

    public async Task<UserDto> CreateAsync(CreateUserDto createUserDto)
    {
        if (await _userRepository.EmailExistsAsync(createUserDto.Email))
        {
            throw new InvalidOperationException(ErrorMessages.EmailAlreadyExists);
        }

        var user = new User
        {
            Name = createUserDto.Name,
            Email = createUserDto.Email
        };

        var createdUser = await _userRepository.CreateAsync(user);
        return createdUser.ToDto();
    }
}
