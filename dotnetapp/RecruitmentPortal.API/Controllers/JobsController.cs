using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecruitmentPortal.API.Profiles;
using RecruitmentPortal.Domain.Entities;
using RecruitmentPortal.Domain.Enums;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobsController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        private readonly MediatR.IMediator _mediator;

        public JobsController(IUnitOfWork uow, MediatR.IMediator mediator)
        {
            _uow = uow;
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string search = null, [FromQuery] string status = null, [FromQuery] string location = null)
        {
            var result = await _mediator.Send(new RecruitmentPortal.API.CQRS.Jobs.GetJobsQuery(page, pageSize, search, status, location));
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var dto = await _mediator.Send(new RecruitmentPortal.API.CQRS.Jobs.GetJobByIdQuery(id));
            if (dto == null) return NotFound();
            return Ok(dto);
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userIdClaim))
                throw new InvalidOperationException("User id claim missing");
            return Guid.Parse(userIdClaim);
        }

        private bool IsCurrentUserRecruiter()
        {
            return User.IsInRole(Roles.Recruiter);
        }

        [Authorize(Roles = Roles.Recruiter + "," + Roles.SuperAdmin)]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] JobDto model)
        {
            var userId = GetCurrentUserId();
            var recruiterId = User.IsInRole(Roles.SuperAdmin) && model.RecruiterId != Guid.Empty ? model.RecruiterId : userId;
            var dto = new JobDto(model.JobId, recruiterId, model.Title, model.Description, model.Status ?? JobStatus.Open, model.Location, model.EmploymentType);
            var created = await _mediator.Send(new RecruitmentPortal.API.CQRS.Jobs.CreateJobCommand(dto));
            return CreatedAtAction(nameof(Get), new { id = created.JobId }, created);
        }

        [Authorize(Roles = Roles.Recruiter + "," + Roles.SuperAdmin)]
        [HttpGet("mine")]
        public async Task<IActionResult> GetMine()
        {
            var userId = GetCurrentUserId();
            var jobs = (await _uow.Jobs.GetAllAsync()).Where(j => j.RecruiterId == userId).ToList();
            return Ok(jobs);
        }

        [Authorize(Roles = Roles.Recruiter + "," + Roles.SuperAdmin)]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] JobDto model)
        {
            var existing = await _uow.Jobs.GetByIdAsync(id);
            if (existing == null) return NotFound();

            var userId = GetCurrentUserId();
            if (IsCurrentUserRecruiter() && existing.RecruiterId != userId)
                return Forbid();

            var recruiterId = User.IsInRole(Roles.SuperAdmin) ? model.RecruiterId : existing.RecruiterId;
            var dto = new JobDto(id, recruiterId, model.Title, model.Description, model.Status ?? existing.Status, model.Location, model.EmploymentType);
            var updated = await _mediator.Send(new RecruitmentPortal.API.CQRS.Jobs.UpdateJobCommand(dto));
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [Authorize(Roles = Roles.Recruiter + "," + Roles.SuperAdmin)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _uow.Jobs.GetByIdAsync(id);
            if (existing == null) return NotFound();

            var userId = GetCurrentUserId();
            if (IsCurrentUserRecruiter() && existing.RecruiterId != userId)
                return Forbid();

            _uow.Jobs.Remove(existing);
            await _uow.CompleteAsync();
            return NoContent();
        }

        [Authorize(Roles = Roles.Recruiter + "," + Roles.SuperAdmin)]
        [HttpPatch("close/{id}")]
        public async Task<IActionResult> Close(Guid id)
        {
            var existing = await _uow.Jobs.GetByIdAsync(id);
            if (existing == null) return NotFound();

            var userId = GetCurrentUserId();
            if (IsCurrentUserRecruiter() && existing.RecruiterId != userId)
                return Forbid();

            await _mediator.Send(new RecruitmentPortal.API.CQRS.Jobs.CloseJobCommand(id));
            return NoContent();
        }
    }
}
