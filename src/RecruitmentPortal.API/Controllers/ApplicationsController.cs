using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecruitmentPortal.Domain.Entities;
using RecruitmentPortal.Domain.Enums;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicationsController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public ApplicationsController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        [Authorize(Roles = Roles.Candidate)]
        [HttpPost]
        public async Task<IActionResult> Apply([FromBody] Domain.Entities.Application model)
        {
            // Business rules: candidate cannot apply twice; closed jobs cannot accept
            var job = await _uow.Jobs.GetByIdAsync(model.JobId);
            if (job == null) return NotFound("Job not found");
            if (job.Status == JobStatus.Closed) return BadRequest("Job is closed");

            var existing = (await _uow.Applications.GetAllAsync()).FirstOrDefault(a => a.JobId == model.JobId && a.CandidateId == model.CandidateId);
            if (existing != null) return BadRequest("Already applied");

            model.ApplicationId = Guid.NewGuid();
            model.AppliedOn = DateTime.UtcNow;
            model.Status = ApplicationStatus.Pending;
            await _uow.Applications.AddAsync(model);
            await _uow.CompleteAsync();
            return CreatedAtAction(nameof(Get), new { id = model.ApplicationId }, model);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var app = await _uow.Applications.GetByIdAsync(id);
            if (app == null) return NotFound();
            return Ok(app);
        }
    }
}
