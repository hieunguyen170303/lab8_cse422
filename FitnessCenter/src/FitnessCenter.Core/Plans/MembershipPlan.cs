namespace FitnessCenter.Core.Plans;

public abstract class MembershipPlan
{
    public abstract string Code { get; }
    public abstract decimal MonthlyFee { get; }

    /// <summary>Maximum classes per calendar month; null means unlimited.</summary>
    public abstract int? MonthlyClassLimit { get; }

    public bool AllowsAnotherClass(int alreadyBooked) =>
        MonthlyClassLimit is null || alreadyBooked < MonthlyClassLimit;
}
