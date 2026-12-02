using Arch.Core;

namespace Arch.Benchmarks;

/// <summary>
///     Measures the parts of <see cref="World.Create(in Signature)"/> on their own, to see where the time of creating an entity goes.
///     The parts do not add up to the full create exactly, since each of them runs without the others.
/// </summary>
[HtmlExporter]
[MemoryDiagnoser]
public class CreateBreakdownBenchmark
{
    [Params(100_000)] public int Amount;

    private static readonly Signature _signature = new(typeof(Transform), typeof(Velocity));

    private World _world;
    private Archetype _archetype;

    [IterationSetup]
    public void Setup()
    {
        _world = World.Create();
        _archetype = _world.EnsureCapacity(in _signature, Amount);
    }

    [IterationCleanup]
    public void Cleanup()
    {
        World.Destroy(_world);
    }

    [Benchmark(Baseline = true)]
    public void FullCreate()
    {
        for (var index = 0; index < Amount; index++)
        {
            _world.Create(in _signature);
        }
    }

    [Benchmark]
    public void FindArchetype()
    {
        for (var index = 0; index < Amount; index++)
        {
            _world.GetOrCreate(in _signature);
        }
    }

    [Benchmark]
    public void EnsureEntityInfoCapacity()
    {
        for (var index = 0; index < Amount; index++)
        {
            _world.EntityInfo.EnsureCapacity(_world.Capacity);
        }
    }

    [Benchmark]
    public void AddToArchetype()
    {
        for (var index = 0; index < Amount; index++)
        {
            _archetype.Add(new Entity(index, 0), out _);
        }
    }

    [Benchmark]
    public void AddToEntityInfo()
    {
        for (var index = 0; index < Amount; index++)
        {
            _world.EntityInfo.Add(index, _archetype, new Slot(index & 255, index >> 8), 1);
        }
    }
}
