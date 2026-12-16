using FitnessCenter.Core.Classes;
using FitnessCenter.Core.Common;
using FitnessCenter.Core.Members;

namespace FitnessCenter.Core.Bookings;

public class Booking : IEntity
{
    public Guid Id { get; } = Guid.NewGuid();
    public Member Member { get; }
    public FitnessClass FitnessClass { get; }
    public DateTime BookedAt { get; }
    public bool IsCancelled { get; private set; }

    /// <summary>Only active bookings take a seat and count toward the plan limit.</summary>
    public bool IsActive => !IsCancelled && !FitnessClass.IsCancelled;

    public Booking(Member member, FitnessClass fitnessClass, DateTime bookedAt)
    {
        Member = member ?? throw new ArgumentNullException(nameof(member));
        FitnessClass = fitnessClass ?? throw new ArgumentNullException(nameof(fitnessClass));
        BookedAt = bookedAt;
    }

    public void Cancel()
    {
        if (IsCancelled)
            throw new BusinessRuleException("This booking has already been cancelled.");
        IsCancelled = true;
    }
}
