using FitnessCenter.Core.Repositories;

namespace FitnessCenter.Core.Classes;

public class ClassQueryService : IClassQueryService
{
    private readonly IRepository<FitnessClass> _classes;

    public ClassQueryService(IRepository<FitnessClass> classes) => _classes = classes;

    public IReadOnlyList<FitnessClass> Search(Guid? trainerId = null, DateTime? date = null) =>
        _classes
            .Find(c => (trainerId is null || c.Trainer.Id == trainerId)
                       && (date is null || c.Slot.Start.Date == date.Value.Date))
            .OrderBy(c => c.Slot.Start)
            .ToList();
}
