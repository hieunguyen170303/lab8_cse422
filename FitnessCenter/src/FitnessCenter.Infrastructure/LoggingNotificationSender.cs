using FitnessCenter.Core.Common;
using FitnessCenter.Core.Members;
using FitnessCenter.Core.Notifications;

namespace FitnessCenter.Infrastructure;

/// <summary>Simulates delivery by writing to the log.</summary>
public class LoggingNotificationSender : INotificationSender
{
    private readonly IAppLogger _logger;

    public LoggingNotificationSender(IAppLogger logger) => _logger = logger;

    public void Send(NotificationChannel channel, string recipient, string message) =>
        _logger.Log($"[{channel}] to {recipient}: {message}");
}
