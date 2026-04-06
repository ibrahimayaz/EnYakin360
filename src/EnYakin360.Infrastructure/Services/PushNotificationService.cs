using EnYakin360.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace EnYakin360.Infrastructure.Services;

public class PushNotificationService : IPushNotificationService
{
    private readonly ILogger<PushNotificationService> _logger;

    public PushNotificationService(ILogger<PushNotificationService> logger) => _logger = logger;

    public Task SendToUserAsync(Guid userId, string title, string body, Dictionary<string, string>? data, CancellationToken ct)
    {
        // TODO: Integrate with Firebase Cloud Messaging
        _logger.LogInformation("Push notification sent to user {UserId}: {Title}", userId, title);
        return Task.CompletedTask;
    }

    public Task SendToTopicAsync(string topic, string title, string body, Dictionary<string, string>? data, CancellationToken ct)
    {
        _logger.LogInformation("Push notification sent to topic {Topic}: {Title}", topic, title);
        return Task.CompletedTask;
    }
}
