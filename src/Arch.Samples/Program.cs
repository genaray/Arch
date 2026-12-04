using Arch.Samples.Benchmark;
using Arch.Samples.Showcase;
using Arch.Samples.Simulation;

// Arch particle showcase.
//
// A few hundred thousand particles, all of them entities of an Arch world, simulated every frame by systems that use different parts of Arch:
// queries with delegates, inline queries, parallel queries, SIMD over whole chunks and structural queries that create and destroy entities and change their components while they iterate.
//
//   dotnet run -c Release                       the interactive showcase, the controls are shown on the screen
//   dotnet run -c Release -- --benchmark        the simulation without a window, prints how long its systems take
//   dotnet run -c Release -- --benchmark 500000 the same with another amount of particles

if (args.Contains("--benchmark"))
{
    var particles = args.Select(argument => int.TryParse(argument, out var amount) ? amount : 0).FirstOrDefault(amount => amount > 0);
    HeadlessBenchmark.Run(particles > 0 ? particles : SimulationSettings.InitialParticles);
    return;
}

using var game = new ShowcaseGame();
game.Run();
