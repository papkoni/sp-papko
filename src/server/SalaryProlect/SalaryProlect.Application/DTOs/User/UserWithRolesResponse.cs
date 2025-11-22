using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Application.DTOs.User;

public record UserWithRolesResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    bool Status,
    List<string> RoleNames);
