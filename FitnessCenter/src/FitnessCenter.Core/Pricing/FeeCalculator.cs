using FitnessCenter.Core.Common;
using FitnessCenter.Core.Plans;

namespace FitnessCenter.Core.Pricing;

public class FeeCalculator : IFeeCalculator
{
    private readonly IReadOnlyCollection<IDiscountStrategy> _discounts;

    public FeeCalculator(IEnumerable<IDiscountStrategy> discounts) => _discounts = discounts.ToList();

    public decimal Calculate(MembershipPlan plan, int months)
    {
        ArgumentNullException.ThrowIfNull(plan);
        if (months <= 0)
            throw new BusinessRuleException("Months must be greater than zero.");

        // Discounts never stack: the member gets the single best one.
        decimal rate = _discounts.Select(d => d.GetRate(plan, months)).DefaultIfEmpty(0m).Max();
        return plan.MonthlyFee * months * (1 - rate);
    }
}
