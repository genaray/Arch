# Arch particle showcase

A few hundred thousand particles, each one an entity of an Arch world, simulated every frame and drawn with MonoGame.

```
dotnet run -c Release                          # the interactive showcase
dotnet run -c Release -- --benchmark           # the simulation without a window, prints timings
dotnet run -c Release -- --benchmark 500000    # the same with another amount of particles
```

The frame rate is not limited, so the numbers on the screen show what the sample can do. Drawing hundreds of thousands of sprites one by one is slower than simulating them, so the renderer rasterizes the particles into one image on the CPU and uploads that as a single texture.

## Controls

| Input       | Action                                     |
|-------------|--------------------------------------------|
| Left mouse  | Attract the particles                      |
| Right mouse | Repel them                                 |
| Space       | Emit a burst of short lived particles      |
| F / G       | Freeze / thaw the particles near the mouse |
| Up / Down   | Add / remove 50 000 particles              |
| 1 2 3 4     | Move the particles in another way          |
| R, H        | Reset, hide the display                    |

## What it shows

| Where                                        | What                                                                                                                       |
|----------------------------------------------|----------------------------------------------------------------------------------------------------------------------------|
| `MovementSystem`                             | The same movement as a delegate query, an inline query, a parallel inline query and a SIMD chunk query, switch with 1 to 4 |
| `ForceSystem`, `BounceSystem`, `ColorSystem` | Parallel inline queries, one struct per job, inlined into the loop                                                         |
| `FreezeSystem`                               | A structural query: moves particles to another archetype (remove `Velocity`, add `Frozen`) while it iterates them          |
| `LifetimeSystem`, `PopulationSystem`         | Structural queries that destroy the entities they visit and others of the same archetype                                   |
| `ParticleRenderer`                           | Reads positions and colors from the chunks as spans and draws them into one image, no sprite per particle                  |

## Structure

* `Simulation/` is the world, its components and systems. It knows nothing about a window, which is why it also runs in the headless benchmark.
* `Rendering/` draws the particles and the on-screen display, which has its own small font and needs no content files.
* `Showcase/` is the MonoGame game and the input.
* `Benchmark/` is the headless benchmark.
