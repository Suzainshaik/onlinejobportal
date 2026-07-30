using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecruitmentPortal.Domain.Enums;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        private readonly MediatR.IMediator _mediator;
        public DashboardController(IUnitOfWork uow, MediatR.IMediator mediator)
        {
            _uow = uow;
            _mediator = mediator;
        }

        [Authorize(Roles = Roles.SuperAdmin)]
        [HttpGet("admin")]
        public async Task<IActionResult> Admin()
        {
            var result = await _mediator.Send(new RecruitmentPortal.API.CQRS.Dashboard.GetAdminDashboardQuery());
            return Ok(result);
        }

        [Authorize(Roles = Roles.Recruiter)]
        [HttpGet("recruiter")]
        public async Task<IActionResult> Recruiter()
        {
            var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
            var jobs = (await _uow.Jobs.GetAllAsync()).Where(j => j.RecruiterId == userId);
            var apps = (await _uow.Applications.GetAllAsync()).Where(a => jobs.Any(j => j.JobId == a.JobId));
            var result = new
            {
                ActiveJobs = jobs.Count(j => j.Status == JobStatus.Open),
                ClosedJobs = jobs.Count(j => j.Status == JobStatus.Closed),
                Applications = apps.Count()
            };
            return Ok(result);
        }

        [Authorize(Roles = Roles.Candidate)]
        [HttpGet("candidate")]
        public async Task<IActionResult> Candidate()
        {
            var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
            var apps = (await _uow.Applications.GetAllAsync()).Where(a => a.CandidateId == userId);
            var result = new
            {
                AppliedJobs = apps.Count(),
                InterviewsScheduled = (await _uow.Interviews.GetAllAsync()).Count(i => apps.Any(a => a.ApplicationId == i.ApplicationId))
            };
            return Ok(result);
        }
    }
}
