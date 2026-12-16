using FitnessCenter.Core.Members;

namespace FitnessCenter.Core.Notifications;

/// <summary>The subject of the Observer pattern.</summary>
public class ClassNotifier : IClassNotifier
{
    private readonly List<INotificationObserver> _observers;

    public ClassNotifier(IEnumerable<INotificationObserver> observers) => _observers = observers.ToList();

    public void Attach(INotificationObserver observer) => _observers.Add(observer);

    public void Detach(INotificationObserver observer) => _observers.Remove(observer);

    public void Notify(IEnumerable<Member> members, string message)
    {
        foreach (var member in members)
            foreach (var observer in _observers.ToList())
                observer.Update(member, message);
    }
}
