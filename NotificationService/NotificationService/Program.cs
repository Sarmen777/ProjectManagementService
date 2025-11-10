using Microsoft.EntityFrameworkCore;
using NotificationService.Domain.Interfaces;
using NotificationService.Infrastructure;
using NotificationService.PL.Consumers;
using NotificationService.Service;
using Shared.Messaging.Interfaces;
using Shared.Messaging.Models;
using Shared.Messaging.Service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<NotificationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<INotificationService, NotificationServicee>();

var rmqOptions = builder.Configuration.GetSection("RabbitMQ").Get<RMQOptions>();
builder.Services.AddSingleton<IRMQService>(new RMQService(rmqOptions));

builder.Services.AddHostedService<TaskAssignedConsumer>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapGet("/", context =>
{
    context.Response.Redirect("/swagger");
    return Task.CompletedTask;
});cd

app.MapControllers();

app.Run();
