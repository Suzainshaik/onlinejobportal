using Microsoft.EntityFrameworkCore;
using RecruitmentPortal.Domain.Entities;

namespace RecruitmentPortal.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<CandidateProfile> CandidateProfiles { get; set; } = null!;
        public DbSet<RecruiterProfile> RecruiterProfiles { get; set; } = null!;
        public DbSet<Job> Jobs { get; set; } = null!;
        public DbSet<Domain.Entities.Application> Applications { get; set; } = null!;
        public DbSet<Interview> Interviews { get; set; } = null!;
        public DbSet<Notification> Notifications { get; set; } = null!;
        public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
        public DbSet<AuditLog> AuditLogs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>().HasKey(u => u.UserId);
            modelBuilder.Entity<Job>().HasKey(j => j.JobId);
            modelBuilder.Entity<Domain.Entities.Application>().HasKey(a => a.ApplicationId);
            modelBuilder.Entity<RefreshToken>().HasKey(r => r.RefreshTokenId);

            // Configure decimal precision to avoid silent truncation warnings
            modelBuilder.Entity<CandidateProfile>()
                .Property(c => c.ExperienceYears)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Job>()
                .Property(j => j.SalaryMin)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Job>()
                .Property(j => j.SalaryMax)
                .HasPrecision(18, 2);
        }
    }
}
