using System;
using System.Collections.Generic;
using Arch.Benchmarks.Comparison.Adapters;

namespace Arch.Benchmarks.Comparison.Runners;

/// <summary>
///     Fills a world, destroys almost all entities and measures how much managed memory is still in use afterwards,
///     once without and once with giving memory back, for the libraries that can do that.
/// </summary>
public static class MemoryRunner
{
    private const int EntityCount = 1_000_000;
    private const int Remaining = EntityCount / 20;
    private const double Megabyte = 1024 * 1024;

    public static void Run()
    {
        Console.WriteLine($"{EntityCount:N0} entities are created, then {EntityCount - Remaining:N0} are destroyed. Managed memory in MB after a full garbage collection.");
        Console.WriteLine();
        Console.WriteLine("| Library | Empty world | With all entities | After destroying 95% | After trimming | Trimming |");
        Console.WriteLine("|---|---:|---:|---:|---:|---|");

        foreach (var factory in EcsAdapters.Factories)
        {
            Measure(factory);
        }
    }

    private static void Measure(Func<int, IEcsAdapter> factory)
    {
        var baseline = Memory();
        using var adapter = factory(EntityCount);
        var empty = Memory() - baseline;

        for (var index = 0; index < EntityCount; index++)
        {
            adapter.CreateOne();
        }

        var full = Memory() - baseline;
        adapter.DestroyNext(EntityCount - Remaining);
        var destroyed = Memory() - baseline;

        var trimmed = adapter.TryTrim();
        var afterTrim = Memory() - baseline;

        Console.WriteLine($"| {adapter.Name} | {empty:F1} | {full:F1} | {destroyed:F1} | {(trimmed ? afterTrim.ToString("F1") : "-")} | {(trimmed ? "yes" : "no way to")} |");
    }

    /// <summary>The entities of the adapter itself are part of every number, they are an array of the same length for all libraries.</summary>
    private static double Memory()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        return GC.GetTotalMemory(forceFullCollection: true) / Megabyte;
    }
}
