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
        public async Task<IActionResult> Get()
        {
            var jobs = await _uow.Jobs.GetAllAsync();
            return Ok(jobs);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var job = await _uow.Jobs.GetByIdAsync(id);
            if (job == null) return NotFound();
            return Ok(job);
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
        [HttpPatch("close/{id}")]
        public async Task<IActionResult> Close(Guid id)
        {
            await _mediator.Send(new RecruitmentPortal.API.CQRS.Jobs.CloseJobCommand(id));
            return NoContent();
        }
    }
}
