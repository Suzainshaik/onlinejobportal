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
        public async Task<IActionResult> Apply([FromBody] System.Text.Json.JsonElement model)
        {
            Guid? applicationId = null;
            if (model.TryGetProperty("applicationId", out var appIdProp) && appIdProp.ValueKind == System.Text.Json.JsonValueKind.String && Guid.TryParse(appIdProp.GetString(), out var parsedAppId))
                applicationId = parsedAppId;

            Guid jobId = model.TryGetProperty("jobId", out var jobProp) && jobProp.ValueKind == System.Text.Json.JsonValueKind.String && Guid.TryParse(jobProp.GetString(), out var parsedJobId) ? parsedJobId : Guid.Empty;
            Guid candidateId = model.TryGetProperty("candidateId", out var candProp) && candProp.ValueKind == System.Text.Json.JsonValueKind.String && Guid.TryParse(candProp.GetString(), out var parsedCandId) ? parsedCandId : Guid.Empty;
            string status = model.TryGetProperty("status", out var statusProp) && statusProp.ValueKind == System.Text.Json.JsonValueKind.String ? statusProp.GetString() : "Pending";
            string? resumeSnapshot = model.TryGetProperty("resumeSnapshot", out var snapProp) && snapProp.ValueKind == System.Text.Json.JsonValueKind.String ? snapProp.GetString() : null;
            string? resumePath = model.TryGetProperty("resumePath", out var pathProp) && pathProp.ValueKind == System.Text.Json.JsonValueKind.String ? pathProp.GetString() : null;
            string? notes = model.TryGetProperty("notes", out var notesProp) && notesProp.ValueKind == System.Text.Json.JsonValueKind.String ? notesProp.GetString() : null;

            var dto = new ApplicationDto(applicationId ?? Guid.Empty, jobId, candidateId, status, resumeSnapshot, resumePath, notes);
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
