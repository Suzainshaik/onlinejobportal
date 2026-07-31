using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecruitmentPortal.Domain.Entities;
using RecruitmentPortal.Domain.Enums;
using RecruitmentPortal.API.Services;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InterviewsController : ControllerBase
    {
        private readonly MediatR.IMediator _mediator;
        private readonly IUnitOfWork _uow;

        public InterviewsController(MediatR.IMediator mediator, IUnitOfWork uow)
        {
            _mediator = mediator;
            _uow = uow;
        }

        [Authorize(Roles = Roles.Recruiter + "," + Roles.SuperAdmin)]
        [HttpPost]
        public async Task<IActionResult> Schedule([FromBody] Interview model)
        {
            var appDto = new RecruitmentPortal.API.Profiles.ApplicationDto(model.ApplicationId, Guid.Empty, Guid.Empty, "", null, null);
            await _mediator.Send(new RecruitmentPortal.API.CQRS.Interviews.ScheduleInterviewCommand(appDto, model.ScheduledDate, model.InterviewType, model.MeetingLink));
            return CreatedAtAction(nameof(Get), new { id = model.InterviewId }, model);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var interview = await _uow.Interviews.GetByIdAsync(id);
            if (interview == null) return NotFound();
            return Ok(interview);
        }
    }
}
