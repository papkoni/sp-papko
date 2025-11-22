using System.ComponentModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalaryProlect.Application.Abstractions.Services;
using SalaryProlect.Application.DTOs.Salary;
using SalaryProlect.Application.DTOs.User;
using SalaryProlect.Application.Infrastructure.Authentication;
using SalaryProlect.Persistence.Enums;
using Swashbuckle.AspNetCore.Annotations;

namespace SalaryProlect.Presentation.Controllers;

[ApiController]
[Route("api/users")]
[SwaggerTag("Endpoints for managing users.")]
public class UserController(
    IUserService userService) : ControllerBase
{
    [HttpPost]
    [HasPermission(Permission.UserCreate)]
    [SwaggerOperation(
        Summary = "Create a new user",
        Description = "Creates a new user with the provided first name, last name, email, password, status, and role assignments.")]
    [SwaggerResponse(200, "Indicates that the user was created successfully.")]
    [SwaggerResponse(400, "The request body contains invalid user data (handles `ValidationException`).")]
    [SwaggerResponse(401, "Authentication failed (handles `UnauthorizedException`, `InvalidTokenException`).")]
    [SwaggerResponse(403, "Access is forbidden for the authenticated user (handles `ForbiddenException`).")]
    [SwaggerResponse(500, "An unexpected internal server error occurred.")]
    public async Task<IActionResult> CreateUser(
        [FromBody] CreateUserDto userDto, 
        CancellationToken cancellationToken)
    {
        await userService.CreateUserAsync(userDto, cancellationToken);
        return Ok("User created successfully");
    }

    [HttpGet]
    [HasPermission(Permission.UserReadAll)]
    [SwaggerOperation(
        Summary = "Get all users",
        Description = "Retrieves a list of all users in the system without their associated roles.")]
    [SwaggerResponse(200, "Successfully retrieved the list of users.", typeof(List<UserResponse>))]
    [SwaggerResponse(401, "Authentication failed (handles `UnauthorizedException`, `InvalidTokenException`).")]
    [SwaggerResponse(403, "Access is forbidden for the authenticated user (handles `ForbiddenException`).")]
    [SwaggerResponse(500, "An unexpected internal server error occurred.")]
    public async Task<ActionResult<List<UserResponse>>> GetAllUsers(CancellationToken cancellationToken)
    {
        var users = await userService.GetAllUsersAsync(cancellationToken);
        return Ok(users);
    }
    
    [HttpGet("with-roles")]
    [HasPermission(Permission.UserReadAll)]
    [SwaggerOperation(
        Summary = "Get all users with their roles",
        Description = "Retrieves a list of all users, including their assigned roles.")]
    [SwaggerResponse(200, "Successfully retrieved the list of users with roles.", typeof(List<UserWithRolesResponse>))]
    [SwaggerResponse(401, "Authentication failed (handles `UnauthorizedException`, `InvalidTokenException`).")]
    [SwaggerResponse(403, "Access is forbidden for the authenticated user (handles `ForbiddenException`).")]
    [SwaggerResponse(500, "An unexpected internal server error occurred.")]
    public async Task<ActionResult<List<UserWithRolesResponse>>> GetAllUsersWithRoles(CancellationToken cancellationToken)
    {
        var users = await userService.GetAllUsersWithRolesAsync(cancellationToken);
        return Ok(users);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(Permission.UserRead)]
    [SwaggerOperation(
        Summary = "Get a user by ID",
        Description = "Retrieves the details of a specific user by their unique identifier.")]
    [SwaggerResponse(200, "Successfully retrieved the user.", typeof(UserResponse))]
    [SwaggerResponse(401, "Authentication failed (handles `UnauthorizedException`, `InvalidTokenException`).")]
    [SwaggerResponse(403, "Access is forbidden for the authenticated user (handles `ForbiddenException`).")]
    [SwaggerResponse(404, "The user with the specified ID was not found (handles `NotFoundException`).")]
    [SwaggerResponse(500, "An unexpected internal server error occurred.")]
    public async Task<ActionResult<UserResponse>> GetUserById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var user = await userService.GetUserByIdAsync(id, cancellationToken);
        return Ok(user);
    }
    
    [HttpGet("{id:guid}/with-roles")]
    [HasPermission(Permission.UserRead)]
    [SwaggerOperation(
        Summary = "Get a user with roles by ID",
        Description = "Retrieves the details and role assignments of a specific user by their unique identifier.")]
    [SwaggerResponse(200, "Successfully retrieved the user with roles.", typeof(UserWithRolesResponse))]
    [SwaggerResponse(401, "Authentication failed (handles `UnauthorizedException`, `InvalidTokenException`).")]
    [SwaggerResponse(403, "Access is forbidden for the authenticated user (handles `ForbiddenException`).")]
    [SwaggerResponse(404, "The user with the specified ID was not found (handles `NotFoundException`).")]
    [SwaggerResponse(500, "An unexpected internal server error occurred.")]
    public async Task<ActionResult<UserWithRolesResponse>> GetUserWithRoleById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var user = await userService.GetUserWithRolesAsync(id, cancellationToken);
        return Ok(user);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(Permission.UserUpdate)]
    [SwaggerOperation(
        Summary = "Update a user",
        Description = "Updates the details and role assignments for an existing user identified by their ID.")]
    [SwaggerResponse(200, "The user was updated successfully.", typeof(UpdateUserDto))]
    [SwaggerResponse(400, "The request body contains invalid user data (handles `ValidationException`).")]
    [SwaggerResponse(401, "Authentication failed (handles `UnauthorizedException`, `InvalidTokenException`).")]
    [SwaggerResponse(403, "Access is forbidden for the authenticated user (handles `ForbiddenException`).")]
    [SwaggerResponse(404, "The user with the specified ID was not found (handles `NotFoundException`).")]
    [SwaggerResponse(500, "An unexpected internal server error occurred.")]
    public async Task<ActionResult<UpdateUserDto>> UpdateUser(
        [FromRoute] Guid id,
        [FromBody] UpdateUserDto userDto, 
        CancellationToken cancellationToken)
    {
        var user = await userService.UpdateUserAsync(id, userDto, cancellationToken);
        return Ok(user);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(Permission.UserDelete)]
    [SwaggerOperation(
        Summary = "Delete a user",
        Description = "Deletes a user from the system based on their unique identifier.")]
    [SwaggerResponse(200, "Indicates that the user was deleted successfully.")]
    [SwaggerResponse(401, "Authentication failed (handles `UnauthorizedException`, `InvalidTokenException`).")]
    [SwaggerResponse(403, "Access is forbidden for the authenticated user (handles `ForbiddenException`).")]
    [SwaggerResponse(404, "The user with the specified ID was not found (handles `NotFoundException`).")]
    [SwaggerResponse(500, "An unexpected internal server error occurred.")]
    public async Task<IActionResult> DeleteUser(
        Guid id, 
        CancellationToken cancellationToken)
    {
        await userService.DeleteUserAsync(id, cancellationToken);
        return Ok("User deleted successfully");
    }
}