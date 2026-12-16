using FitnessCenter.Core.Members;

namespace FitnessCenter.Core.Notifications;

/// <summary>Delivers a message; the implementation belongs to the infrastructure layer.</summary>
public interface INotificationSender
{
    void Send(NotificationChannel channel, string recipient, string message);
}
