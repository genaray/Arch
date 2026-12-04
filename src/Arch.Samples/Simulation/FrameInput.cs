using Microsoft.Xna.Framework;

namespace Arch.Samples.Simulation;

/// <summary>
///     The <see cref="FrameInput"/> struct
///     is everything the simulation needs to know about one frame: how much time passed, where the screen is and what the user does.
///     The simulation does not know about the keyboard or the mouse, which keeps it testable and lets it run without a window.
/// </summary>
/// <param name="DeltaSeconds">The seconds since the last frame.</param>
/// <param name="Bounds">The area the particles bounce in.</param>
/// <param name="Pointer">Where the pointer is.</param>
/// <param name="Attract">If particles are pulled towards the pointer.</param>
/// <param name="Repel">If particles are pushed away from the pointer.</param>
/// <param name="Emit">If a burst of short lived particles is emitted at the pointer.</param>
/// <param name="Freeze">If the particles around the pointer are frozen.</param>
/// <param name="Thaw">If the frozen particles around the pointer are thawed.</param>
/// <param name="PopulationChange">How many particles are added, or removed if negative.</param>
public readonly record struct FrameInput(
    float DeltaSeconds,
    Rectangle Bounds,
    Vector2 Pointer,
    bool Attract = false,
    bool Repel = false,
    bool Emit = false,
    bool Freeze = false,
    bool Thaw = false,
    int PopulationChange = 0);
