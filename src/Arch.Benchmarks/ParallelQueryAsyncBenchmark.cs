using Arch.Core;
using Schedulers;

namespace Arch.Benchmarks;

/// <summary>
///     The query that does not block, and two queries that do not touch the same entities at the same time.
/// </summary>
[MemoryDiagnoser]
public class ParallelQueryAsyncBenchmark
{
    private static readonly QueryDescription _plain = new QueryDescription().WithAll<Transform, Velocity>().WithNone<Health>();
    private static readonly QueryDescription _withHealth = new QueryDescription().WithAll<Transform, Velocity, Health>();

    private JobScheduler _jobScheduler;
    private World _world;

    [Params(50_000, 200_000)]
    public int Entities;

    [GlobalSetup]
    public void Setup()
    {
        _jobScheduler = new JobScheduler();
        World.SharedJobScheduler = _jobScheduler;
        _world = World.Create();
        _world.Create<Transform, Velocity>(Entities);
        _world.Create<Transform, Velocity, Health>(Entities);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        World.SharedJobScheduler = null;
        _jobScheduler.Dispose();
        World.Destroy(_world);
    }

    private static IForEachJob<ParallelQueryBenchmark.Work, Transform, Velocity> Job()
    {
        return new IForEachJob<ParallelQueryBenchmark.Work, Transform, Velocity> { ForEach = new ParallelQueryBenchmark.Work() };
    }

    /// <summary>One query at a time, the calling thread waits for each.</summary>
    [Benchmark(Baseline = true)]
    public void TwoQueriesOneAfterTheOther()
    {
        var update = new ParallelQueryBenchmark.Work();
        _world.InlineParallelQuery<ParallelQueryBenchmark.Work, Transform, Velocity>(in _plain, ref update);
        _world.InlineParallelQuery<ParallelQueryBenchmark.Work, Transform, Velocity>(in _withHealth, ref update);
    }

    /// <summary>Both queries are scheduled first and share the threads.</summary>
    [Benchmark]
    public void TwoQueriesAtOnce()
    {
        var first = _world.ScheduleInlineParallelChunkQuery(in _plain, Job());
        var second = _world.ScheduleInlineParallelChunkQuery(in _withHealth, Job());
        _jobScheduler.Wait(first);
        _jobScheduler.Wait(second);
    }

    /// <summary>One query that does not block, then waits. Shows what scheduling it costs.</summary>
    [Benchmark]
    public void ScheduledQueryAndWait()
    {
        var handle = _world.ScheduleInlineParallelChunkQuery(in _plain, Job());
        _jobScheduler.Wait(handle);
    }
}
