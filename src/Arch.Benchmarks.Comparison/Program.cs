using System.Linq;
using Arch.Benchmarks.Comparison.Runners;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Running;

namespace Arch.Benchmarks.Comparison;

/// <summary>
///     Compares Arch with DefaultEcs, Friflo.Engine.ECS, Frent and Svelto.ECS.
///     Run one category: dotnet run -c Release -- --job short --filter "*IterationBenchmark*"
///     Run the measurements that are not BenchmarkDotNet benchmarks: dotnet run -c Release -- latency, or: -- memory
/// </summary>
public static class Program
{
    public static void Main(string[] args)
    {
        switch (args.FirstOrDefault())
        {
            case "latency":
                LatencyRunner.Run();
                return;
            case "memory":
                MemoryRunner.Run();
                return;
        }

        var config = DefaultConfig.Instance.WithOptions(ConfigOptions.DisableOptimizationsValidator);
        BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args, config);
    }
}
