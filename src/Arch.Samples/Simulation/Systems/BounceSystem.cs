using Arch.Core;
using Microsoft.Xna.Framework;

namespace Arch.Samples.Simulation.Systems;

/// <summary>
///     The <see cref="BounceSystem"/> class
///     keeps the particles on the screen: when one leaves it, it is put back and reflected.
/// </summary>
public sealed class BounceSystem : ISimulationSystem
{
    private static readonly QueryDescription MovingParticles = new QueryDescription().WithAll<Position, Velocity>();

    private readonly World _world;

    /// <summary>
    ///     Initializes a new instance of the <see cref="BounceSystem"/> class.
    /// </summary>
    /// <param name="world">The <see cref="World"/> of the simulation.</param>
    public BounceSystem(World world)
    {
        _world = world;
    }

    /// <inheritdoc />
    public string Name => "BOUNCE";

    /// <inheritdoc />
    public void Update(in FrameInput input)
    {
        var job = new BounceJob(input.Bounds);
        _world.InlineParallelQuery<BounceJob, Position, Velocity>(in MovingParticles, ref job);
    }

    /// <summary>
    ///     The <see cref="BounceJob"/> struct
    ///     reflects one particle at the edges of the area.
    /// </summary>
    private readonly struct BounceJob : IForEach<Position, Velocity>
    {
        private readonly Vector2 _min;
        private readonly Vector2 _max;

        public BounceJob(Rectangle bounds)
        {
            _min = new Vector2(bounds.Left, bounds.Top);
            _max = new Vector2(bounds.Right, bounds.Bottom);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(ref Position position, ref Velocity velocity)
        {
            if (position.Value.X < _min.X)
            {
                position.Value.X = _min.X;
                velocity.Value.X = MathF.Abs(velocity.Value.X);
            }
            else if (position.Value.X > _max.X)
            {
                position.Value.X = _max.X;
                velocity.Value.X = -MathF.Abs(velocity.Value.X);
            }

            if (position.Value.Y < _min.Y)
            {
                position.Value.Y = _min.Y;
                velocity.Value.Y = MathF.Abs(velocity.Value.Y);
            }
            else if (position.Value.Y > _max.Y)
            {
                position.Value.Y = _max.Y;
                velocity.Value.Y = -MathF.Abs(velocity.Value.Y);
            }
        }
    }
}
