using System;
using Arch.Core;
using BenchmarkDotNet.Attributes;
using Friflo.Engine.ECS;
using Frent;

namespace Arch.Benchmarks.Comparison;

/// <summary>
///     Adds a third component to every entity and removes it again. Svelto.ECS entities have a fixed set of components and are not part of it.
/// </summary>
[MemoryDiagnoser]
public class AddRemoveBenchmark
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

    [GlobalSetup]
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
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        Core.World.Destroy(_arch);
        _frent.Dispose();
        _defaultEcs.Dispose();
    }

    [Benchmark]
    public void Arch_OneByOne()
    {
        foreach (var entity in _archEntities)
        {
            _arch.Add<ArchA3>(entity);
        }

        foreach (var entity in _archEntities)
        {
            _arch.Remove<ArchA3>(entity);
        }
    }

    [Benchmark]
    public void Arch_Query()
    {
        _arch.Add<ArchA3>(in _archDescription);
        _arch.Remove<ArchA3>(in _archDescription);
    }

    [Benchmark]
    public void Frent_OneByOne()
    {
        foreach (var entity in _frentEntities)
        {
            entity.Add(new FrentC3());
        }

        foreach (var entity in _frentEntities)
        {
            entity.Remove<FrentC3>();
        }
    }

    [Benchmark]
    public void Friflo_OneByOne()
    {
        foreach (var entity in _frifloEntities)
        {
            entity.AddComponent<FrifloC3>();
        }

        foreach (var entity in _frifloEntities)
        {
            entity.RemoveComponent<FrifloC3>();
        }
    }

    [Benchmark]
    public void DefaultEcs_OneByOne()
    {
        foreach (var entity in _defaultEntities)
        {
            entity.Set<DefaultC3>();
        }

        foreach (var entity in _defaultEntities)
        {
            entity.Remove<DefaultC3>();
        }
    }
}
