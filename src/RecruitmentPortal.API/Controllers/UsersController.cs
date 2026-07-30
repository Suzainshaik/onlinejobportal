using System;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecruitmentPortal.Domain.Entities;
using RecruitmentPortal.Domain.Enums;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = Roles.SuperAdmin)]
    public class UsersController : ControllerBase
    {
        private readonly MediatR.IMediator _mediator;

        public UsersController(MediatR.IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var users = await _mediator.Send(new RecruitmentPortal.API.CQRS.Users.GetUsersQuery());
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var user = await Task.FromResult<object>(null); // individual user query not implemented yet
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPatch("activate/{id}")]
        public async Task<IActionResult> Activate(Guid id)
        {
            await _mediator.Send(new RecruitmentPortal.API.CQRS.Users.ActivateUserCommand(id));
            return NoContent();
        }

        [HttpPatch("deactivate/{id}")]
        public async Task<IActionResult> Deactivate(Guid id)
        {
            await _mediator.Send(new RecruitmentPortal.API.CQRS.Users.DeactivateUserCommand(id));
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _mediator.Send(new RecruitmentPortal.API.CQRS.Users.DeleteUserCommand(id));
            return NoContent();
        }
    }
}
