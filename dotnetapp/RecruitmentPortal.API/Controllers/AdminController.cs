using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecruitmentPortal.Domain.Entities;
using RecruitmentPortal.Domain.Enums;
using RecruitmentPortal.Persistence;

namespace RecruitmentPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = Roles.SuperAdmin)]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public AdminController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet("pending-recruiters")]
        public async Task<IActionResult> GetPendingRecruiters()
        {
            var requests = await _db.RecruiterProfiles
                .Where(r => r.ApprovalStatus == RecruiterApprovalStatus.Pending)
                .Join(_db.Users,
                    profile => profile.UserId,
                    user => user.UserId,
                    (profile, user) => new
                    {
                        user.UserId,
                        user.Username,
                        user.Email,
                        user.FirstName,
                        user.LastName,
                        profile.ApprovalStatus
                    })
                .ToListAsync();

            return Ok(requests);
        }

        [HttpPost("approve-recruiter/{userId}")]
        public async Task<IActionResult> ApproveRecruiter(Guid userId)
        {
            var profiles = await _db.RecruiterProfiles.Where(r => r.UserId == userId).ToListAsync();
            var user = await _db.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (!profiles.Any() || user == null) return NotFound();

            foreach (var profile in profiles)
            {
                profile.ApprovalStatus = RecruiterApprovalStatus.Approved;
            }

            user.Role = Roles.Recruiter;
            await _db.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("reject-recruiter/{userId}")]
        public async Task<IActionResult> RejectRecruiter(Guid userId)
        {
            var profiles = await _db.RecruiterProfiles.Where(r => r.UserId == userId).ToListAsync();
            if (!profiles.Any()) return NotFound();

            foreach (var profile in profiles)
            {
                profile.ApprovalStatus = RecruiterApprovalStatus.Rejected;
            }

            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
