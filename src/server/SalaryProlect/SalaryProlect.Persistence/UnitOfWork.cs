using SalaryProlect.Persistence.Abstractions;
using SalaryProlect.Persistence.Abstractions.Repositories;

namespace SalaryProlect.Persistence
{
    public class UnitOfWork: IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(
            AppDbContext context,
            IUserRepository userRepository,
            IRefreshTokenRepository refreshTokenRepository,
            IActionLogRepository actionLogRepository,
            ISalaryCriteriaRepository salaryCriteriaRepository,
            IRoleRepository roleRepository,
            IRoleUserRepository  roleUserRepository,
            IEmailVerificationTokenRepository  emailVerificationTokenRepository)
        {
            _context = context;
            RoleRepository = roleRepository;
            UserRepository = userRepository;
            RefreshTokenRepository = refreshTokenRepository;
            ActionLogRepository = actionLogRepository;
            SalaryCriteriaRepository = salaryCriteriaRepository;
            RoleUserRepository = roleUserRepository;
            EmailVerificationTokenRepository = emailVerificationTokenRepository;
        }

        public IRoleRepository RoleRepository { get; }
        public IRoleUserRepository RoleUserRepository { get; }
        public IUserRepository UserRepository { get; }
        public IRefreshTokenRepository RefreshTokenRepository { get; }
        public IActionLogRepository ActionLogRepository { get; }
        public ISalaryCriteriaRepository SalaryCriteriaRepository { get; }
        public IEmailVerificationTokenRepository  EmailVerificationTokenRepository { get; }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
