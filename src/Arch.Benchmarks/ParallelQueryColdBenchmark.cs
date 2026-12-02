using Arch.Core;
using BenchmarkDotNet.Jobs;
using Schedulers;

namespace Arch.Benchmarks;

/// <summary>
///     The first parallel query after a pause of a few milliseconds, like the first one of a frame, over one archetype of different sizes.
///     The worker threads have gone to sleep by then, so waking them up is part of the time.
///     Every invocation is measured on its own, so look at the median: single wake-ups can take much longer than the rest.
/// </summary>
[MemoryDiagnoser]
[SimpleJob(RunStrategy.Monitoring, warmupCount: 5, iterationCount: 60)]
public class ParallelQueryColdBenchmark
{
    private static readonly QueryDescription _description = new QueryDescription().WithAll<Transform, Velocity>();

    private JobScheduler _jobScheduler;
    private World _world;

    [Params(10_000, 50_000, 200_000, 1_000_000)]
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

    [IterationSetup]
    public void Pause()
    {
        Thread.Sleep(5);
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
