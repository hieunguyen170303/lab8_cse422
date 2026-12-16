# Part 4 - Removing duplication

## Generic repository

`IRepository<T> where T : class, IEntity` is implemented once by `InMemoryRepository<T>` and used for `Member`, `FitnessClass`, `Trainer`, `Booking` and `Payment`. The constraint guarantees that every stored type is a reference type with an `Id`, so the repository can use it as the key.

Data is kept in memory to keep the lab self-contained, so it is lost on restart. A database version only needs another `IRepository<T>` implementation.

## Caching with Decorator

`CachedClassQueryService` implements the same `IClassQueryService` as `ClassQueryService` and wraps it. `ClassQueryService` is unchanged and knows nothing about caching.

The cache expires after 5 minutes and is cleared through `IClassCache.Invalidate()` whenever classes change, so users do not see stale lists.
