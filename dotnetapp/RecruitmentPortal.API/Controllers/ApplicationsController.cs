using System;
using System.Linq;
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
    public class ApplicationsController : ControllerBase
    {
        private readonly MediatR.IMediator _mediator;

        public ApplicationsController(MediatR.IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = Roles.Candidate)]
        [HttpPost]
        public async Task<IActionResult> Apply([FromBody] ApplicationDto model)
        {
            var dto = new ApplicationDto(model.ApplicationId, model.JobId, model.CandidateId, model.Status, model.ResumeSnapshot, model.ResumePath);
            var created = await _mediator.Send(new RecruitmentPortal.API.CQRS.Applications.ApplyJobCommand(dto));
            return CreatedAtAction(nameof(Get), new { id = created.ApplicationId }, created);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var app = await _mediator.Send(new RecruitmentPortal.API.CQRS.Applications.GetApplicationByIdQuery(id));
            if (app == null) return NotFound();
            return Ok(app);
        }
    }
}
