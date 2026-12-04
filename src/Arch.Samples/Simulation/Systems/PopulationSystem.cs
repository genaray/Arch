using Arch.Core;

namespace Arch.Samples.Simulation.Systems;

/// <summary>
///     The <see cref="PopulationSystem"/> class
///     adds and removes ambient particles when the user asks for it.
/// </summary>
/// <remarks>
///     Removing particles shows a structural query: the job destroys entities of the archetype it is iterating, which a normal query must never do.
/// </remarks>
public sealed class PopulationSystem : ISimulationSystem
{
    private static readonly QueryDescription RemovableParticles = new QueryDescription().WithAll<Position>().WithNone<Lifetime>();

    private readonly World _world;
    private readonly ParticleSpawner _spawner;

    /// <summary>
    ///     Initializes a new instance of the <see cref="PopulationSystem"/> class.
    /// </summary>
    /// <param name="world">The <see cref="World"/> of the simulation.</param>
    /// <param name="spawner">The <see cref="ParticleSpawner"/> that creates new particles.</param>
    public PopulationSystem(World world, ParticleSpawner spawner)
    {
        _world = world;
        _spawner = spawner;
    }

    /// <inheritdoc />
    public string Name => "POPULATION";

    /// <inheritdoc />
    public void Update(in FrameInput input)
    {
        if (input.PopulationChange > 0)
        {
            _spawner.SpawnAmbient(input.PopulationChange, input.Bounds);
        }
        else if (input.PopulationChange < 0)
        {
            RemoveParticles(-input.PopulationChange);
        }
    }

    private void RemoveParticles(int amount)
    {
        var job = new DestroyJob(_world, amount);
        _world.InlineStructuralEntityQuery<DestroyJob, Position>(in RemovableParticles, ref job);
    }

    /// <summary>
    ///     The <see cref="DestroyJob"/> struct
    ///     destroys entities until it has destroyed as many as it was asked to.
    /// </summary>
    private struct DestroyJob : IForEachWithEntity<Position>
    {
        private readonly World _world;
        private int _remaining;

        public DestroyJob(World world, int remaining)
        {
            _world = world;
            _remaining = remaining;
        }

        public void Update(Entity entity, ref Position position)
        {
            if (_remaining == 0)
            {
                return;
            }

            _remaining--;
            _world.Destroy(entity);
        }
    }
}
