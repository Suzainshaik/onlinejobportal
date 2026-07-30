using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.CQRS.Notifications
{
    public class GetNotificationsHandler : IRequestHandler<GetNotificationsQuery, IEnumerable<RecruitmentPortal.Domain.Entities.Notification>>
    {
        private readonly IUnitOfWork _uow;
        public GetNotificationsHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<IEnumerable<RecruitmentPortal.Domain.Entities.Notification>> Handle(GetNotificationsQuery request, CancellationToken cancellationToken)
        {
            var notifs = await _uow.Notifications.GetAllAsync();
            return notifs.Where(n => n.UserId == request.UserId);
        }
    }
}
