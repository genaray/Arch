namespace Arch.Samples.Simulation;

/// <summary>
///     The <see cref="SimulationSettings"/> class
///     holds the numbers that shape the simulation, in one place so they are easy to find and to tweak.
/// </summary>
public static class SimulationSettings
{
    /// <summary>
    ///     How many ambient particles exist when the simulation starts.
    /// </summary>
    public const int InitialParticles = 200_000;

    /// <summary>
    ///     How many particles one key press adds or removes.
    /// </summary>
    public const int PopulationStep = 50_000;

    /// <summary>
    ///     How many particles a burst emits per frame.
    /// </summary>
    public const int BurstSizePerFrame = 1_500;

    /// <summary>
    ///     The slowest and fastest speed of an ambient particle, in pixels per second.
    /// </summary>
    public const float MinAmbientSpeed = 20f;

    /// <inheritdoc cref="MinAmbientSpeed"/>
    public const float MaxAmbientSpeed = 140f;

    /// <summary>
    ///     The speed no particle exceeds, in pixels per second, and the one that is drawn as the hottest color.
    /// </summary>
    public const float TopSpeed = 700f;

    /// <summary>
    ///     How strong the pointer pulls or pushes.
    /// </summary>
    public const float PointerStrength = 90_000f;

    /// <summary>
    ///     How close the pointer's force is capped, in pixels, so particles right on it are not thrown away infinitely hard.
    /// </summary>
    public const float PointerCoreRadius = 20f;

    /// <summary>
    ///     The radius around the pointer in which particles are frozen and thawed, in pixels.
    /// </summary>
    public const float FreezeRadius = 140f;

    /// <summary>
    ///     How long the particles of a burst live, in seconds.
    /// </summary>
    public const float BurstMinLifetime = 0.8f;

    /// <inheritdoc cref="BurstMinLifetime"/>
    public const float BurstMaxLifetime = 2.4f;
}
