using System.Diagnostics;

namespace Arch.Samples.Rendering;

/// <summary>
///     The <see cref="FrameStatistics"/> class
///     measures how long the frames of the game take, smoothed so the numbers can be read.
/// </summary>
public sealed class FrameStatistics
{
    private const double Smoothing = 0.05;

    /// <summary>
    ///     The smoothed frames per second.
    /// </summary>
    public double FramesPerSecond { get; private set; }

    /// <summary>
    ///     The smoothed time the update of a frame takes, in milliseconds.
    /// </summary>
    public double UpdateMilliseconds { get; private set; }

    /// <summary>
    ///     The smoothed time drawing a frame takes, in milliseconds.
    /// </summary>
    public double DrawMilliseconds { get; private set; }

    /// <summary>
    ///     Records the length of a whole frame.
    /// </summary>
    /// <param name="frameSeconds">The seconds since the last frame.</param>
    public void RecordFrame(double frameSeconds)
    {
        if (frameSeconds > 0)
        {
            FramesPerSecond = Smooth(FramesPerSecond, 1.0 / frameSeconds);
        }
    }

    /// <summary>
    ///     Records how long an update took.
    /// </summary>
    /// <param name="startTimestamp">The <see cref="Stopwatch.GetTimestamp"/> from when the update began.</param>
    public void RecordUpdate(long startTimestamp)
    {
        UpdateMilliseconds = Smooth(UpdateMilliseconds, Stopwatch.GetElapsedTime(startTimestamp).TotalMilliseconds);
    }

    /// <summary>
    ///     Records how long drawing took.
    /// </summary>
    /// <param name="startTimestamp">The <see cref="Stopwatch.GetTimestamp"/> from when drawing began.</param>
    public void RecordDraw(long startTimestamp)
    {
        DrawMilliseconds = Smooth(DrawMilliseconds, Stopwatch.GetElapsedTime(startTimestamp).TotalMilliseconds);
    }

    private static double Smooth(double current, double sample)
    {
        return current == 0 ? sample : current + ((sample - current) * Smoothing);
    }
}
