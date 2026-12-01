using Arch.Core;

namespace Arch.Benchmarks;

/// <summary>
///     Measures the structural changes of all entities matching a <see cref="QueryDescription"/>, with components that hold references and components that do not.
/// </summary>
[HtmlExporter]
[MemoryDiagnoser]
public class BulkStructuralChangeBenchmark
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

    [Params(1000000)] public int Amount;
    [Params(512, 16384)] public int ChunkSizeInBytes;

    private World _world;

    [GlobalSetup]
    public void Setup()
    {
        _world = World.Create(ChunkSizeInBytes, 4);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        World.Destroy(_world);
    }

    [IterationSetup]
    public void CreateEntities()
    {
        _world.Create<Reference, Health>(Amount);
        _world.Create<Value, Health>(Amount);
    }

    [IterationCleanup]
    public void DestroyEntities()
    {
        _world.Destroy(_referenceQuery);
        _world.Destroy(_valueQuery);
    }

    [Benchmark]
    public void DestroyReferences()
    {
        _world.Destroy(_referenceQuery);
    }

    [Benchmark]
    public void DestroyValues()
    {
        _world.Destroy(_valueQuery);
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
