using Arch.Core;
using BenchmarkDotNet.Attributes;
using Friflo.Engine.ECS;
using Frent;
using Signature = Arch.Core.Signature;
using ComponentType = Arch.Core.ComponentType;

namespace Arch.Benchmarks.Comparison;

/// <summary>
///     Lets a world grow from nothing, without reserving memory first. Arch adds chunks of a fixed size, the others have to grow arrays.
///     The columns for the garbage collections show how often that touched the heap.
/// </summary>
[MemoryDiagnoser]
public class GrowthBenchmark
{
    [Params(1_000_000)] public int EntityCount;

    private static readonly Signature _archSignature = new(typeof(ArchA1), typeof(ArchA2));

    private Core.World _arch;
    private Frent.World _frent;
    private EntityStore _friflo;
    private DefaultEcs.World _defaultEcs;

    [IterationSetup]
    public void Setup()
    {
        _arch = Core.World.Create();
        _frent = new Frent.World();
        _friflo = new EntityStore(PidType.UsePidAsId);
        _defaultEcs = new DefaultEcs.World();
    }

    [IterationCleanup]
    public void Cleanup()
    {
        Core.World.Destroy(_arch);
        _frent.Dispose();
        _defaultEcs.Dispose();
    }

    [Benchmark]
    public void Arch()
    {
        for (var index = 0; index < EntityCount; index++)
        {
            _arch.Create(in _archSignature);
        }
    }

    [Benchmark]
    public void Frent()
    {
        for (var index = 0; index < EntityCount; index++)
        {
            _frent.Create<FrentC1, FrentC2>(default, default);
        }
    }

    [Benchmark]
    public void Friflo()
    {
        var archetype = _friflo.GetArchetype(ComponentTypes.Get<FrifloC1, FrifloC2>());
        for (var index = 0; index < EntityCount; index++)
        {
            archetype.CreateEntity();
        }
    }

    [Benchmark]
    public void DefaultEcs()
    {
        for (var index = 0; index < EntityCount; index++)
        {
            var entity = _defaultEcs.CreateEntity();
            entity.Set<DefaultC1>();
            entity.Set<DefaultC2>();
        }
    }
}
