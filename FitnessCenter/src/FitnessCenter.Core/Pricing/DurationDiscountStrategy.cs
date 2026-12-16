using FitnessCenter.Core.Plans;

namespace FitnessCenter.Core.Pricing;

public class DurationDiscountStrategy : IDiscountStrategy
{
    private const decimal QuarterlyRate = 0.05m;
    private const decimal HalfYearRate = 0.10m;
    private const decimal YearlyRate = 0.15m;

    public decimal GetRate(MembershipPlan plan, int months) => months switch
    {
        >= 12 => YearlyRate,
        >= 6 => HalfYearRate,
        >= 3 => QuarterlyRate,
        _ => 0m
    };
}
