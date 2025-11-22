using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SalaryProlect.Persistence.Abstractions.Repositories;

namespace SalaryProlect.Persistence.Abstractions;

public interface IAppDbContext
{
    DbSet<T> Set<T>() where T : class;
}