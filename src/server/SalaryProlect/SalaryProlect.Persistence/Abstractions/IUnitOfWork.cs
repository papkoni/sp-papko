using SalaryProlect.Persistence.Abstractions.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalaryProlect.Persistence.Abstractions
{
    public interface IUnitOfWork
    {
        IUserRepository UserRepository { get; }
        IRefreshTokenRepository RefreshTokenRepository { get; }
        IActionLogRepository ActionLogRepository { get; }
        ISalaryCriteriaRepository SalaryCriteriaRepository { get; }
        IRoleRepository RoleRepository { get; }
        IRoleUserRepository RoleUserRepository { get; }
        IEmailVerificationTokenRepository  EmailVerificationTokenRepository { get; }
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
