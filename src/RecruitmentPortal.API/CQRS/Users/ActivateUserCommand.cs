using MediatR;
using System;

namespace RecruitmentPortal.API.CQRS.Users
{
    public record ActivateUserCommand(Guid UserId) : IRequest;
}
