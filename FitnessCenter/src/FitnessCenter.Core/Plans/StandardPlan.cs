namespace FitnessCenter.Core.Plans;

public class StandardPlan : MembershipPlan
{
    public override string Code => "STANDARD";
    public override decimal MonthlyFee => 800_000m;
    public override int? MonthlyClassLimit => 16;
}
