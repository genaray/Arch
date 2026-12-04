using Arch.Core;
using Microsoft.Xna.Framework;

namespace Arch.Samples.Simulation.Systems;

/// <summary>
///     The <see cref="ForceSystem"/> class
///     pulls particles towards the pointer or pushes them away from it.
/// </summary>
/// <remarks>
///     An inline query: the job is a struct, so the call to it is inlined into the loop over the entities. The job runs on all cores, the particles are independent of each other.
/// </remarks>
public sealed class ForceSystem : ISimulationSystem
{
    private static readonly QueryDescription MovingParticles = new QueryDescription().WithAll<Position, Velocity>();

    private readonly World _world;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ForceSystem"/> class.
    /// </summary>
    /// <param name="world">The <see cref="World"/> of the simulation.</param>
    public ForceSystem(World world)
    {
        _world = world;
    }

    /// <inheritdoc />
    public string Name => "FORCE";

    /// <inheritdoc />
    public void Update(in FrameInput input)
    {
        if (!input.Attract && !input.Repel)
        {
            return;
        }

        var direction = input.Attract ? 1f : -1f;
        var job = new PointerForceJob(input.Pointer, direction * SimulationSettings.PointerStrength * input.DeltaSeconds);
        _world.InlineParallelQuery<PointerForceJob, Position, Velocity>(in MovingParticles, ref job);
    }

    /// <summary>
    ///     The <see cref="PointerForceJob"/> struct
    ///     accelerates a particle by a force that gets weaker with the distance, and keeps it below the top speed.
    /// </summary>
    private readonly struct PointerForceJob : IForEach<Position, Velocity>
    {
        private const float CoreRadiusSquared = SimulationSettings.PointerCoreRadius * SimulationSettings.PointerCoreRadius;
        private const float TopSpeedSquared = SimulationSettings.TopSpeed * SimulationSettings.TopSpeed;

        private readonly Vector2 _pointer;
        private readonly float _strength;

        public PointerForceJob(Vector2 pointer, float strength)
        {
            _pointer = pointer;
            _strength = strength;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(ref Position position, ref Velocity velocity)
        {
            var toPointer = _pointer - position.Value;
            var distanceSquared = MathF.Max(toPointer.LengthSquared(), CoreRadiusSquared);
            velocity.Value += toPointer / distanceSquared * _strength;

            var speedSquared = velocity.Value.LengthSquared();
            if (speedSquared > TopSpeedSquared)
            {
                velocity.Value *= SimulationSettings.TopSpeed / MathF.Sqrt(speedSquared);
            }
        }
    }
}
