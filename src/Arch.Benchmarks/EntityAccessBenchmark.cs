using Arch.Core;
using Arch.Core.Extensions;

namespace Arch.Benchmarks;

/// <summary>
///     Measures accessing the components of single entities, once through the <see cref="World"/> and once through the <see cref="Entity"/> extensions.
///     Every access has to find the entity's archetype and slot first, in the order the entities were created or in random order.
/// </summary>
[HtmlExporter]
[MemoryDiagnoser]
public class EntityAccessBenchmark
{
    private static readonly ComponentType[] _extraTypes = [typeof(Rotation), typeof(Position2D), typeof(Position3D), typeof(Health), typeof(int)];

    [Params(10000, 1000000)] public int Amount;
    [Params(1, 32)] public int ArchetypeAmount;
    [Params(false, true)] public bool RandomOrder;

    private World _world;
    private Entity[] _entities;

    [GlobalSetup]
    public void Setup()
    {
        _world = World.Create();

        _entities = new Entity[Amount];
        for (var index = 0; index < Amount; index++)
        {
            _entities[index] = _world.Create(CreateTypes(index % ArchetypeAmount));
        }

        if (RandomOrder)
        {
            new Random(42).Shuffle(_entities);
        }
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        World.Destroy(_world);
    }

    private static ComponentType[] CreateTypes(int archetype)
    {
        var types = new List<ComponentType> { typeof(Transform), typeof(Velocity) };
        for (var bit = 0; bit < _extraTypes.Length; bit++)
        {
            if ((archetype >> bit & 1) != 0)
            {
                types.Add(_extraTypes[bit]);
            }
        }

        return types.ToArray();
    }

    [Benchmark]
    public float WorldGet()
    {
        var sum = 0f;
        foreach (var entity in _entities)
        {
            sum += _world.Get<Transform>(entity).X;
        }

        return sum;
    }

    [Benchmark]
    public float EntityGet()
    {
        var sum = 0f;
        foreach (var entity in _entities)
        {
            sum += entity.Get<Transform>().X;
        }

        return sum;
    }

    [Benchmark]
    public float WorldGetMultiple()
    {
        var sum = 0f;
        foreach (var entity in _entities)
        {
            sum += _world.Get<Transform, Velocity>(entity).t0.X;
        }

        return sum;
    }

    [Benchmark]
    public void WorldSet()
    {
        foreach (var entity in _entities)
        {
            _world.Set(entity, new Transform { X = 1 });
        }
    }

    [Benchmark]
    public int WorldHas()
    {
        var count = 0;
        foreach (var entity in _entities)
        {
            count += _world.Has<Transform>(entity) ? 1 : 0;
        }

        return count;
    }

    [Benchmark]
    public int WorldTryGet()
    {
        var count = 0;
        foreach (var entity in _entities)
        {
            count += _world.TryGet<Transform>(entity, out _) ? 1 : 0;
        }

        return count;
    }

    [Benchmark]
    public int WorldIsAlive()
    {
        var count = 0;
        foreach (var entity in _entities)
        {
            count += _world.IsAlive(entity) ? 1 : 0;
        }

        return count;
    }

    /// <summary>
    ///     Reads and writes two components of every entity, each access looks the entity up again.
    /// </summary>
    [Benchmark]
    public float WorldFourAccesses()
    {
        var sum = 0f;
        foreach (var entity in _entities)
        {
            sum += _world.Get<Transform>(entity).X + _world.Get<Velocity>(entity).X;
            _world.Get<Transform>(entity).Y = 1;
            _world.Get<Velocity>(entity).Y = 1;
        }

        return sum;
    }

    /// <summary>
    ///     The same accesses, but the <see cref="EntityData"/> is looked up once and every access resolves its archetype.
    /// </summary>
    [Benchmark]
    public float EntityDataFourAccesses()
    {
        var sum = 0f;
        var archetypes = _world.Archetypes;
        foreach (var entity in _entities)
        {
            ref var data = ref _world.GetEntityData(entity);
            sum += data.Get<Transform>(archetypes).X + data.Get<Velocity>(archetypes).X;
            data.Get<Transform>(archetypes).Y = 1;
            data.Get<Velocity>(archetypes).Y = 1;
        }

        return sum;
    }

    /// <summary>
    ///     The same accesses, but the <see cref="EntityData"/> is looked up and its chunk resolved once.
    /// </summary>
    [Benchmark]
    public float ChunkFourAccesses()
    {
        var sum = 0f;
        var archetypes = _world.Archetypes;
        foreach (var entity in _entities)
        {
            ref var data = ref _world.GetEntityData(entity);
            ref var chunk = ref data.GetChunk(archetypes);
            var index = data.Slot.Index;
            sum += chunk.Get<Transform>(index).X + chunk.Get<Velocity>(index).X;
            chunk.Get<Transform>(index).Y = 1;
            chunk.Get<Velocity>(index).Y = 1;
        }

        return sum;
    }
}
