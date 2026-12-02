using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Arch.Benchmarks.Comparison.Adapters;

namespace Arch.Benchmarks.Comparison.Runners;

/// <summary>
///     Creates entities one by one without reserving memory and measures how long every single create takes.
///     An average hides what a game feels: the creates in which a library has to grow its memory or the garbage collector runs.
/// </summary>
public static class LatencyRunner
{
    private const int EntityCount = 1_000_000;
    private const int Rounds = 5;

    public static void Run()
    {
        Console.WriteLine($"Creating {EntityCount:N0} entities one by one without reserving memory, {Rounds} rounds, the median of the rounds. Times in microseconds.");
        Console.WriteLine();
        Console.WriteLine("| Library | Mean | 99th percentile | 99.9th percentile | Longest create | Creates over 1 ms | Collections gen 0 / 1 / 2 |");
        Console.WriteLine("|---|---:|---:|---:|---:|---:|---|");

        foreach (var factory in EcsAdapters.Factories)
        {
            Warmup(factory);
            var rounds = Enumerable.Range(0, Rounds).Select(_ => Measure(factory)).ToList();
            Print(rounds);
        }
    }

    private static void Warmup(Func<int, IEcsAdapter> factory)
    {
        using var adapter = factory(EntityCount / 5);
        for (var index = 0; index < EntityCount / 5; index++)
        {
            adapter.CreateOne();
        }
    }

    private static Round Measure(Func<int, IEcsAdapter> factory)
    {
        var durations = new long[EntityCount];
        using var adapter = factory(EntityCount);
        GC.Collect();
        var collections = (GC.CollectionCount(0), GC.CollectionCount(1), GC.CollectionCount(2));

        for (var index = 0; index < EntityCount; index++)
        {
            var start = Stopwatch.GetTimestamp();
            adapter.CreateOne();
            durations[index] = Stopwatch.GetTimestamp() - start;
        }

        var microseconds = durations.Select(ticks => ticks * 1_000_000.0 / Stopwatch.Frequency).Order().ToArray();
        return new Round(adapter.Name, microseconds,
            (GC.CollectionCount(0) - collections.Item1, GC.CollectionCount(1) - collections.Item2, GC.CollectionCount(2) - collections.Item3));
    }

    private static void Print(List<Round> rounds)
    {
        var median = rounds.OrderBy(round => round.Longest).ElementAt(rounds.Count / 2);
        Console.WriteLine($"| {median.Name} | {median.Mean:F2} | {median.Percentile(0.99):F2} | {median.Percentile(0.999):F1} | {median.Longest:F0} | {median.Over(1000)} | {median.Collections.Item1} / {median.Collections.Item2} / {median.Collections.Item3} |");
    }

    private sealed record Round(string Name, double[] Sorted, (int, int, int) Collections)
    {
        public double Mean => Sorted.Average();
        public double Longest => Sorted[^1];
        public double Percentile(double fraction) => Sorted[(int)(Sorted.Length * fraction)];
        public int Over(double microseconds) => Sorted.Count(value => value > microseconds);
    }
}
