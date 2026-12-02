using System;
using Arch.Core;
using BenchmarkDotNet.Attributes;
using Friflo.Engine.ECS;
using Frent;

namespace Arch.Benchmarks.Comparison;

/// <summary>
///     Destroys all entities, in the order they were created.
/// </summary>
[MemoryDiagnoser]
public class DestroyBenchmark
{
    [Params(100_000, 1_000_000)] public int EntityCount;

    private static readonly QueryDescription _archDescription = new QueryDescription().WithAll<ArchA1, ArchA2>();

    private Core.World _arch;
    private Core.Entity[] _archEntities;
    private Frent.World _frent;
    private Frent.Entity[] _frentEntities;
    private EntityStore _friflo;
    private Friflo.Engine.ECS.Entity[] _frifloEntities;
    private DefaultEcs.World _defaultEcs;
    private DefaultEcs.Entity[] _defaultEntities;
    private SveltoContext _svelto;

    [IterationSetup]
    public void Setup()
    {
        _arch = Core.World.Create();
        _archEntities = new Core.Entity[EntityCount];
        for (var index = 0; index < EntityCount; index++)
        {
            _archEntities[index] = _arch.Create(new ArchA1(), new ArchA2());
        }

        _frent = new Frent.World();
        _frentEntities = new Frent.Entity[EntityCount];
        for (var index = 0; index < EntityCount; index++)
        {
            _frentEntities[index] = _frent.Create<FrentC1, FrentC2>(default, default);
        }

        _friflo = new EntityStore(PidType.UsePidAsId);
        _frifloEntities = new Friflo.Engine.ECS.Entity[EntityCount];
        for (var index = 0; index < EntityCount; index++)
        {
            _frifloEntities[index] = _friflo.CreateEntity(new FrifloC1(), new FrifloC2());
        }

        _defaultEcs = new DefaultEcs.World();
        _defaultEntities = new DefaultEcs.Entity[EntityCount];
        for (var index = 0; index < EntityCount; index++)
        {
            var entity = _defaultEcs.CreateEntity();
            entity.Set<DefaultC1>();
            entity.Set<DefaultC2>();
            _defaultEntities[index] = entity;
        }

        _svelto = new SveltoContext();
        _svelto.Create(EntityCount);
    }

    [IterationCleanup]
    public void Cleanup()
    {
        Core.World.Destroy(_arch);
        _frent.Dispose();
        _defaultEcs.Dispose();
        _svelto.Dispose();
    }

    [Benchmark]
    public void Arch_OneByOne()
    {
        foreach (var entity in _archEntities)
        {
            _arch.Destroy(entity);
        }
    }

    [Benchmark]
    public void Arch_Query() => _arch.Destroy(in _archDescription);

    [Benchmark]
    public void Frent_Delete()
    {
        foreach (var entity in _frentEntities)
        {
            entity.Delete();
        }
    }

    [Benchmark]
    public void Friflo_DeleteEntity()
    {
        foreach (var entity in _frifloEntities)
        {
            entity.DeleteEntity();
        }
    }

    [Benchmark]
    public void DefaultEcs_Dispose()
    {
        foreach (var entity in _defaultEntities)
        {
            entity.Dispose();
        }
    }

    [Benchmark]
    public void Svelto_RemoveEntity()
    {
        for (uint id = 0; id < EntityCount; id++)
        {
            _svelto.Functions.RemoveEntity<SveltoContext.Descriptor>(id, SveltoContext.Group);
        }

        _svelto.Scheduler.SubmitEntities();
    }
}
