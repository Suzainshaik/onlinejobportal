using System;
using System.Threading.Tasks;
using RecruitmentPortal.Domain.Entities;

namespace RecruitmentPortal.Persistence.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<User> Users { get; }
        IGenericRepository<Job> Jobs { get; }
        IGenericRepository<Domain.Entities.Application> Applications { get; }
        IGenericRepository<RefreshToken> RefreshTokens { get; }
        IGenericRepository<Interview> Interviews { get; }
        IGenericRepository<Notification> Notifications { get; }
        IGenericRepository<AuditLog> AuditLogs { get; }
        Task<int> CompleteAsync();
    }
}
