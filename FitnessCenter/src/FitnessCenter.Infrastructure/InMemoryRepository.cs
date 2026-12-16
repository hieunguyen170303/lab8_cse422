using System.Collections.Concurrent;
using FitnessCenter.Core.Common;
using FitnessCenter.Core.Repositories;

namespace FitnessCenter.Infrastructure;

public class InMemoryRepository<T> : IRepository<T> where T : class, IEntity
{
    private readonly ConcurrentDictionary<Guid, T> _items = new();

    public void Add(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        if (!_items.TryAdd(entity.Id, entity))
            throw new InvalidOperationException($"{typeof(T).Name} {entity.Id} already exists.");
    }

    public T? GetById(Guid id) => _items.GetValueOrDefault(id);

    public IReadOnlyList<T> GetAll() => _items.Values.ToList();

    public IReadOnlyList<T> Find(Func<T, bool> predicate) => _items.Values.Where(predicate).ToList();

    public bool Remove(Guid id) => _items.TryRemove(id, out _);
}
