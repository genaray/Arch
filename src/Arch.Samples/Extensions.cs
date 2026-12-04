using Microsoft.Xna.Framework;

namespace Arch.Samples.Extensions;

/// <summary>
///     The <see cref="RandomExtensions"/> class
///     adds the random values the samples need, which <see cref="Random"/> does not offer itself.
/// </summary>
public static class RandomExtensions
{
    /// <summary>
    ///     Creates a random <see cref="Vector2"/> in an area.
    /// </summary>
    /// <param name="random">The <see cref="Random"/> instance.</param>
    /// <param name="area">The area as a <see cref="Rectangle"/>.</param>
    /// <returns>A random <see cref="Vector2"/> inside the area.</returns>
    public static Vector2 NextVector2(this Random random, in Rectangle area)
    {
        return new Vector2(
            random.NextFloat(area.Left, area.Right),
            random.NextFloat(area.Top, area.Bottom));
    }

    /// <summary>
    ///     Creates a random direction.
    /// </summary>
    /// <param name="random">The <see cref="Random"/> instance.</param>
    /// <returns>A <see cref="Vector2"/> of length one.</returns>
    public static Vector2 NextDirection(this Random random)
    {
        var angle = random.NextFloat(0f, MathHelper.TwoPi);
        return new Vector2(MathF.Cos(angle), MathF.Sin(angle));
    }

    /// <summary>
    ///     Creates a random float in a range.
    /// </summary>
    /// <param name="random">The <see cref="Random"/> instance.</param>
    /// <param name="min">The smallest possible value.</param>
    /// <param name="max">The value that is never reached.</param>
    /// <returns>A random float.</returns>
    public static float NextFloat(this Random random, float min, float max)
    {
        return min + (random.NextSingle() * (max - min));
    }
}
