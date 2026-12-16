using FitnessCenter.Core.Plans;

namespace FitnessCenter.Core.Pricing;

public interface IDiscountStrategy
{
    /// <summary>Returns a rate between 0 and 1; 0 means this discount does not apply.</summary>
    decimal GetRate(MembershipPlan plan, int months);
}
