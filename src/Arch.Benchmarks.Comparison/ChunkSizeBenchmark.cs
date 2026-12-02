using Arch.Core;
using BenchmarkDotNet.Attributes;
using Friflo.Engine.ECS;
using Frent;
using Frent.Systems;
using Schedulers;

namespace Arch.Benchmarks.Comparison;

/// <summary>
///     Iterates two components with different chunk sizes of Arch. Frent and Friflo keep all components of an archetype in one array and have no chunk size,
///     they are measured as often as Arch and show what that costs or gains.
/// </summary>
[MemoryDiagnoser]
public class ChunkSizeBenchmark
{
    [Params(100_000, 1_000_000)] public int EntityCount;
    [Params(16_384, 65_536, 262_144)] public int ChunkSizeInBytes;

    private static readonly QueryDescription _archDescription = new QueryDescription().WithAll<ArchA1, ArchA2>();

    private Core.World _arch;
    private Core.Query _archQuery;
    private JobScheduler _jobScheduler;
    private Frent.World _frent;
    private Frent.Systems.Query _frentQuery;
    private EntityStore _friflo;
    private ArchetypeQuery<FrifloC1, FrifloC2> _frifloQuery;

    [GlobalSetup]
    public void Setup()
    {
        _jobScheduler = new JobScheduler();
        Core.World.SharedJobScheduler = _jobScheduler;
        _arch = Core.World.Create(ChunkSizeInBytes);
        _arch.Create<ArchA1, ArchA2>(EntityCount, default, new ArchA2 { Value = 1 });
        _archQuery = _arch.Query(in _archDescription);

        _frent = new Frent.World();
        _friflo = new EntityStore(PidType.UsePidAsId);
        for (var index = 0; index < EntityCount; index++)
        {
            _frent.Create<FrentC1, FrentC2>(default, new FrentC2 { Value = 1 });
            _friflo.CreateEntity(new FrifloC1(), new FrifloC2 { Value = 1 });
        }

        _frentQuery = _frent.Query<With<FrentC1>, With<FrentC2>>();
        _frifloQuery = _friflo.Query<FrifloC1, FrifloC2>();
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _jobScheduler.Dispose();
        _frent.Dispose();
    }

    [Benchmark]
    public void Arch_ChunkLoop_Span() => ArchLoops.Span(_archQuery);

    [Benchmark]
    public void Arch_ChunkLoop_Simd() => ArchLoops.Simd(_archQuery);

    [Benchmark]
    public void Frent_Simd() => FrentLoops.Simd(_frentQuery);

    [Benchmark]
    public void Friflo_Chunks() => FrifloLoops.Chunks(_frifloQuery);

    [Benchmark]
    public void Friflo_Simd() => FrifloLoops.Simd(_frifloQuery);
}
