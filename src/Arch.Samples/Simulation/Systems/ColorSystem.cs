using Arch.Core;
using Microsoft.Xna.Framework;

namespace Arch.Samples.Simulation.Systems;

/// <summary>
///     The <see cref="ColorSystem"/> class
///     colors the moving particles by their speed, from cool blue to glowing orange.
/// </summary>
/// <remarks>
///     The query excludes particles with a <see cref="Lifetime"/>, whose color the <see cref="LifetimeSystem"/> decides.
/// </remarks>
public sealed class ColorSystem : ISimulationSystem
{
    private static readonly QueryDescription ColoredParticles = new QueryDescription().WithAll<Velocity, Tint>().WithNone<Lifetime>();

    private readonly World _world;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ColorSystem"/> class.
    /// </summary>
    /// <param name="world">The <see cref="World"/> of the simulation.</param>
    public ColorSystem(World world)
    {
        _world = world;
    }

    /// <inheritdoc />
    public string Name => "COLOR";

    /// <inheritdoc />
    public void Update(in FrameInput input)
    {
        var job = new SpeedColorJob();
        _world.InlineParallelQuery<SpeedColorJob, Velocity, Tint>(in ColoredParticles, ref job);
    }

    /// <summary>
    ///     The <see cref="SpeedColorJob"/> struct
    ///     colors one particle by its speed.
    /// </summary>
    private readonly struct SpeedColorJob : IForEach<Velocity, Tint>
    {
        private static readonly Color Slow = new(70, 120, 255);
        private static readonly Color Fast = new(255, 170, 60);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(ref Velocity velocity, ref Tint tint)
        {
            var heat = MathHelper.Clamp(velocity.Value.Length() / (SimulationSettings.TopSpeed * 0.35f), 0f, 1f);
            tint.Value = Color.Lerp(Slow, Fast, heat);
        }
    }
}
