namespace FitnessCenter.Core.Plans;

public class BasicPlan : MembershipPlan
{
    public override string Code => "BASIC";
    public override decimal MonthlyFee => 500_000m;
    public override int? MonthlyClassLimit => 8;
}
