using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecruitmentPortal.API.Services;
using RecruitmentPortal.Domain.Entities;

namespace RecruitmentPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly MediatR.IMediator _mediator;

        public NotificationsController(MediatR.IMediator mediator) => _mediator = mediator;

        [HttpGet]
        public async Task<IActionResult> GetForUser()
        {
            var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
            var list = await _mediator.Send(new RecruitmentPortal.API.CQRS.Notifications.GetNotificationsQuery(userId));
            return Ok(list);
        }

        [HttpPut("read/{id}")]
        public async Task<IActionResult> MarkRead(Guid id)
        {
            await _mediator.Send(new RecruitmentPortal.API.CQRS.Notifications.MarkReadNotificationCommand(id));
            return NoContent();
        }
    }
}
