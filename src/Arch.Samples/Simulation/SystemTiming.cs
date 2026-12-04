using System.Diagnostics;

namespace Arch.Samples.Simulation;

/// <summary>
///     The <see cref="SystemTiming"/> class
///     measures how long a system takes and smooths the result, so the number that is shown does not flicker.
/// </summary>
public sealed class SystemTiming
{
    private const double Smoothing = 0.05;

    private bool _hasValue;

    /// <summary>
    ///     Initializes a new instance of the <see cref="SystemTiming"/> class.
    /// </summary>
    /// <param name="system">The system that is measured.</param>
    public SystemTiming(Systems.ISimulationSystem system)
    {
        System = system;
    }

    /// <summary>
    ///     The system that is measured.
    /// </summary>
    public Systems.ISimulationSystem System { get; }

    /// <summary>
    ///     The smoothed time a frame of the system takes, in milliseconds.
    /// </summary>
    public double Milliseconds { get; private set; }

    /// <summary>
    ///     Runs the system for a frame and records how long it took.
    /// </summary>
    /// <param name="input">What is known about the frame.</param>
    public void Run(in FrameInput input)
    {
        var start = Stopwatch.GetTimestamp();
        System.Update(in input);
        var elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds;

        Milliseconds = _hasValue ? Milliseconds + ((elapsed - Milliseconds) * Smoothing) : elapsed;
        _hasValue = true;
    }
}
