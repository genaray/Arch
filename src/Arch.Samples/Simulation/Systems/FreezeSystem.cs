using Arch.Core;
using Microsoft.Xna.Framework;

namespace Arch.Samples.Simulation.Systems;

/// <summary>
///     The <see cref="FreezeSystem"/> class
///     freezes the particles around the pointer and thaws them again.
/// </summary>
/// <remarks>
///     Freezing moves a particle to another archetype: it loses its <see cref="Velocity"/> and gains a <see cref="Frozen"/>. The jobs do that right inside the query that visits the particle,
///     which is what a structural query allows. The color that the job writes after the change still reaches the particle, Arch carries it over to the new archetype.
/// </remarks>
public sealed class FreezeSystem : ISimulationSystem
{
    private static readonly Color IceColor = new(190, 235, 255);
    private static readonly QueryDescription MovingParticles = new QueryDescription().WithAll<Position, Velocity, Tint>();
    private static readonly QueryDescription FrozenParticles = new QueryDescription().WithAll<Position, Frozen>();

    private readonly World _world;

    /// <summary>
    ///     Initializes a new instance of the <see cref="FreezeSystem"/> class.
    /// </summary>
    /// <param name="world">The <see cref="World"/> of the simulation.</param>
    public FreezeSystem(World world)
    {
        _world = world;
    }

    /// <inheritdoc />
    public string Name => "FREEZE";

    /// <inheritdoc />
    public void Update(in FrameInput input)
    {
        if (input.Freeze)
        {
            var job = new FreezeJob(_world, input.Pointer, SimulationSettings.FreezeRadius);
            _world.InlineStructuralEntityQuery<FreezeJob, Position, Velocity, Tint>(in MovingParticles, ref job);
        }

        if (input.Thaw)
        {
            var job = new ThawJob(_world, input.Pointer, SimulationSettings.FreezeRadius);
            _world.InlineStructuralEntityQuery<ThawJob, Position, Frozen>(in FrozenParticles, ref job);
        }
    }

    /// <summary>
    ///     The <see cref="FreezeJob"/> struct
    ///     freezes a particle if it is close enough to the center.
    /// </summary>
    private readonly struct FreezeJob : IForEachWithEntity<Position, Velocity, Tint>
    {
        private readonly World _world;
        private readonly Vector2 _center;
        private readonly float _radiusSquared;

        public FreezeJob(World world, Vector2 center, float radius)
        {
            _world = world;
            _center = center;
            _radiusSquared = radius * radius;
        }

        public void Update(Entity entity, ref Position position, ref Velocity velocity, ref Tint tint)
        {
            if (Vector2.DistanceSquared(position.Value, _center) > _radiusSquared)
            {
                return;
            }

            _world.Add(entity, new Frozen { Velocity = velocity.Value });
            _world.Remove<Velocity>(entity);

            // Written after the entity moved, and still reaches it.
            tint.Value = IceColor;
        }
    }

    /// <summary>
    ///     The <see cref="ThawJob"/> struct
    ///     thaws a frozen particle if it is close enough to the center.
    /// </summary>
    private readonly struct ThawJob : IForEachWithEntity<Position, Frozen>
    {
        private readonly World _world;
        private readonly Vector2 _center;
        private readonly float _radiusSquared;

        public ThawJob(World world, Vector2 center, float radius)
        {
            _world = world;
            _center = center;
            _radiusSquared = radius * radius;
        }

        public void Update(Entity entity, ref Position position, ref Frozen frozen)
        {
            if (Vector2.DistanceSquared(position.Value, _center) > _radiusSquared)
            {
                return;
            }

            _world.Add(entity, new Velocity { Value = frozen.Velocity });
            _world.Remove<Frozen>(entity);
        }
    }
}
