using MediatR;
using System;
using System.Collections.Generic;
using RecruitmentPortal.Domain.Entities;

namespace RecruitmentPortal.API.CQRS.Notifications
{
    public record GetNotificationsQuery(Guid UserId) : IRequest<IEnumerable<Notification>>;
}
