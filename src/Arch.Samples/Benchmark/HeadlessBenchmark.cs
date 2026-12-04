using System.Diagnostics;
using Arch.Samples.Simulation;
using Arch.Samples.Simulation.Systems;
using Microsoft.Xna.Framework;

namespace Arch.Samples.Benchmark;

/// <summary>
///     The <see cref="HeadlessBenchmark"/> class
///     runs the simulation without a window and prints how long its systems take. Rendering is left out, so it measures what Arch does and not what the graphics card does.
/// </summary>
public static class HeadlessBenchmark
{
    private const int WarmupFrames = 60;
    private const int MeasuredFrames = 300;
    private const float FrameSeconds = 1f / 60f;

    private static readonly Rectangle Area = new(0, 0, 1600, 900);
    private static readonly Vector2 Pointer = new(800, 450);

    /// <summary>
    ///     Runs the benchmark and prints its results.
    /// </summary>
    /// <param name="particles">How many particles the simulation starts with.</param>
    public static void Run(int particles)
    {
        Console.WriteLine($"Arch particle showcase, headless: {particles:N0} particles, {Environment.ProcessorCount} cores, {MeasuredFrames} frames per run");
        Console.WriteLine();

        CompareMovementModes(particles);
        RunInteractiveScenario(particles);
    }

    private static void CompareMovementModes(int particles)
    {
        Console.WriteLine("Moving the particles, the same work done four ways");
        Console.WriteLine($"{"mode",-24}{"movement ms",14}{"whole frame ms",18}");

        foreach (var mode in Enum.GetValues<MovementMode>())
        {
            using var simulation = new ParticleSimulation(particles, Area, seed: 1) { MovementMode = mode };
            var frameMilliseconds = RunFrames(simulation, new FrameInput(FrameSeconds, Area, Pointer));

            var movement = simulation.Timings.First(timing => timing.System is MovementSystem);
            Console.WriteLine($"{mode,-24}{movement.Milliseconds,14:0.000}{frameMilliseconds,18:0.000}");
        }

        Console.WriteLine();
    }

    private static void RunInteractiveScenario(int particles)
    {
        Console.WriteLine("With a user: attracting, emitting bursts and freezing particles every frame");

        using var simulation = new ParticleSimulation(particles, Area, seed: 1);
        var frameMilliseconds = RunFrames(simulation, new FrameInput(FrameSeconds, Area, Pointer, Attract: true, Emit: true, Freeze: true));

        Console.WriteLine($"{"system",-44}{"ms",8}");
        foreach (var timing in simulation.Timings)
        {
            Console.WriteLine($"{timing.System.Name,-44}{timing.Milliseconds,8:0.000}");
        }

        Console.WriteLine($"{"whole frame",-44}{frameMilliseconds,8:0.000}");
        Console.WriteLine($"{simulation.ParticleCount:N0} particles, {simulation.FrozenCount:N0} of them frozen, {simulation.BurstCount:N0} in a burst");

        RunFrames(simulation, new FrameInput(FrameSeconds, Area, Pointer, Thaw: true), frames: 1);
        Console.WriteLine($"{simulation.FrozenCount:N0} frozen after thawing them");
    }

    /// <summary>
    ///     Runs a number of frames with the same input, after a warm up that lets the JIT optimize the code.
    /// </summary>
    /// <returns>The average milliseconds a frame took.</returns>
    private static double RunFrames(ParticleSimulation simulation, in FrameInput input, int frames = MeasuredFrames)
    {
        for (var frame = 0; frame < WarmupFrames; frame++)
        {
            simulation.Update(in input);
        }

        var start = Stopwatch.GetTimestamp();
        for (var frame = 0; frame < frames; frame++)
        {
            simulation.Update(in input);
        }

        return Stopwatch.GetElapsedTime(start).TotalMilliseconds / frames;
    }
}
