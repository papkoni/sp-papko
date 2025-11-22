using SalaryProlect.Persistence.Enums;
using System.Text.Json.Serialization;

namespace SalaryProlect.Application.DTOs.User;

public record CreateUserDto(
    string FirstName,
    string LastName, 
    string Email,
    string Password,
    bool Status,
    List<string> RoleNames);