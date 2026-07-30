using MediatR;
using System;

namespace RecruitmentPortal.API.CQRS.Users
{
    public record DeactivateUserCommand(Guid UserId) : IRequest;
}
