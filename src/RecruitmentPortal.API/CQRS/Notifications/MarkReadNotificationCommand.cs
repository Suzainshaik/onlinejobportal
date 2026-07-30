using MediatR;
using System;

namespace RecruitmentPortal.API.CQRS.Notifications
{
    public record MarkReadNotificationCommand(Guid NotificationId) : IRequest;
}
