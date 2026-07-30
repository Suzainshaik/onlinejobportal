using MediatR;
using System;
using System.Collections.Generic;
using RecruitmentPortal.API.Profiles;

namespace RecruitmentPortal.API.CQRS.Notifications
{
    public record GetNotificationsQuery(Guid UserId) : IRequest<IEnumerable<RecruitmentPortal.API.Profiles.UserDto>>;
}
