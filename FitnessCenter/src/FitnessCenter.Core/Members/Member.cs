using FitnessCenter.Core.Common;
using FitnessCenter.Core.Plans;

namespace FitnessCenter.Core.Members;

public class Member : Person
{
    public string Code { get; }
    public NotificationChannel PreferredChannel { get; private set; }
    public Membership? Membership { get; private set; }

    public Member(string code, string name, ContactInfo contact, NotificationChannel preferredChannel)
        : base(name, contact)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new BusinessRuleException("Member code is required.");
        Code = code.Trim().ToUpperInvariant();
        PreferredChannel = preferredChannel;
    }

    public void Update(string name, ContactInfo contact, NotificationChannel preferredChannel)
    {
        UpdatePerson(name, contact);
        PreferredChannel = preferredChannel;
    }

    public void StartMembership(Membership membership) =>
        Membership = membership ?? throw new ArgumentNullException(nameof(membership));

    public override string Describe() => $"Member {Code} - {Name}";
}
