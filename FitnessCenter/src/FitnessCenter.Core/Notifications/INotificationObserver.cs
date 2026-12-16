using FitnessCenter.Core.Members;

namespace FitnessCenter.Core.Notifications;

public interface INotificationObserver
{
    void Update(Member member, string message);
}
