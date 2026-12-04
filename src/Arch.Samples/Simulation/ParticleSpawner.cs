using Arch.Core;
using Arch.Samples.Extensions;
using Microsoft.Xna.Framework;

namespace Arch.Samples.Simulation;

/// <summary>
///     The <see cref="ParticleSpawner"/> class
///     creates the entities of the simulation. It is the only place that knows which components a particle consists of.
/// </summary>
public sealed class ParticleSpawner
{
    private static readonly Color AmbientColor = new(90, 140, 255);
    private static readonly Color BurstColor = new(255, 190, 90);

    private readonly World _world;
    private readonly Random _random;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ParticleSpawner"/> class.
    /// </summary>
    /// <param name="world">The <see cref="World"/> the particles are created in.</param>
    /// <param name="random">The source of randomness.</param>
    public ParticleSpawner(World world, Random random)
    {
        _world = world;
        _random = random;
    }

    /// <summary>
    ///     Creates ambient particles that drift through an area for as long as the simulation runs.
    /// </summary>
    /// <param name="amount">How many particles to create.</param>
    /// <param name="area">The area they are spread over.</param>
    public void SpawnAmbient(int amount, Rectangle area)
    {
        for (var index = 0; index < amount; index++)
        {
            var speed = _random.NextFloat(SimulationSettings.MinAmbientSpeed, SimulationSettings.MaxAmbientSpeed);
            _world.Create(
                new Position { Value = _random.NextVector2(area) },
                new Velocity { Value = _random.NextDirection() * speed },
                new Tint { Value = AmbientColor });
        }
    }

    /// <summary>
    ///     Creates short lived particles that fly out of a point in all directions.
    /// </summary>
    /// <param name="amount">How many particles to create.</param>
    /// <param name="origin">Where they start.</param>
    public void SpawnBurst(int amount, Vector2 origin)
    {
        for (var index = 0; index < amount; index++)
        {
            var lifetime = _random.NextFloat(SimulationSettings.BurstMinLifetime, SimulationSettings.BurstMaxLifetime);
            _world.Create(
                new Position { Value = origin },
                new Velocity { Value = _random.NextDirection() * _random.NextFloat(60f, 420f) },
                new Tint { Value = BurstColor },
                new Lifetime { Remaining = lifetime, Total = lifetime });
        }
    }
}
