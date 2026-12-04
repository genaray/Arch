namespace Arch.Samples.Simulation.Systems;

/// <summary>
///     The <see cref="MovementMode"/> enum
///     lists the ways the <see cref="MovementSystem"/> can move the particles. They all do the same, which makes them comparable:
///     the further down the list, the more of what the hardware offers is used.
/// </summary>
public enum MovementMode
{
    /// <summary>
    ///     A query that calls a delegate for each entity, the most convenient way.
    /// </summary>
    DelegateQuery,

    /// <summary>
    ///     An inline query that calls a struct for each entity, which the compiler inlines into the loop.
    /// </summary>
    InlineQuery,

    /// <summary>
    ///     The same inline query, spread over all cores.
    /// </summary>
    ParallelInlineQuery,

    /// <summary>
    ///     A chunk query that hands whole chunks to the job, which adds up eight or more floats with a single instruction.
    /// </summary>
    SimdChunkQuery
}
