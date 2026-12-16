namespace FitnessCenter.Core.Pricing;

public class MembershipFeeCalculator
{
    private const decimal BasicMonthlyFee = 500_000m;
    private const decimal StandardMonthlyFee = 800_000m;
    private const decimal VipMonthlyFee = 1_500_000m;

    private const int QuarterlyMinMonths = 3;
    private const int HalfYearMinMonths = 6;
    private const int YearlyMinMonths = 12;

    private const decimal QuarterlyDiscountRate = 0.05m;
    private const decimal HalfYearDiscountRate = 0.10m;
    private const decimal YearlyDiscountRate = 0.15m;

    public decimal CalculateFee(PlanType planType, int months)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(months);

        decimal subtotal = GetMonthlyFee(planType) * months;
        return subtotal * (1 - GetDiscountRate(months));
    }

    private static decimal GetMonthlyFee(PlanType planType) => planType switch
    {
        PlanType.Basic => BasicMonthlyFee,
        PlanType.Standard => StandardMonthlyFee,
        PlanType.Vip => VipMonthlyFee,
        _ => throw new ArgumentOutOfRangeException(nameof(planType), planType, "Unknown plan type.")
    };

    // Only one tier applies: check the highest threshold first.
    private static decimal GetDiscountRate(int months) => months switch
    {
        >= YearlyMinMonths => YearlyDiscountRate,
        >= HalfYearMinMonths => HalfYearDiscountRate,
        >= QuarterlyMinMonths => QuarterlyDiscountRate,
        _ => 0m
    };
}
