using System;
using Arch.Core;
using Arch.Core.Extensions;
using BenchmarkDotNet.Attributes;
using Friflo.Engine.ECS;
using Frent;
using Svelto.ECS;

namespace Arch.Benchmarks.Comparison;

/// <summary>
///     Reads one component and writes another one of single entities, in the order they were created and in random order.
///     Arch is measured through the world, through the entity and with the entity data looked up once.
/// </summary>
[MemoryDiagnoser]
public class GetSetBenchmark
{
    [Params(100_000)] public int EntityCount;
    [Params(false, true)] public bool RandomOrder;

    private Core.World _arch;
    private Core.Entity[] _archEntities;
    private Frent.World _frent;
    private Frent.Entity[] _frentEntities;
    private EntityStore _friflo;
    private Friflo.Engine.ECS.Entity[] _frifloEntities;
    private DefaultEcs.World _defaultEcs;
    private DefaultEcs.Entity[] _defaultEntities;
    private SveltoContext _svelto;
    private uint[] _ids;

    [GlobalSetup]
    public void Setup()
    {
        _arch = Core.World.Create();
        _archEntities = new Core.Entity[EntityCount];
        _frent = new Frent.World();
        _frentEntities = new Frent.Entity[EntityCount];
        _friflo = new EntityStore(PidType.UsePidAsId);
        _frifloEntities = new Friflo.Engine.ECS.Entity[EntityCount];
        _defaultEcs = new DefaultEcs.World();
        _defaultEntities = new DefaultEcs.Entity[EntityCount];

        for (var index = 0; index < EntityCount; index++)
        {
            _archEntities[index] = _arch.Create(new ArchA1 { Value = index }, new ArchA2());
            _frentEntities[index] = _frent.Create<FrentC1, FrentC2>(new FrentC1 { Value = index }, default);
            _frifloEntities[index] = _friflo.CreateEntity(new FrifloC1 { Value = index }, new FrifloC2());
            var entity = _defaultEcs.CreateEntity();
            entity.Set(new DefaultC1 { Value = index });
            entity.Set<DefaultC2>();
            _defaultEntities[index] = entity;
        }

        _svelto = new SveltoContext();
        _svelto.Create(EntityCount);

        _ids = new uint[EntityCount];
        for (var index = 0; index < EntityCount; index++)
        {
            _ids[index] = (uint)index;
        }

        if (RandomOrder)
        {
            var random = new Random(42);
            random.Shuffle(_ids);
            random.Shuffle(_archEntities);
            random.Shuffle(_frentEntities);
            random.Shuffle(_frifloEntities);
            random.Shuffle(_defaultEntities);
        }
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        Core.World.Destroy(_arch);
        _frent.Dispose();
        _defaultEcs.Dispose();
        _svelto.Dispose();
    }

    [Benchmark]
    public int Arch_World()
    {
        var sum = 0;
        foreach (var entity in _archEntities)
        {
            sum += _arch.Get<ArchA1>(entity).Value;
            _arch.Set(entity, new ArchA2 { Value = sum });
        }

        return sum;
    }

    [Benchmark]
    public int Arch_Entity()
    {
        var sum = 0;
        foreach (var entity in _archEntities)
        {
            sum += entity.Get<ArchA1>().Value;
            entity.Set(new ArchA2 { Value = sum });
        }

        return sum;
    }

    [Benchmark]
    public int Arch_EntityData()
    {
        var sum = 0;
        var archetypes = _arch.Archetypes;
        foreach (var entity in _archEntities)
        {
            ref var data = ref _arch.GetEntityData(entity);
            sum += data.Get<ArchA1>(archetypes).Value;
            data.Set(archetypes, new ArchA2 { Value = sum });
        }

        return sum;
    }

    [Benchmark]
    public int Frent_Entity()
    {
        var sum = 0;
        foreach (var entity in _frentEntities)
        {
            sum += entity.Get<FrentC1>().Value;
            entity.Get<FrentC2>() = new FrentC2 { Value = sum };
        }

        return sum;
    }

    [Benchmark]
    public int Friflo_Entity()
    {
        var sum = 0;
        foreach (var entity in _frifloEntities)
        {
            sum += entity.GetComponent<FrifloC1>().Value;
            entity.GetComponent<FrifloC2>() = new FrifloC2 { Value = sum };
        }

        return sum;
    }

    [Benchmark]
    public int DefaultEcs_Entity()
    {
        var sum = 0;
        foreach (var entity in _defaultEntities)
        {
            sum += entity.Get<DefaultC1>().Value;
            entity.Set(new DefaultC2 { Value = sum });
        }

        return sum;
    }

    [Benchmark]
    public int Svelto_EntitiesDb()
    {
        var sum = 0;
        var entitiesDb = _svelto.Queries.entitiesDB;
        foreach (var id in _ids)
        {
            var egid = new EGID(id, SveltoContext.Group);
            sum += entitiesDb.QueryEntitiesAndIndex<SveltoC1>(egid, out var index1)[index1].Value;
            entitiesDb.QueryEntitiesAndIndex<SveltoC2>(egid, out var index2)[index2] = new SveltoC2 { Value = sum };
        }

        return sum;
    }
}
