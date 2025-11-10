using NotificationService.Domain.Interfaces;
using NotificationService.Domain.Models;
using Shared.Messaging.Interfaces;
using System.Text.Json;

namespace NotificationService.PL.Consumers
{
    public class TaskAssignedConsumer : BackgroundService
    {
        private readonly IRMQService _rmqService;
        private readonly IServiceScopeFactory _scopeFactory;

        public TaskAssignedConsumer(IRMQService rmqService, IServiceScopeFactory scopeFactory)
        {
            _rmqService = rmqService;
            _scopeFactory = scopeFactory;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine("[*] TaskAssignedConsumer started and listening for messages...");

            _rmqService.Consume(
                exchange: "notifications.exchange",
                queue: "task_assigned_queue",
                routingKey: "task.assigned",
                onMessageReceived: async (message) =>
                {
                    try
                    {
                        var obj = JsonSerializer.Deserialize<JsonElement>(message);
                        var userId = obj.GetProperty("UserId").GetInt32();
                        var msgText = obj.GetProperty("Message").GetString();

                        using var scope = _scopeFactory.CreateScope();
                        var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();

                        await notificationService.AddNotificationAsync(new Notification
                        {
                            UserId = userId,
                            Message = msgText ?? "New task assigned",
                            CreatedAt = DateTime.UtcNow
                        });

                        Console.WriteLine($"Notification saved for user {userId}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error processing message: {ex.Message}");
                    }
                });

            return Task.CompletedTask;
        }
    }
}
