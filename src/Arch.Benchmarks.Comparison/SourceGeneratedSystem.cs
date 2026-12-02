#if WITH_SOURCE_GENERATOR
using Arch.Core;
using Arch.System;

namespace Arch.Benchmarks.Comparison;

/// <summary>
///     A system whose query method is turned into an iteration by <c>Arch.System.SourceGenerator</c>, which generates <c>SumQuery(World)</c>.
/// </summary>
public sealed partial class SourceGeneratedSystem : BaseSystem<Core.World, float>
{
    public SourceGeneratedSystem(Core.World world) : base(world) { }

    [Query]
    private static void Sum(ref ArchA1 a, in ArchA2 b) => a.Value += b.Value;
}
#endif
