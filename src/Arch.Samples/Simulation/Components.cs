using Microsoft.Xna.Framework;

namespace Arch.Samples.Simulation;

/// <summary>
///     The <see cref="Position"/> struct
///     is where a particle is on the screen, in pixels.
/// </summary>
/// <remarks>
///     Components are plain structs. This one only holds floats on purpose, which lets the movement system read whole chunks of them as a span of floats and add them up with SIMD.
/// </remarks>
public struct Position
{
    /// <summary>
    ///     The position in pixels.
    /// </summary>
    public Vector2 Value;
}

/// <summary>
///     The <see cref="Velocity"/> struct
///     is how fast and in which direction a particle moves, in pixels per second.
///     A particle without a velocity does not move, which is how <see cref="Frozen"/> particles stand still.
/// </summary>
public struct Velocity
{
    /// <summary>
    ///     The velocity in pixels per second.
    /// </summary>
    public Vector2 Value;
}

/// <summary>
///     The <see cref="Tint"/> struct
///     is the color a particle is drawn with.
/// </summary>
public struct Tint
{
    /// <summary>
    ///     The color, premultiplied like all colors of MonoGame.
    /// </summary>
    public Color Value;
}

/// <summary>
///     The <see cref="Lifetime"/> struct
///     gives a particle a limited life. Particles of a burst have one and are destroyed when it is over, ambient particles live forever.
/// </summary>
public struct Lifetime
{
    /// <summary>
    ///     The seconds the particle has left to live.
    /// </summary>
    public float Remaining;

    /// <summary>
    ///     The seconds the particle lives in total, which tells how far it has faded.
    /// </summary>
    public float Total;
}

/// <summary>
///     The <see cref="Frozen"/> struct
///     marks a particle that stands still. Freezing moves the velocity of a particle into this component, thawing moves it back.
///     The particle changes its archetype each time, which is the structural change that is done while a query runs.
/// </summary>
public struct Frozen
{
    /// <summary>
    ///     The velocity the particle had when it was frozen.
    /// </summary>
    public Vector2 Velocity;
}
