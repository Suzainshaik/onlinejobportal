using MediatR;
using RecruitmentPortal.API.Profiles;

namespace RecruitmentPortal.API.CQRS.Notifications
{
    public record CreateNotificationCommand(RecruitmentPortal.API.Profiles.UserDto User, string Title, string Message) : IRequest;
}
