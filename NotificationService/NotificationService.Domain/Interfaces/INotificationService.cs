using NotificationService.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationService.Domain.Interfaces
{
    public interface INotificationService
    {
        Task<IEnumerable<Notification>> GetUserNotificationsAsync(int userId);
        Task AddNotificationAsync(Notification notification);
        Task MarkAsReadAsync(int id);
        Task CreateNotificationFromMessage(string message);

    }
}
