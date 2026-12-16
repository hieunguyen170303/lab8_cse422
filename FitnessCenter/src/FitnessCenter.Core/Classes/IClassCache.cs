namespace FitnessCenter.Core.Classes;

public interface IClassCache
{
    /// <summary>Call after classes are added, changed or removed.</summary>
    void Invalidate();
}
