using System;
using System.Threading.Tasks;
using RecruitmentPortal.Domain.Entities;
using RecruitmentPortal.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace RecruitmentPortal.Persistence.Data
{
    public class DataSeeder
    {
        private readonly ApplicationDbContext _db;
        public DataSeeder(ApplicationDbContext db) => _db = db;

        public async Task SeedAsync()
        {
            await _db.Database.MigrateAsync();

            if (await _db.Users.AnyAsync()) return;

            var admin = new User
            {
                UserId = Guid.NewGuid(),
                Username = "admin",
                Email = "admin@portal.com",
                FirstName = "Super",
                LastName = "Admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                PhoneNumber = string.Empty,
                Role = "SuperAdmin",
                IsActive = true
            };

            var recruiter = new User
            {
                UserId = Guid.NewGuid(),
                Username = "recruiter",
                Email = "recruiter@portal.com",
                FirstName = "Default",
                LastName = "Recruiter",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Recruiter@123"),
                PhoneNumber = string.Empty,
                Role = "Recruiter",
                IsActive = true
            };

            var recruiterProfile = new RecruiterProfile
            {
                RecruiterProfileId = Guid.NewGuid(),
                UserId = recruiter.UserId,
                CompanyName = "Seeded Recruiter Company",
                CompanyWebsite = "https://example.com",
                Designation = "Recruiter",
                ApprovalStatus = RecruiterApprovalStatus.Approved
            };

            var candidate = new User
            {
                UserId = Guid.NewGuid(),
                Username = "candidate",
                Email = "candidate@portal.com",
                FirstName = "Default",
                LastName = "Candidate",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Candidate@123"),
                PhoneNumber = string.Empty,
                Role = "Candidate",
                IsActive = true
            };

            Console.WriteLine($"Seeding users: admin.PhoneNumber={admin.PhoneNumber}, recruiter.PhoneNumber={recruiter.PhoneNumber}, candidate.PhoneNumber={candidate.PhoneNumber}");

            await _db.Users.AddRangeAsync(admin, recruiter, candidate);
            await _db.RecruiterProfiles.AddAsync(recruiterProfile);
            await _db.SaveChangesAsync();
        }
    }
}
