using FitnessCenter.Core.Members;

namespace FitnessCenter.Core.Notifications;

public interface IClassNotifier
{
    void Attach(INotificationObserver observer);
    void Detach(INotificationObserver observer);
    void Notify(IEnumerable<Member> members, string message);
}
