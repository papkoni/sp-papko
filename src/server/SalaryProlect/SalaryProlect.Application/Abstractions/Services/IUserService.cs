using SalaryProlect.Application.DTOs.User;
using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Application.Abstractions.Services;

public interface IUserService
{
    Task CreateUserAsync(
        CreateUserDto userDto,
        CancellationToken cancellationToken);
    Task<List<UserResponse>> GetAllUsersAsync(CancellationToken cancellationToken);
    Task<UserResponse> GetUserByIdAsync(
        Guid id, 
        CancellationToken cancellationToken);
    Task<UpdateUserDto> UpdateUserAsync(
        Guid id,
        UpdateUserDto updateUserDto,
        CancellationToken cancellationToken);
    Task DeleteUserAsync(
        Guid id,
        CancellationToken cancellationToken);
    Task<UserWithRolesResponse> GetUserWithRolesAsync(Guid id, CancellationToken cancellationToken);
    Task<List<UserWithRolesResponse>> GetAllUsersWithRolesAsync(CancellationToken cancellationToken);

}