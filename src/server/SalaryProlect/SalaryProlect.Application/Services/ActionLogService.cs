using FluentValidation;
using SalaryProlect.Application.Abstractions.Services;
using SalaryProlect.Persistence.Abstractions;
using SalaryProlect.Persistence.Abstractions.Repositories;
using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Application.Services;

public class ActionLogService(
    IUnitOfWork unitOfWork,
    IValidator<ActionLog> actionLogValidator): IActionLogService
{
    public async Task CreateActionLogAsync(
        Guid userId,
        string url,
        CancellationToken cancellationToken)
    {
        var newActionLog = new ActionLog(
            userId,
            url);
        
        var validationResult = await actionLogValidator.ValidateAsync(newActionLog, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errorMessages = string.Join(Environment.NewLine, validationResult.Errors);
            throw new ValidationException(errorMessages);
        }
        
        await unitOfWork.ActionLogRepository.CreateAsync(newActionLog, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}