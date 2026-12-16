using FitnessCenter.Core.Common;
using FitnessCenter.Core.Members;

namespace FitnessCenter.Core.Payments;

public class Payment : IEntity
{
    public Guid Id { get; } = Guid.NewGuid();
    public Member Member { get; }
    public decimal Amount { get; }
    public DateTime CreatedAt { get; }
    public PaymentStatus Status { get; private set; } = PaymentStatus.Pending;

    public Payment(Member member, decimal amount, DateTime createdAt)
    {
        Member = member ?? throw new ArgumentNullException(nameof(member));
        if (amount <= 0)
            throw new BusinessRuleException("Payment amount must be greater than zero.");
        Amount = amount;
        CreatedAt = createdAt;
    }

    public void Complete(bool succeeded)
    {
        if (Status != PaymentStatus.Pending)
            throw new BusinessRuleException("This payment has already been processed.");
        Status = succeeded ? PaymentStatus.Paid : PaymentStatus.Failed;
    }
}
