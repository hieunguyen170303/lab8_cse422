using FitnessCenter.Core.Common;

namespace FitnessCenter.Core.Members;

public class Trainer : Person
{
    public string Specialty { get; }

    public Trainer(string name, ContactInfo contact, string specialty) : base(name, contact)
    {
        if (string.IsNullOrWhiteSpace(specialty))
            throw new BusinessRuleException("Specialty is required.");
        Specialty = specialty.Trim();
    }

    public override string Describe() => $"Trainer {Name} ({Specialty})";
}
