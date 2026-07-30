using System.Threading;
using System.Threading.Tasks;
using MediatR;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.CQRS.Notifications
{
    public class MarkReadNotificationHandler : IRequestHandler<MarkReadNotificationCommand>
    {
        private readonly IUnitOfWork _uow;
        public MarkReadNotificationHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<Unit> Handle(MarkReadNotificationCommand request, CancellationToken cancellationToken)
        {
            var n = await _uow.Notifications.GetByIdAsync(request.NotificationId);
            if (n == null) throw new System.InvalidOperationException("Notification not found");
            n.IsRead = true;
            _uow.Notifications.Update(n);
            await _uow.CompleteAsync();
            return Unit.Value;
        }
    }
}
