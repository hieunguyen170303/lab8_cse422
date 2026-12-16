using FitnessCenter.Core.Classes;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;

namespace FitnessCenter.Infrastructure;

/// <summary>Decorator: adds caching around any IClassQueryService without changing it.</summary>
public class CachedClassQueryService : IClassQueryService, IClassCache
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(5);

    private readonly IClassQueryService _inner;
    private readonly IMemoryCache _cache;
    private CancellationTokenSource _reset = new();

    public CachedClassQueryService(IClassQueryService inner, IMemoryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public IReadOnlyList<FitnessClass> Search(Guid? trainerId = null, DateTime? date = null)
    {
        var key = $"classes:{trainerId}:{date:yyyy-MM-dd}";
        return _cache.GetOrCreate(key, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = Lifetime;
            entry.AddExpirationToken(new CancellationChangeToken(_reset.Token));
            return _inner.Search(trainerId, date);
        })!;
    }

    public void Invalidate()
    {
        var old = Interlocked.Exchange(ref _reset, new CancellationTokenSource());
        old.Cancel();
    }
}
