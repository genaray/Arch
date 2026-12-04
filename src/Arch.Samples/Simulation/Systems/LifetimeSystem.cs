using Arch.Core;
using Microsoft.Xna.Framework;

namespace Arch.Samples.Simulation.Systems;

/// <summary>
///     The <see cref="LifetimeSystem"/> class
///     lets particles with a <see cref="Lifetime"/> fade away and destroys them when it is over.
/// </summary>
/// <remarks>
///     A structural query: the job destroys the entity it visits, and others of the same archetype, while the query iterates it.
/// </remarks>
public sealed class LifetimeSystem : ISimulationSystem
{
    private static readonly QueryDescription MortalParticles = new QueryDescription().WithAll<Lifetime, Tint>();

    private readonly World _world;

    /// <summary>
    ///     Initializes a new instance of the <see cref="LifetimeSystem"/> class.
    /// </summary>
    /// <param name="world">The <see cref="World"/> of the simulation.</param>
    public LifetimeSystem(World world)
    {
        _world = world;
    }

    /// <inheritdoc />
    public string Name => "LIFETIME";

    /// <inheritdoc />
    public void Update(in FrameInput input)
    {
        var job = new AgeJob(_world, input.DeltaSeconds);
        _world.InlineStructuralEntityQuery<AgeJob, Lifetime, Tint>(in MortalParticles, ref job);
    }

    /// <summary>
    ///     The <see cref="AgeJob"/> struct
    ///     ages one particle, fades it and destroys it when it is dead.
    /// </summary>
    private readonly struct AgeJob : IForEachWithEntity<Lifetime, Tint>
    {
        private static readonly Color Glow = new(255, 190, 90);

        private readonly World _world;
        private readonly float _deltaSeconds;

        public AgeJob(World world, float deltaSeconds)
        {
            _world = world;
            _deltaSeconds = deltaSeconds;
        }

        public void Update(Entity entity, ref Lifetime lifetime, ref Tint tint)
        {
            lifetime.Remaining -= _deltaSeconds;
            if (lifetime.Remaining <= 0f)
            {
                _world.Destroy(entity);
                return;
            }

            tint.Value = Color.Lerp(Color.Transparent, Glow, lifetime.Remaining / lifetime.Total);
        }
    }
}
