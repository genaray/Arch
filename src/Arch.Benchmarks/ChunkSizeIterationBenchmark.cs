using Arch.Core;

namespace Arch.Benchmarks;

/// <summary>
///     Measures iterating two components through the chunks of a query, for different chunk sizes,
///     compared to iterating two plain arrays that hold all entities in one piece.
/// </summary>
[HtmlExporter]
[MemoryDiagnoser]
public class ChunkSizeIterationBenchmark
{
    private static readonly QueryDescription _description = new QueryDescription().WithAll<Transform, Velocity>();
    private const float Dt = 0.016f;

    [Params(100000, 1000000)] public int Amount;
    [Params(16384, 65536, 262144)] public int ChunkSizeInBytes;

    private World _world;
    private Query _query;
    private Transform[] _transforms;
    private Velocity[] _velocities;

    [GlobalSetup]
    public void Setup()
    {
        _world = World.Create(ChunkSizeInBytes, 4);
        _transforms = new Transform[Amount];
        _velocities = new Velocity[Amount];
        for (var index = 0; index < Amount; index++)
        {
            _world.Create(new Transform { X = index, Y = index }, new Velocity { X = 1, Y = 2 });
            _velocities[index] = new Velocity { X = 1, Y = 2 };
        }

        _query = _world.Query(in _description);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        World.Destroy(_world);
    }

    private static void Update(ref Transform transform, ref Velocity velocity)
    {
        transform.X += velocity.X * Dt;
        transform.Y += velocity.Y * Dt;
    }

    [Benchmark(Baseline = true)]
    public void OneContiguousArray()
    {
        ref var firstTransform = ref _transforms[0];
        ref var firstVelocity = ref _velocities[0];
        for (var index = 0; index < _transforms.Length; index++)
        {
            Update(ref Unsafe.Add(ref firstTransform, index), ref Unsafe.Add(ref firstVelocity, index));
        }
    }

    [Benchmark]
    public void Chunks()
    {
        foreach (ref var chunk in _query)
        {
            ref var firstTransform = ref chunk.GetFirst<Transform>();
            ref var firstVelocity = ref chunk.GetFirst<Velocity>();
            foreach (var index in chunk)
            {
                Update(ref Unsafe.Add(ref firstTransform, index), ref Unsafe.Add(ref firstVelocity, index));
            }
        }
    }
}
