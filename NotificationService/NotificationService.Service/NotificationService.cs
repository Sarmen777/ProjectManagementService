using NotificationService.Domain.Interfaces;
using NotificationService.Domain.Models;
using System.Text.Json;

namespace NotificationService.Service
{
    public class NotificationServicee : INotificationService
    {
        private readonly INotificationRepository _repository;

        public NotificationServicee(INotificationRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Notification>> GetUserNotificationsAsync(int userId)
        {
            return await _repository.GetByUserIdAsync(userId);
        }

        public async Task AddNotificationAsync(Notification notification)
        {
            await _repository.AddAsync(notification);
        }

        public async Task MarkAsReadAsync(int id)
        {
            await _repository.MarkAsReadAsync(id);
        }

        public async Task CreateNotificationFromMessage(string message)
        {
            var notification = JsonSerializer.Deserialize<Notification>(message);
            if (notification == null)
                throw new Exception("Invalid notification message received from queue.");

            await _repository.AddAsync(notification);
            Console.WriteLine($"Notification saved for User {notification.UserId}");
        }
    }
}
