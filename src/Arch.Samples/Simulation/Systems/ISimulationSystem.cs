namespace Arch.Samples.Simulation.Systems;

/// <summary>
///     The <see cref="ISimulationSystem"/> interface
///     is one step of the simulation. A system owns the queries it needs, and each one of them shows another way Arch offers to work with entities.
/// </summary>
public interface ISimulationSystem
{
    /// <summary>
    ///     The name of the system as it is shown next to its timing.
    /// </summary>
    string Name { get; }

    /// <summary>
    ///     Runs the system for one frame.
    /// </summary>
    /// <param name="input">What is known about the frame.</param>
    void Update(in FrameInput input);
}
