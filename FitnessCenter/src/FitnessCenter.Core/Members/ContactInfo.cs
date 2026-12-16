using FitnessCenter.Core.Common;

namespace FitnessCenter.Core.Members;

public record ContactInfo
{
    public string Email { get; }
    public string Phone { get; }

    public ContactInfo(string email, string phone)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new BusinessRuleException("A valid email is required.");
        if (string.IsNullOrWhiteSpace(phone) || phone.Count(char.IsDigit) < 9)
            throw new BusinessRuleException("A phone number with at least 9 digits is required.");
        Email = email.Trim();
        Phone = phone.Trim();
    }
}
