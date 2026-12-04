using Arch.Core;
using Arch.Samples.Simulation.Systems;
using Microsoft.Xna.Framework;
using Schedulers;

namespace Arch.Samples.Simulation;

/// <summary>
///     The <see cref="ParticleSimulation"/> class
///     is the whole particle world without anything to look at: the <see cref="World"/>, its systems and the order they run in.
///     It knows nothing about MonoGame's window, so the same code runs in the game and in the headless benchmark.
/// </summary>
public sealed class ParticleSimulation : IDisposable
{
    private static readonly QueryDescription AllParticles = new QueryDescription().WithAll<Position>();
    private static readonly QueryDescription FrozenParticles = new QueryDescription().WithAll<Frozen>();
    private static readonly QueryDescription BurstParticles = new QueryDescription().WithAll<Lifetime>();

    private readonly JobScheduler _jobScheduler;
    private readonly ParticleSpawner _spawner;
    private readonly MovementSystem _movement;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ParticleSimulation"/> class.
    /// </summary>
    /// <param name="initialParticles">How many ambient particles to start with.</param>
    /// <param name="area">The area the particles are spread over.</param>
    /// <param name="seed">The seed of the randomness, the same seed makes the same simulation.</param>
    public ParticleSimulation(int initialParticles, Rectangle area, int seed)
    {
        // The parallel queries run on the shared job scheduler.
        _jobScheduler = new JobScheduler();
        World.SharedJobScheduler = _jobScheduler;

        World = World.Create();
        _spawner = new ParticleSpawner(World, new Random(seed));
        _spawner.SpawnAmbient(initialParticles, area);

        _movement = new MovementSystem(World);

        // The order is the order of a frame: first the changes the user asks for, then the forces and the movement, then everything that depends on where the particles are now.
        Timings = new[]
        {
            new SystemTiming(new PopulationSystem(World, _spawner)),
            new SystemTiming(new EmitterSystem(_spawner)),
            new SystemTiming(new FreezeSystem(World)),
            new SystemTiming(new ForceSystem(World)),
            new SystemTiming(_movement),
            new SystemTiming(new BounceSystem(World)),
            new SystemTiming(new ColorSystem(World)),
            new SystemTiming(new LifetimeSystem(World))
        };
    }

    /// <summary>
    ///     The <see cref="World"/> holding all particles.
    /// </summary>
    public World World { get; }

    /// <summary>
    ///     The systems in the order they run in, each with the time it takes.
    /// </summary>
    public IReadOnlyList<SystemTiming> Timings { get; }

    /// <summary>
    ///     How the particles are moved, see <see cref="MovementMode"/>.
    /// </summary>
    public MovementMode MovementMode
    {
        get => _movement.Mode;
        set => _movement.Mode = value;
    }

    /// <summary>
    ///     The amount of particles that exist.
    /// </summary>
    public int ParticleCount => World.CountEntities(in AllParticles);

    /// <summary>
    ///     The amount of particles that are frozen.
    /// </summary>
    public int FrozenCount => World.CountEntities(in FrozenParticles);

    /// <summary>
    ///     The amount of short lived particles of a burst.
    /// </summary>
    public int BurstCount => World.CountEntities(in BurstParticles);

    /// <summary>
    ///     Runs all systems for one frame.
    /// </summary>
    /// <param name="input">What is known about the frame.</param>
    public void Update(in FrameInput input)
    {
        foreach (var timing in Timings)
        {
            timing.Run(in input);
        }
    }

    /// <summary>
    ///     Removes all particles and creates the initial ones again.
    /// </summary>
    /// <param name="particles">How many ambient particles to create.</param>
    /// <param name="area">The area they are spread over.</param>
    public void Reset(int particles, Rectangle area)
    {
        World.Clear();
        _spawner.SpawnAmbient(particles, area);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        World.Destroy(World);
        _jobScheduler.Dispose();
    }
}
