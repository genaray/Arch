using System.Runtime.InteropServices;
using Arch.Core;
using Microsoft.Xna.Framework;

namespace Arch.Samples.Simulation.Systems;

/// <summary>
///     The <see cref="MovementSystem"/> class
///     moves all particles by their velocity. It can do so in four ways, see <see cref="MovementMode"/>, to compare what each of them costs.
/// </summary>
public sealed class MovementSystem : ISimulationSystem
{
    private static readonly QueryDescription MovingParticles = new QueryDescription().WithAll<Position, Velocity>();

    private readonly World _world;
    private readonly ForEach<Position, Velocity> _moveDelegate;
    private float _deltaSeconds;

    /// <summary>
    ///     Initializes a new instance of the <see cref="MovementSystem"/> class.
    /// </summary>
    /// <param name="world">The <see cref="World"/> of the simulation.</param>
    public MovementSystem(World world)
    {
        _world = world;
        _moveDelegate = (ref Position position, ref Velocity velocity) => position.Value += velocity.Value * _deltaSeconds;
    }

    /// <summary>
    ///     How the particles are moved.
    /// </summary>
    public MovementMode Mode { get; set; } = MovementMode.SimdChunkQuery;

    /// <inheritdoc />
    public string Name => $"MOVEMENT ({Describe(Mode)})";

    /// <inheritdoc />
    public void Update(in FrameInput input)
    {
        _deltaSeconds = input.DeltaSeconds;

        switch (Mode)
        {
            case MovementMode.DelegateQuery:
                _world.Query(in MovingParticles, _moveDelegate);
                break;
            case MovementMode.InlineQuery:
                var inlineJob = new MoveJob(_deltaSeconds);
                _world.InlineQuery<MoveJob, Position, Velocity>(in MovingParticles, ref inlineJob);
                break;
            case MovementMode.ParallelInlineQuery:
                var parallelJob = new MoveJob(_deltaSeconds);
                _world.InlineParallelQuery<MoveJob, Position, Velocity>(in MovingParticles, ref parallelJob);
                break;
            default:
                var simdJob = new SimdMoveJob(_deltaSeconds);
                _world.InlineChunkQuery<SimdMoveJob, Position, Velocity>(in MovingParticles, ref simdJob);
                break;
        }
    }

    private static string Describe(MovementMode mode)
    {
        return mode switch
        {
            MovementMode.DelegateQuery => "DELEGATE QUERY",
            MovementMode.InlineQuery => "INLINE QUERY",
            MovementMode.ParallelInlineQuery => "PARALLEL INLINE QUERY",
            _ => "SIMD CHUNK QUERY"
        };
    }

    /// <summary>
    ///     The <see cref="MoveJob"/> struct
    ///     moves one particle.
    /// </summary>
    private readonly struct MoveJob : IForEach<Position, Velocity>
    {
        private readonly float _deltaSeconds;

        public MoveJob(float deltaSeconds)
        {
            _deltaSeconds = deltaSeconds;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(ref Position position, ref Velocity velocity)
        {
            position.Value += velocity.Value * _deltaSeconds;
        }
    }

    /// <summary>
    ///     The <see cref="SimdMoveJob"/> struct
    ///     moves all particles of a chunk. The positions and velocities are floats next to each other in memory, so they are processed a whole vector at a time.
    /// </summary>
    private readonly struct SimdMoveJob : IChunkForEach<Position, Velocity>
    {
        private readonly float _deltaSeconds;

        public SimdMoveJob(float deltaSeconds)
        {
            _deltaSeconds = deltaSeconds;
        }

        public void Update(Span<Position> positions, Span<Velocity> velocities)
        {
            var coordinates = MemoryMarshal.Cast<Position, float>(positions);
            var speeds = MemoryMarshal.Cast<Velocity, float>(velocities);

            var delta = new System.Numerics.Vector<float>(_deltaSeconds);
            var width = System.Numerics.Vector<float>.Count;

            var index = 0;
            for (; index <= coordinates.Length - width; index += width)
            {
                var moved = new System.Numerics.Vector<float>(coordinates.Slice(index)) + (new System.Numerics.Vector<float>(speeds.Slice(index)) * delta);
                moved.CopyTo(coordinates.Slice(index));
            }

            // The few floats that do not fill a whole vector.
            for (; index < coordinates.Length; index++)
            {
                coordinates[index] += speeds[index] * _deltaSeconds;
            }
        }
    }
}
