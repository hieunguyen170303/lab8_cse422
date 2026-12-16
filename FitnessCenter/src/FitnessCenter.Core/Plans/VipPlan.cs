namespace FitnessCenter.Core.Plans;

public class VipPlan : MembershipPlan
{
    public override string Code => "VIP";
    public override decimal MonthlyFee => 1_500_000m;
    public override int? MonthlyClassLimit => null;
}
