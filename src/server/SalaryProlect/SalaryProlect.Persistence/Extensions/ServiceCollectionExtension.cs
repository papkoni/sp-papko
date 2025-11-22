using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SalaryProlect.Persistence.Abstractions;
using SalaryProlect.Persistence.Abstractions.Repositories;
using SalaryProlect.Persistence.Repositories;

namespace SalaryProlect.Persistence.Extensions;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING") 
                               ?? configuration.GetConnectionString(nameof(AppDbContext));

        services.AddDbContextPool<AppDbContext>(
            options =>
            {
                options.UseSqlServer(connectionString);
            },
            128);
        
        services.AddScoped<IAppDbContext, AppDbContext>(); 
        services.AddScoped<IUserRepository, UserRepository>(); 
        services.AddScoped<IActionLogRepository, ActionLogRepository>();
        services.AddScoped<ISalaryCriteriaRepository, SalaryCriteriaRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IRoleUserRepository, RoleUserRepository>();
        services.AddScoped<IEmailVerificationTokenRepository, EmailVerificationTokenRepository>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}