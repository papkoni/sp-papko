using FluentValidation;
using Mapster;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SalaryProlect.Application.Abstractions.Authentication;
using SalaryProlect.Application.Abstractions.Security;
using SalaryProlect.Application.Abstractions.Services;
using SalaryProlect.Application.DTOs.User;
using SalaryProlect.Application.Infrastructure.Authentication;
using SalaryProlect.Application.Infrastructure.Security;
using SalaryProlect.Application.Services;
using SalaryProlect.Application.Validators.User;
using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Application.Extensions;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IActionLogService, ActionLogService>();
        services.AddScoped<ISalaryService, SalaryService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IJwtProvider, JwtProvider>();

        services.AddMapster(); 
        TypeAdapterConfig<UpdateUserDto, User>
            .NewConfig()
            .IgnoreNullValues(true);
        
        services.Configure<JwtOptions>(configuration.GetSection(nameof(JwtOptions)));
        
        services.AddValidatorsFromAssemblyContaining<CreateUserRequestValidator>();

        services
            .AddFluentEmail(configuration["Email:SenderEmail"])
            .AddSmtpSender(configuration["Email:Host"], configuration.GetValue<int>("Email:Port"), configuration["Email:SenderEmail"], configuration["Email:Password"] );
        
        return services;
    }
}