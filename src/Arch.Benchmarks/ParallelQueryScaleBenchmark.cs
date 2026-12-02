using Arch.Core;
using Schedulers;

namespace Arch.Benchmarks;

/// <summary>
///     Parallel queries over one archetype of different sizes, called back to back, so the worker threads are awake.
/// </summary>
[MemoryDiagnoser]
public class ParallelQueryScaleBenchmark
{
    private static readonly QueryDescription _description = new QueryDescription().WithAll<Transform, Velocity>();

    private JobScheduler _jobScheduler;
    private World _world;

    [Params(2_000, 10_000, 50_000, 200_000)]
    public int Entities;

    [GlobalSetup]
    public void Setup()
    {
        _jobScheduler = new JobScheduler();
        World.SharedJobScheduler = _jobScheduler;
        _world = World.Create();
        _world.Create<Transform, Velocity>(Entities);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        World.SharedJobScheduler = null;
        _jobScheduler.Dispose();
        World.Destroy(_world);
    }

    [Benchmark(Baseline = true)]
    public void Serial()
    {
        var update = new ParallelQueryBenchmark.Work();
        _world.InlineQuery<ParallelQueryBenchmark.Work, Transform, Velocity>(in _description, ref update);
    }

    [Benchmark]
    public void Parallel()
    {
        var update = new ParallelQueryBenchmark.Work();
        _world.InlineParallelQuery<ParallelQueryBenchmark.Work, Transform, Velocity>(in _description, ref update);
    }
}
