using MediatR;
using System;

namespace RecruitmentPortal.API.CQRS.Users
{
    public record DeleteUserCommand(Guid UserId) : IRequest;
}
