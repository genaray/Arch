using System;

namespace Arch.Benchmarks.Comparison.Adapters;

/// <summary>
///     What the runners that measure memory and latency need from a library: create an entity, destroy entities and give memory back.
/// </summary>
public interface IEcsAdapter : IDisposable
{
    string Name { get; }

    /// <summary>Creates an entity with two components, the one the benchmarks use.</summary>
    void CreateOne();

    /// <summary>Destroys the next entities that were created and not destroyed yet, in the order they were created.</summary>
    void DestroyNext(int amount);

    /// <summary>Gives unused memory back, if the library can. Returns false if it has no way to.</summary>
    bool TryTrim();
}

/// <summary>
///     Remembers the entities of a library, so they can be destroyed again.
/// </summary>
/// <typeparam name="TEntity">The entity type of the library.</typeparam>
public abstract class EcsAdapter<TEntity> : IEcsAdapter
{
    private readonly TEntity[] _entities;
    private int _created;
    private int _destroyed;

    protected EcsAdapter(int capacity)
    {
        _entities = new TEntity[capacity];
    }

    public abstract string Name { get; }

    public void CreateOne() => _entities[_created++] = Create();

    public void DestroyNext(int amount)
    {
        for (var index = 0; index < amount; index++)
        {
            Destroy(_entities[_destroyed++]);
        }
    }

    public virtual bool TryTrim() => false;

    public abstract void Dispose();

    protected abstract TEntity Create();

    protected abstract void Destroy(TEntity entity);
}
