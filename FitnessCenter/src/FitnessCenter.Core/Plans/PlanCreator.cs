namespace FitnessCenter.Core.Plans;

/// <summary>Factory Method: each subclass decides which plan object to create.</summary>
public abstract class PlanCreator
{
    public abstract MembershipPlan CreatePlan();
}

public class BasicPlanCreator : PlanCreator
{
    public override MembershipPlan CreatePlan() => new BasicPlan();
}

public class StandardPlanCreator : PlanCreator
{
    public override MembershipPlan CreatePlan() => new StandardPlan();
}

public class VipPlanCreator : PlanCreator
{
    public override MembershipPlan CreatePlan() => new VipPlan();
}
