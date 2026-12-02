using Arch.Core;

namespace Arch.Benchmarks;

/// <summary>
///     Measures the clearing that releases component references when <see cref="Entity"/>s leave a <see cref="Chunk"/>,
///     once for components that hold references and once for components that do not.
///     Both benchmarks can be repeated without recreating the <see cref="Entity"/>s.
/// </summary>
[HtmlExporter]
[MemoryDiagnoser]
public class ReleaseReferencesBenchmark
{
    private struct Reference
    {
        public object? Target;
    }

    private struct Value
    {
        public long First, Second;
    }

    private static readonly QueryDescription _referenceQuery = new QueryDescription().WithAll<Reference>();
    private static readonly QueryDescription _valueQuery = new QueryDescription().WithAll<Value>();

    [Params(100000)] public int Amount;
    [Params(512, 16384, 65536)] public int ChunkSizeInBytes;

    private World _world;
    private Archetype _referenceArchetype;
    private Archetype _valueArchetype;

    [GlobalSetup]
    public void Setup()
    {
        _world = World.Create(ChunkSizeInBytes, 4);
        _world.Create<Reference, Health>(Amount);
        _world.Create<Value, Health>(Amount);

        _world.TryGetArchetype(new Signature(typeof(Reference), typeof(Health)), out _referenceArchetype);
        _world.TryGetArchetype(new Signature(typeof(Value), typeof(Health)), out _valueArchetype);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        World.Destroy(_world);
    }

    /// <summary>
    ///     Clears every chunk and gives it its count back, so the next call clears the same amount.
    /// </summary>
    private static void ClearChunks(Archetype archetype)
    {
        for (var index = 0; index < archetype.ChunkCount; index++)
        {
            ref var chunk = ref archetype.GetChunk(index);
            var count = chunk.Count;
            chunk.Clear();
            chunk.Count = count;
        }
    }

    [Benchmark]
    public void ClearChunksOfReferences()
    {
        ClearChunks(_referenceArchetype);
    }

    [Benchmark]
    public void ClearChunksOfValues()
    {
        ClearChunks(_valueArchetype);
    }

    [Benchmark]
    public void AddAndRemoveReferences()
    {
        _world.Add<Velocity>(_referenceQuery);
        _world.Remove<Velocity>(_referenceQuery);
    }

    [Benchmark]
    public void AddAndRemoveValues()
    {
        _world.Add<Velocity>(_valueQuery);
        _world.Remove<Velocity>(_valueQuery);
    }
}
