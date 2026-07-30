using System.Threading;
using System.Threading.Tasks;
using MediatR;
using RecruitmentPortal.Persistence.Interfaces;
using RecruitmentPortal.Domain.Entities;

namespace RecruitmentPortal.API.CQRS.Notifications
{
    public class CreateNotificationHandler : IRequestHandler<CreateNotificationCommand>
    {
        private readonly IUnitOfWork _uow;
        public CreateNotificationHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<Unit> Handle(CreateNotificationCommand request, CancellationToken cancellationToken)
        {
            var notification = new Notification
            {
                NotificationId = System.Guid.NewGuid(),
                UserId = request.User.UserId,
                Title = request.Title,
                Message = request.Message,
                IsRead = false
            };
            await _uow.Notifications.AddAsync(notification);
            await _uow.CompleteAsync();
            return Unit.Value;
        }
    }
}
