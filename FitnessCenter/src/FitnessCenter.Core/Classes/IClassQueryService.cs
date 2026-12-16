namespace FitnessCenter.Core.Classes;

public interface IClassQueryService
{
    IReadOnlyList<FitnessClass> Search(Guid? trainerId = null, DateTime? date = null);
}
