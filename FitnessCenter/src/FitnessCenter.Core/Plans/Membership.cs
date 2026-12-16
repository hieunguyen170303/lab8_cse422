using FitnessCenter.Core.Common;

namespace FitnessCenter.Core.Plans;

public class Membership
{
    public MembershipPlan Plan { get; }
    public DateTime StartDate { get; }
    public int Months { get; }
    public DateTime EndDate => StartDate.AddMonths(Months);

    public Membership(MembershipPlan plan, DateTime startDate, int months)
    {
        Plan = plan ?? throw new ArgumentNullException(nameof(plan));
        if (months <= 0)
            throw new BusinessRuleException("Months must be greater than zero.");
        StartDate = startDate.Date;
        Months = months;
    }

    public bool IsActiveOn(DateTime date) => date >= StartDate && date < EndDate;
}
