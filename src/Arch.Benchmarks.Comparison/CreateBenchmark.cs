using System;
using Arch.Core;
using BenchmarkDotNet.Attributes;
using Friflo.Engine.ECS;
using Frent;
using ComponentType = Arch.Core.ComponentType;
using Signature = Arch.Core.Signature;

namespace Arch.Benchmarks.Comparison;

/// <summary>
///     Creates entities with two components in a new world, one by one with every way Arch has and in bulk.
///     Frent and Friflo create from a type or archetype they have already resolved, Arch has to resolve it for every entity except in bulk.
/// </summary>
[MemoryDiagnoser]
public class CreateBenchmark
{
    [Params(100_000)] public int EntityCount;

    private static readonly ComponentType[] _archTypes = [typeof(ArchA1), typeof(ArchA2)];
    private static readonly Signature _archSignature = new(_archTypes);

    private Core.World _arch;
    private Frent.World _frent;
    private EntityStore _friflo;
    private DefaultEcs.World _defaultEcs;
    private SveltoContext _svelto;

    [IterationSetup]
    public void Setup()
    {
        _arch = Core.World.Create();
        _frent = new Frent.World();
        _friflo = new EntityStore(PidType.UsePidAsId);
        _defaultEcs = new DefaultEcs.World();
        _svelto = new SveltoContext();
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
    public void Arch_OneByOne_Types()
    {
        _arch.EnsureCapacity(in _archSignature, EntityCount);
        for (var index = 0; index < EntityCount; index++)
        {
            _arch.Create(_archTypes);
        }
    }

    [Benchmark]
    public void Arch_OneByOne_Signature()
    {
        _arch.EnsureCapacity(in _archSignature, EntityCount);
        for (var index = 0; index < EntityCount; index++)
        {
            _arch.Create(in _archSignature);
        }
    }

    [Benchmark]
    public void Arch_OneByOne_Generic()
    {
        _arch.EnsureCapacity<ArchA1, ArchA2>(EntityCount);
        for (var index = 0; index < EntityCount; index++)
        {
            _arch.Create<ArchA1, ArchA2>();
        }
    }

    [Benchmark]
    public void Arch_OneByOne_Values()
    {
        _arch.EnsureCapacity<ArchA1, ArchA2>(EntityCount);
        for (var index = 0; index < EntityCount; index++)
        {
            _arch.Create(new ArchA1(), new ArchA2());
        }
    }

    [Benchmark]
    public void Arch_Bulk() => _arch.Create<ArchA1, ArchA2>(EntityCount);

    [Benchmark]
    public void Frent_OneByOne()
    {
        for (var index = 0; index < EntityCount; index++)
        {
            _frent.Create<FrentC1, FrentC2>(default, default);
        }
    }

    [Benchmark]
    public void Frent_Bulk()
    {
        var chunks = _frent.CreateMany<FrentC1, FrentC2>(EntityCount);
        chunks.Span2 = chunks.Span2[..chunks.Span1.Length];
        for (var index = 0; index < chunks.Span1.Length; index++)
        {
            chunks.Span1[index] = default;
            chunks.Span2[index] = default;
        }
    }

    [Benchmark]
    public void Friflo_OneByOne()
    {
        _friflo.EnsureCapacity(EntityCount);
        var archetype = _friflo.GetArchetype(ComponentTypes.Get<FrifloC1, FrifloC2>());
        archetype.EnsureCapacity(EntityCount);
        for (var index = 0; index < EntityCount; index++)
        {
            archetype.CreateEntity();
        }
    }

    [Benchmark]
    public void Friflo_OneByOne_Values()
    {
        for (var index = 0; index < EntityCount; index++)
        {
            _friflo.CreateEntity(new FrifloC1(), new FrifloC2());
        }
    }

    [Benchmark]
    public void DefaultEcs_OneByOne()
    {
        for (var index = 0; index < EntityCount; index++)
        {
            var entity = _defaultEcs.CreateEntity();
            entity.Set<DefaultC1>();
            entity.Set<DefaultC2>();
        }
    }

    [Benchmark]
    public void Svelto_OneByOne() => _svelto.Create(EntityCount);
}
