using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RecruitmentPortal.Domain.Entities;

namespace RecruitmentPortal.API.Services
{
    public interface INotificationService
    {
        Task<IEnumerable<Notification>> GetForUserAsync(Guid userId);
        Task MarkReadAsync(Guid notificationId);
        Task<Notification> CreateAsync(Notification notification);
    }
}
