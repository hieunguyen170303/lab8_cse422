using FitnessCenter.Core.Common;

namespace FitnessCenter.Core.Repositories;

public interface IRepository<T> where T : class, IEntity
{
    void Add(T entity);
    T? GetById(Guid id);
    IReadOnlyList<T> GetAll();
    IReadOnlyList<T> Find(Func<T, bool> predicate);
    bool Remove(Guid id);
}
