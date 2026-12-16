namespace FitnessCenter.Core.Plans;

public interface IPlanCatalog
{
    IReadOnlyList<MembershipPlan> GetAll();
    MembershipPlan Create(string code);
}
