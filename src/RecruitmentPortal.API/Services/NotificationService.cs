using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RecruitmentPortal.Domain.Entities;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IUnitOfWork _uow;
        public NotificationService(IUnitOfWork uow) => _uow = uow;

        public async Task<Notification> CreateAsync(Notification notification)
        {
            notification.NotificationId = Guid.NewGuid();
            notification.CreatedDate = DateTime.UtcNow;
            await _uow.Notifications.AddAsync(notification);
            await _uow.CompleteAsync();
            return notification;
        }

        public async Task<IEnumerable<Notification>> GetForUserAsync(Guid userId) => (await _uow.Notifications.GetAllAsync()).Where(n => n.UserId == userId);

        public async Task MarkReadAsync(Guid notificationId)
        {
            var n = await _uow.Notifications.GetByIdAsync(notificationId);
            if (n == null) throw new InvalidOperationException("Notification not found");
            n.IsRead = true;
            _uow.Notifications.Update(n);
            await _uow.CompleteAsync();
        }
    }
}
