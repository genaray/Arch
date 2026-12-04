namespace Arch.Samples.Simulation.Systems;

/// <summary>
///     The <see cref="EmitterSystem"/> class
///     emits a burst of short lived particles at the pointer while the user asks for it.
/// </summary>
public sealed class EmitterSystem : ISimulationSystem
{
    private readonly ParticleSpawner _spawner;

    /// <summary>
    ///     Initializes a new instance of the <see cref="EmitterSystem"/> class.
    /// </summary>
    /// <param name="spawner">The <see cref="ParticleSpawner"/> that creates the particles.</param>
    public EmitterSystem(ParticleSpawner spawner)
    {
        _spawner = spawner;
    }

    /// <inheritdoc />
    public string Name => "EMITTER";

    /// <inheritdoc />
    public void Update(in FrameInput input)
    {
        if (input.Emit)
        {
            _spawner.SpawnBurst(SimulationSettings.BurstSizePerFrame, input.Pointer);
        }
    }
}
