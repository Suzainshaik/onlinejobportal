using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "SuperAdmin")]
    public class AuditLogsController : ControllerBase
    {
        private readonly MediatR.IMediator _mediator;
        public AuditLogsController(MediatR.IMediator mediator) => _mediator = mediator;

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var logs = await _mediator.Send(new RecruitmentPortal.API.CQRS.Audit.GetAuditLogsQuery());
            return Ok(logs);
        }
    }
}
