// Every library gets its own components with the same content, because some of them require a marker interface.
using Friflo.Engine.ECS;
using Svelto.ECS;

namespace Arch.Benchmarks.Comparison;

public struct ArchA1 { public int Value; }
public struct ArchA2 { public int Value; }
public struct ArchA3 { public int Value; }

public struct FrentC1 { public int Value; }
public struct FrentC2 { public int Value; }
public struct FrentC3 { public int Value; }

public struct FrifloC1 : IComponent { public int Value; }
public struct FrifloC2 : IComponent { public int Value; }
public struct FrifloC3 : IComponent { public int Value; }

public struct DefaultC1 { public int Value; }
public struct DefaultC2 { public int Value; }
public struct DefaultC3 { public int Value; }

public struct SveltoC1 : IEntityComponent { public int Value; }
public struct SveltoC2 : IEntityComponent { public int Value; }
public struct SveltoC3 : IEntityComponent { public int Value; }
