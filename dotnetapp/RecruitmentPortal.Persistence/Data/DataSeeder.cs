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

            var admin = await _db.Users.FirstOrDefaultAsync(u => u.Username == "admin" || u.Email == "admin@portal.com");
            if (admin == null)
            {
                admin = new User
                {
                    UserId = Guid.NewGuid(),
                    Username = "admin",
                    Email = "admin@portal.com",
                    FirstName = "Super",
                    LastName = "Admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    PhoneNumber = string.Empty,
                    Role = Roles.SuperAdmin,
                    IsActive = true
                };
                await _db.Users.AddAsync(admin);
            }

            var recruiter = await _db.Users.FirstOrDefaultAsync(u => u.Username == "recruiter" || u.Email == "recruiter@portal.com");
            if (recruiter == null)
            {
                recruiter = new User
                {
                    UserId = Guid.NewGuid(),
                    Username = "recruiter",
                    Email = "recruiter@portal.com",
                    FirstName = "Default",
                    LastName = "Recruiter",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Recruiter@123"),
                    PhoneNumber = string.Empty,
                    Role = Roles.Recruiter,
                    IsActive = true
                };
                await _db.Users.AddAsync(recruiter);
            }
            else if (recruiter.Role != Roles.Recruiter)
            {
                recruiter.Role = Roles.Recruiter;
            }

            var recruiterProfile = await _db.RecruiterProfiles.FirstOrDefaultAsync(r => r.UserId == recruiter.UserId);
            if (recruiterProfile == null)
            {
                recruiterProfile = new RecruiterProfile
                {
                    RecruiterProfileId = Guid.NewGuid(),
                    UserId = recruiter.UserId,
                    CompanyName = "Seeded Recruiter Company",
                    CompanyWebsite = "https://example.com",
                    Designation = "Recruiter",
                    ApprovalStatus = RecruiterApprovalStatus.Approved
                };
                await _db.RecruiterProfiles.AddAsync(recruiterProfile);
            }
            else
            {
                recruiterProfile.CompanyName ??= "Seeded Recruiter Company";
                recruiterProfile.CompanyWebsite ??= "https://example.com";
                recruiterProfile.Designation ??= "Recruiter";
                recruiterProfile.ApprovalStatus = RecruiterApprovalStatus.Approved;
            }

            var candidate = await _db.Users.FirstOrDefaultAsync(u => u.Username == "candidate" || u.Email == "candidate@portal.com");
            if (candidate == null)
            {
                candidate = new User
                {
                    UserId = Guid.NewGuid(),
                    Username = "candidate",
                    Email = "candidate@portal.com",
                    FirstName = "Default",
                    LastName = "Candidate",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Candidate@123"),
                    PhoneNumber = string.Empty,
                    Role = Roles.Candidate,
                    IsActive = true
                };
                await _db.Users.AddAsync(candidate);
            }

            await _db.SaveChangesAsync();
        }
    }
}
