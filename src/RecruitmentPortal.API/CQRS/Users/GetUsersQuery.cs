using MediatR;
using System.Collections.Generic;
using RecruitmentPortal.API.Profiles;

namespace RecruitmentPortal.API.CQRS.Users
{
    public record GetUsersQuery : IRequest<IEnumerable<UserDto>>;
}
