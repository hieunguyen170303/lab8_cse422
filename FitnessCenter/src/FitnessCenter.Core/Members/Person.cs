using FitnessCenter.Core.Common;

namespace FitnessCenter.Core.Members;

public abstract class Person : IEntity
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; private set; }
    public ContactInfo Contact { get; private set; }

    protected Person(string name, ContactInfo contact)
    {
        Name = RequireName(name);
        Contact = contact ?? throw new ArgumentNullException(nameof(contact));
    }

    protected void UpdatePerson(string name, ContactInfo contact)
    {
        ArgumentNullException.ThrowIfNull(contact);
        Name = RequireName(name);
        Contact = contact;
    }

    public abstract string Describe();

    private static string RequireName(string name) =>
        string.IsNullOrWhiteSpace(name)
            ? throw new BusinessRuleException("Name is required.")
            : name.Trim();
}
