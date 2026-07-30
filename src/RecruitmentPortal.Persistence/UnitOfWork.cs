using System.Threading.Tasks;
using RecruitmentPortal.Domain.Entities;
using RecruitmentPortal.Persistence.Interfaces;
using RecruitmentPortal.Persistence.Repositories;

namespace RecruitmentPortal.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _db;
        public UnitOfWork(ApplicationDbContext db)
        {
            _db = db;
            Users = new GenericRepository<User>(_db);
            Jobs = new GenericRepository<Job>(_db);
            Applications = new GenericRepository<Domain.Entities.Application>(_db);
            RefreshTokens = new GenericRepository<RefreshToken>(_db);
            Interviews = new GenericRepository<Interview>(_db);
            Notifications = new GenericRepository<Notification>(_db);
            AuditLogs = new GenericRepository<AuditLog>(_db);
        }

        public IGenericRepository<User> Users { get; }
        public IGenericRepository<Job> Jobs { get; }
        public IGenericRepository<Domain.Entities.Application> Applications { get; }
        public IGenericRepository<RefreshToken> RefreshTokens { get; }
        public IGenericRepository<Interview> Interviews { get; }
        public IGenericRepository<Notification> Notifications { get; }
        public IGenericRepository<AuditLog> AuditLogs { get; }

        public async Task<int> CompleteAsync() => await _db.SaveChangesAsync();

        public void Dispose() => _db.Dispose();
    }
}
