using Arch.Core;
using Arch.Core.Utils;

namespace Arch.Benchmarks;

/// <summary>
///     Measures <see cref="Query.Matches"/> of queries without and with an any, and exclusive queries, against many archetypes.
/// </summary>
[HtmlExporter]
[MemoryDiagnoser]
public class QueryMatchesBenchmark
{
    private static readonly ComponentType[] _types =
    {
        typeof(byte), typeof(sbyte), typeof(short), typeof(ushort), typeof(int), typeof(uint), typeof(long),
        typeof(ulong), typeof(float), typeof(double), typeof(decimal)
    };

    [Params(2000)] public int ArchetypeAmount;
    [Params(100)] public int QueryAmount;

    private World _world;
    private BitSet[] _bitSets;
    private Query[] _allQueries;
    private Query[] _allNoneQueries;
    private Query[] _anyQueries;
    private Query[] _exclusiveQueries;

    private static ComponentType[] Subset(int bits)
    {
        return _types.Where((_, index) => (bits & (1 << index)) != 0).ToArray();
    }

    [GlobalSetup]
    public void Setup()
    {
        _world = World.Create();
        for (var index = 1; index <= ArchetypeAmount; index++)
        {
            _world.Create(Subset(index));
        }

        _bitSets = _world.Archetypes.AsSpan().ToArray().Select(archetype => archetype.BitSet).ToArray();

        var random = new Random(0);
        _allQueries = CreateQueries(random, bits => new QueryDescription(all: Subset(bits & 0b111)));
        _allNoneQueries = CreateQueries(random, bits => new QueryDescription(all: Subset(bits & 0b11), none: Subset(bits >> 8 & 0b11)));
        _anyQueries = CreateQueries(random, bits => new QueryDescription(all: Subset(bits & 0b11), any: Subset(bits >> 2 & 0b111111), none: Subset(bits >> 8 & 0b11)));
        _exclusiveQueries = CreateQueries(random, bits => new QueryDescription(exclusive: Subset(bits | 1)));
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        World.Destroy(_world);
    }

    private Query[] CreateQueries(Random random, Func<int, QueryDescription> create)
    {
        return Enumerable.Range(0, QueryAmount).Select(_ => _world.Query(create(random.Next(1 << _types.Length)))).ToArray();
    }

    private int CountMatches(Query[] queries)
    {
        var matches = 0;
        foreach (var query in queries)
        {
            foreach (var bitSet in _bitSets)
            {
                matches += query.Matches(bitSet) ? 1 : 0;
            }
        }

        return matches;
    }

    [Benchmark]
    public int All()
    {
        return CountMatches(_allQueries);
    }

    [Benchmark]
    public int AllNone()
    {
        return CountMatches(_allNoneQueries);
    }

    [Benchmark]
    public int AllAnyNone()
    {
        return CountMatches(_anyQueries);
    }

    [Benchmark]
    public int Exclusive()
    {
        return CountMatches(_exclusiveQueries);
    }
}
