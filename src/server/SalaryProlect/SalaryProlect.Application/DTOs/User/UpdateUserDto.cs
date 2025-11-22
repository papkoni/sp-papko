using System.Text.Json.Serialization;
using SalaryProlect.Persistence.Enums;

namespace SalaryProlect.Application.DTOs.User;

public record UpdateUserDto(
    string FirstName,
    string LastName, 
    string Email,
    bool Status,
    List<string> RoleNames);