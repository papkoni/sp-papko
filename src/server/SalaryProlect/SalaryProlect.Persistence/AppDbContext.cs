using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SalaryProlect.Persistence.Abstractions;
using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options):
    DbContext(options), IAppDbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<ActionLog> ActionLogs { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<SalaryCriteria> SalaryCriteria { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<RoleUser> RoleUsers { get; set; }
    public DbSet<EmailVerificationToken> EmailVerificationTokens { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(modelBuilder);
    }
}
