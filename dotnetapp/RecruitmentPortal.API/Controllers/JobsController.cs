using System;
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

        [Authorize(Roles = Roles.Recruiter + "," + Roles.SuperAdmin)]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Job model)
        {
            var dto = new RecruitmentPortal.API.Profiles.JobDto(model.JobId, model.RecruiterId, model.Title, model.Description, model.Status);
            var created = await _mediator.Send(new RecruitmentPortal.API.CQRS.Jobs.CreateJobCommand(dto));
            return CreatedAtAction(nameof(Get), new { id = created.JobId }, created);
        }

        [Authorize(Roles = Roles.Recruiter + "," + Roles.SuperAdmin)]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] Job model)
        {
            var existing = await _uow.Jobs.GetByIdAsync(id);
            if (existing == null) return NotFound();

            var dto = new RecruitmentPortal.API.Profiles.JobDto(id, model.RecruiterId, model.Title, model.Description, model.Status);
            var updated = await _mediator.Send(new RecruitmentPortal.API.CQRS.Jobs.UpdateJobCommand(dto));
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [Authorize(Roles = Roles.Recruiter + "," + Roles.SuperAdmin)]
        [HttpPatch("close/{id}")]
        public async Task<IActionResult> Close(Guid id)
        {
            await _mediator.Send(new RecruitmentPortal.API.CQRS.Jobs.CloseJobCommand(id));
            return NoContent();
        }
    }
}
