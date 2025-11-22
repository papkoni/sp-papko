using FluentValidation;
using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Application.Validators.ActionLog;

public class ActionLogValidator : AbstractValidator<Persistence.Entities.ActionLog>
{
    public ActionLogValidator()
    {
        RuleFor(a => a.UserId)
            .NotEmpty().WithMessage("UserId is required.");

        RuleFor(a => a.Url)
            .NotEmpty().WithMessage("URL is required.")
            .Must(BeAValidUrl).WithMessage("URL must be a valid format.");
    }

    private bool BeAValidUrl(string url)
    {
        return Uri.TryCreate(url, UriKind.RelativeOrAbsolute, out var uri) &&
               !url.Any(c => char.IsWhiteSpace(c)); 
    }
}