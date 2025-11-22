using FluentValidation;
using Mapster;
using SalaryProlect.Application.Abstractions.Security;
using SalaryProlect.Application.Abstractions.Services;
using SalaryProlect.Application.DTOs.User;
using SalaryProlect.Application.Exceptions;
using SalaryProlect.Persistence.Abstractions;
using SalaryProlect.Persistence.Abstractions.Repositories;
using SalaryProlect.Persistence.Entities;
using ValidationException = System.ComponentModel.DataAnnotations.ValidationException;

namespace SalaryProlect.Application.Services;

public class UserService(
    IUnitOfWork unitOfWork,
    IValidator<CreateUserDto> createUserValidator,
    IValidator<UpdateUserDto> updateUserValidator,
    IPasswordHasher passwordHasher): IUserService
{
    public async Task CreateUserAsync(
        CreateUserDto userDto,
        CancellationToken cancellationToken)
    {
        var validationResult = await createUserValidator.ValidateAsync(userDto, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errorDetails = validationResult.Errors
                .Select(e => $"Property: {e.PropertyName}, " +
                             $"Error: {e.ErrorMessage}, " +
                             $"Attempted Value: {e.AttemptedValue ?? "null"}")
                .ToList();

            var errorMessage = string.Join(Environment.NewLine, errorDetails);

            throw new ValidationException(errorMessage);
        }
        
        var hashedPassword = passwordHasher.Generate(userDto.Password);
        
        var newUser = new User(
            userDto.FirstName, 
            userDto.LastName,
            userDto.Email, 
            hashedPassword,
            userDto.Status);

        await unitOfWork.UserRepository.CreateAsync(newUser, cancellationToken);
        
        var existingRolesForUser = await unitOfWork.RoleRepository
            .GetRolesByNameAsync(
                userDto.RoleNames,
                cancellationToken);

        foreach (var role in existingRolesForUser)
        {
            var newRoleUser = new RoleUser(role.Id, newUser.Id);
            await unitOfWork.RoleUserRepository.CreateAsync(newRoleUser, cancellationToken);
        }
        
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
    
    public async Task<List<UserResponse>> GetAllUsersAsync(CancellationToken cancellationToken)
    {
        var existingUsers = await unitOfWork.UserRepository.GetAllAsync(cancellationToken);
       
        return existingUsers.Select(user => user.Adapt<UserResponse>()).ToList();
    }
    
    public async Task<List<UserWithRolesResponse>> GetAllUsersWithRolesAsync(CancellationToken cancellationToken)
    {
        var existingUsers = await unitOfWork.UserRepository.GetAllUsersWithRolesAsync(cancellationToken);
       
        return existingUsers.Select(user => new UserWithRolesResponse(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email,
            user.Status,
            user.RoleUsers.Select(roleUser => roleUser.Role.Name).ToList()
        )).ToList();
    }
    
    public async Task<UserResponse> GetUserByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var existingUser = await unitOfWork.UserRepository.GetByIdAsync(
                   id, 
                   cancellationToken)
               ?? throw new NotFoundException($"User with id {id} doesn't exist");
        
        return existingUser.Adapt<UserResponse>();
    }
    
    public async Task<UserWithRolesResponse> GetUserWithRolesAsync(Guid id, CancellationToken cancellationToken)
    {
        var existingUser = await unitOfWork.UserRepository.GetUserWithRolesAsync(
                               id, 
                               cancellationToken)
                           ?? throw new NotFoundException($"User with id {id} doesn't exist");

        return new UserWithRolesResponse(
            existingUser.Id,
            existingUser.FirstName,
            existingUser.LastName,
            existingUser.Email,
            existingUser.Status,
            existingUser.RoleUsers.Select(roleUser => roleUser.Role.Name).ToList());
    }
    
    public async Task<UpdateUserDto> UpdateUserAsync(
    Guid id,
    UpdateUserDto userDto,
    CancellationToken cancellationToken)
    {
        var validationResult = await updateUserValidator.ValidateAsync(userDto, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errorMessages = string.Join(Environment.NewLine, validationResult.Errors);
            throw new ValidationException(errorMessages);
        }

        var existingUser = await unitOfWork.UserRepository.GetByIdAsync(id, cancellationToken)
                           ?? throw new NotFoundException($"User with id {id} doesn't exist");

        userDto.Adapt(existingUser);
        unitOfWork.UserRepository.Update(existingUser);

        var currentRoleUsers = await unitOfWork.RoleUserRepository
            .GetRolesByUserIdAsync(
                existingUser.Id, 
                cancellationToken);
        var newRoles = await unitOfWork.RoleRepository
            .GetRolesByNameAsync(
                userDto.RoleNames, 
                cancellationToken);

        var currentRoleIds = currentRoleUsers.Select(r => r.RoleId).ToList();
        var newRoleIds = newRoles.Select(r => r.Id).ToList();

        var rolesToRemove = currentRoleUsers
            .Where(r => !newRoleIds.Contains(r.RoleId)).ToList();
        var rolesToAdd = newRoles
            .Where(r => !currentRoleIds.Contains(r.Id)).ToList();

        foreach (var roleUser in rolesToRemove)
        {
            unitOfWork.RoleUserRepository.Delete(roleUser);
        }

        foreach (var role in rolesToAdd)
        {
            var newRoleUser = new RoleUser(role.Id, existingUser.Id);
            await unitOfWork.RoleUserRepository.CreateAsync(newRoleUser, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new UpdateUserDto(
            existingUser.FirstName,
            existingUser.LastName,
            existingUser.Email,
            existingUser.Status,
            userDto.RoleNames); 
    }
    
    public async Task DeleteUserAsync(Guid id, CancellationToken cancellationToken)
    {
        var existingUser = await unitOfWork.UserRepository.GetByIdAsync(
                               id,
                               cancellationToken) 
                           ?? throw new NotFoundException($"User with id {id} doesn't exists");
        unitOfWork.UserRepository.Delete(existingUser);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}