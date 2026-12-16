using FitnessCenter.Core.Plans;

namespace FitnessCenter.Core.Pricing;

public interface IFeeCalculator
{
    decimal Calculate(MembershipPlan plan, int months);
}
