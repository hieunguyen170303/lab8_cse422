using FitnessCenter.Core.Common;

namespace FitnessCenter.Core.Plans;

public class PlanCatalog : IPlanCatalog
{
    private readonly Dictionary<string, PlanCreator> _creators;

    public PlanCatalog(IEnumerable<PlanCreator> creators) =>
        _creators = creators.ToDictionary(c => c.CreatePlan().Code, StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<MembershipPlan> GetAll() =>
        _creators.Values.Select(c => c.CreatePlan()).OrderBy(p => p.MonthlyFee).ToList();

    public MembershipPlan Create(string code) =>
        _creators.TryGetValue(code ?? string.Empty, out var creator)
            ? creator.CreatePlan()
            : throw new BusinessRuleException($"Unknown plan '{code}'.");
}
