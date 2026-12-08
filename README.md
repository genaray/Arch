![Arch](docs/arch-banner.png)
[![Discord](https://img.shields.io/discord/1099813114876284928?style=for-the-badge&logo=discord&label=Arch)](https://discord.gg/htc8tX3NxZ)
[![Maintenance](https://img.shields.io/badge/Maintained%3F-yes-green.svg?style=for-the-badge)](https://github.com/genaray/Arch/graphs/commit-activity)
[![Nuget](https://img.shields.io/nuget/v/Arch?style=for-the-badge)](https://www.nuget.org/packages/Arch/)
[![License](https://img.shields.io/badge/License-Apache_2.0-blue.svg?style=for-the-badge)](https://opensource.org/licenses/Apache-2.0)
![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=c-sharp&logoColor=white)

# Arch ECS

A high-performance C# based Archetype & Chunks [Entity Component System](https://www.wikiwand.com/en/Entity_component_system) (ECS) for game development and data-oriented programming.     

- 🏎️ **_FAST_** > Cache-friendly archetypes and configurable chunks, allocation-free query iteration, and fast bulk operations.
- 🚀 **_FASTEST_** > The fastest C# ECS for entity creation and bulk structural changes among the libraries in our [documented comparison](https://arch-ecs.gitbook.io/arch/misc/comparison), with competitive SIMD iteration. See the results, configurations and trade-offs!
- 🤏 **_BARE MINIMUM_** >  Not bloated, it's small and only provides the essentials for you! 
- ☕️ **_SIMPLE_** >  Promotes a clean, minimal, and self-explanatory API that is simple by design. Check out the [Documentation](https://arch-ecs.gitbook.io/arch)!
- 💪 _**MAINTAINED**_ > It's actively being worked on, maintained, and comes along several [Extensions](https://github.com/genaray/Arch.Extended)! 
- 🚢 _**SUPPORT**_ > Targets .NET Standard 2.1, .NET 6, .NET 8 and .NET 10, with integration options for Unity, Godot and other C# projects!

Download the [package](https://www.nuget.org/packages/Arch/), get started today and join the [Discord](https://discord.gg/htc8tX3NxZ)!
```console
dotnet add package Arch --version 3.2.0
```

# ⏩ Quickstart

Install the package in a C# console project, then replace `Program.cs` with this example. It creates an entity and updates its position with a query.

```csharp
using System;
using Arch.Core;

// Create a world and an entity with position and velocity.
using var world = World.Create();
var player = world.Create(new Position(0, 0), new Velocity(1, 1));

// Move all entities that have both components.
var query = new QueryDescription().WithAll<Position, Velocity>();
world.Query(in query, (Entity entity, ref Position pos, ref Velocity vel) =>
{
    pos.X += vel.Dx;
    pos.Y += vel.Dy;
    Console.WriteLine($"Moved player: {entity.Id}");
});

// Component declarations follow the top-level statements.
public record struct Position(float X, float Y);
public record struct Velocity(float Dx, float Dy);
```
> [!NOTE]
> Explore [query techniques](https://arch-ecs.gitbook.io/arch/documentation/optimizations/query-techniques), the non-generic API and more in the [documentation](https://arch-ecs.gitbook.io/arch)!

# 💡 Highlights

This is all you need to know, with this little knowledge you are already able to bring your worlds to life.  
However, if you want to take a closer look at Arch's features and performance techniques, check out the [Wiki](https://arch-ecs.gitbook.io/arch)! 
There's more to explore, for example...

## 🤝 Our promise
- [x] Bare minimum - No overengineering, no abstracted hidden costs
- [x] Incredibly fast and efficient
- [x] Is actively maintained and developed
- [x] Grateful for every contribution 

## 🚀 Features
- [x] Archetypes with configurable chunks (16KB by default) for your massive worlds
- [x] Incredibly small Entity size
- [x] Optional `Pure-ECS` for maximum performance and efficiency
- [x] Bulk/Batch Entity operations 
- [x] High-performance Queries
- [x] Multithreaded Queries
- [x] Enumerators
- [x] CommandBuffers
- [x] Events
- [x] Generic and Non-Generic API
- [x] AOT friendly
- [x] Several extensions with systems, tools, source generators and more
- [x] Monogame, Unity, Godot Integration guides
- And much more... 

# 🧩 Extensions

Arch has some extensions that add more features and tools. Among them for example : 
- 🛠️ **_[Arch.Extended](https://github.com/genaray/Arch.Extended)_** >  Adds a set of tools and features to save boilerplate code!
- ⚡ **_[Arch.ZeroAllocJobScheduler](https://github.com/genaray/Arch.ZeroAllocJobScheduler)_** >  The allocation-free job scheduler that runs Arch's multithreaded queries, with dependencies, parallel-for, cancellation and idle workers that sleep!
- 🔎 *_[Godot Entity Debugger](https://github.com/RoadTurtleGames/ArchGodotEntityDebugger)_* > An Arch Entity debugger for the Godot engine!
- 🔎 *_[Stride Entity Debugger](https://github.com/Doprez/stride-arch-ecs)_* > An example of Arch in the Stride engine, with additional entity and system inspector!
- 🔎 *_[Arch.Unity](https://github.com/AnnulusGames/Arch.Unity)_* > A library that makes the integration of Arch in Unity much easier, with many cool new features!
- 🔎 *_[Zinc-Framework](https://github.com/zinc-framework)_* > A small but fine engine framework which is based on Arch and also has its own source generator to define entities declaratively!
- ❓ **_Your Tool-Library?_** > If you develop more tools and features for Arch, let us know and we'll list them here!

# 🚀 Performance
**Arch is the fastest C# ECS for entity creation and bulk structural changes among the libraries in our [published comparison](https://arch-ecs.gitbook.io/arch/misc/comparison).** Configurable chunks also provide competitive iteration performance and control over world growth and unused storage.

The comparison covers Friflo, Frent, DefaultEcs and Svelto.ECS, including the operations where other libraries lead. Read the [benchmark details and reproduction commands](https://arch-ecs.gitbook.io/arch/misc/benchmarks) for the measured versions, APIs and configurations.

# 📖 [Documentation](https://arch-ecs.gitbook.io/arch)
Were we able to convince you? If so, let's get started. 
We have prepared a whole wiki to explain all the important aspects and provide examples. 
Click here for the [documentation](https://arch-ecs.gitbook.io/arch)!

# 💻 Projects using Arch
Arch is already used in some projects, for a more detailed look, take a look at the [wiki](https://github.com/genaray/Arch/wiki/Projects-using-Arch)!

## [Cubetory](https://store.steampowered.com/app/3027060/Cubetory/?l=english)
Build a huge factory on a tiny island! Resources are scarce and unique - tweak and optimize everything for peak efficiency. Start with simple painted cubes, unlock tons of upgrades, and scale up to complex production chains. No enemies, just satisfying spaghetti.
Try it out!

![Ingame screenshot](https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/3027060/f77d8037940b2bbac31045222880a008d48b845e/header.jpg?t=1776101330)

## [Trailblazers](https://store.steampowered.com/app/2671300/Trailblazers_Into_the_March/)
Embark on a thrilling adventure in this roguelite colony-sim strategy game. Command your Landship in tactical battles, care for a crew composed of all sorts of characters, shape your home, manage resources, and lead expeditions into the March. Discover what lies at its heart... and in yours.
Try it out!

![Ingame screenshot](https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/2671300/2511db054028da06b49304c148ef51f851646d44/header.jpg?t=1793875077)

## [Hivetide](https://store.steampowered.com/app/5201750/Hivetide/)
Build your defenses and face the tide. Hivetide is a mix of tower defense and real-time strategy where each bullet counts.
Try it out!

![Ingame screenshot](https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/5201750/f1f29b89c9d0dc597e48bef3d327fd64ac8ae6f9/header.jpg?t=1793866094)

## [Decentraland Unity Client](https://github.com/decentraland/unity-explorer)
Unity Explorer is the official desktop client implementation for Decentraland 2.0, allowing users to explore and interact with the Decentraland metaverse using Unity. This desktop client delivers a smoother, more immersive experience compared to the previous web-based version, setting the foundation for Decentraland's future expansion!
Try it out!

![Ingame screenshot](https://blog.thisiselevation.com/hubfs/Decentraland-Hero.jpg)

## [EquilibriumEngine-CSharp](https://github.com/clibequilibrium/EquilibriumEngine-CSharp)
Equilibrium Engine is a data-oriented C# game engine that takes advantage of ECS pattern followed by Hot-Reloading of your libraries which allows you to quickly iterate on different aspects of your projects.

![Equilibrium Engine screenshot](https://raw.githubusercontent.com/clibequilibrium/EquilibriumEngine-CSharp/master/docs/home.png)

# Contributors
<a href="https://github.com/genaray/Arch/graphs/contributors">
  <img src="https://contrib.rocks/image?repo=genaray/Arch" />
</a>

A huge thanks to all the supporters who did their part, especially [TwistableGolf](https://github.com/TwistableGolf) for their dedication and design of the official Arch logo and banner!
