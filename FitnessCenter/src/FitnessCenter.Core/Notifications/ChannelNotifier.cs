using FitnessCenter.Core.Members;

namespace FitnessCenter.Core.Notifications;

public abstract class ChannelNotifier : INotificationObserver
{
    private readonly INotificationSender _sender;

    protected ChannelNotifier(INotificationSender sender) => _sender = sender;

    protected abstract NotificationChannel Channel { get; }

    protected abstract string GetRecipient(Member member);

    public void Update(Member member, string message)
    {
        if (member.PreferredChannel == Channel)
            _sender.Send(Channel, GetRecipient(member), message);
    }
}

public class EmailNotifier : ChannelNotifier
{
    public EmailNotifier(INotificationSender sender) : base(sender) { }
    protected override NotificationChannel Channel => NotificationChannel.Email;
    protected override string GetRecipient(Member member) => member.Contact.Email;
}

public class SmsNotifier : ChannelNotifier
{
    public SmsNotifier(INotificationSender sender) : base(sender) { }
    protected override NotificationChannel Channel => NotificationChannel.Sms;
    protected override string GetRecipient(Member member) => member.Contact.Phone;
}

public class PushNotifier : ChannelNotifier
{
    public PushNotifier(INotificationSender sender) : base(sender) { }
    protected override NotificationChannel Channel => NotificationChannel.Push;
    protected override string GetRecipient(Member member) => member.Code;
}
