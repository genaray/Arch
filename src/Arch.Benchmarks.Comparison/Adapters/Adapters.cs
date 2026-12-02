using System;
using System.Collections.Generic;
using Arch.Core;
using Friflo.Engine.ECS;
using Frent;
using Archetype = Friflo.Engine.ECS.Archetype;
using Signature = Arch.Core.Signature;

namespace Arch.Benchmarks.Comparison.Adapters;

public sealed class ArchAdapter : EcsAdapter<Core.Entity>
{
    private static readonly Signature _signature = new(typeof(ArchA1), typeof(ArchA2));
    private readonly Core.World _world = Core.World.Create();

    public ArchAdapter(int capacity) : base(capacity) { }

    public override string Name => "Arch";

    public override bool TryTrim()
    {
        _world.TrimExcess();
        return true;
    }

    public override void Dispose() => Core.World.Destroy(_world);

    protected override Core.Entity Create() => _world.Create(in _signature);

    protected override void Destroy(Core.Entity entity) => _world.Destroy(entity);
}

public sealed class FrentAdapter : EcsAdapter<Frent.Entity>
{
    private readonly Frent.World _world = new();

    public FrentAdapter(int capacity) : base(capacity) { }

    public override string Name => "Frent";

    public override void Dispose() => _world.Dispose();

    protected override Frent.Entity Create() => _world.Create<FrentC1, FrentC2>(default, default);

    protected override void Destroy(Frent.Entity entity) => entity.Delete();
}

public sealed class FrifloAdapter : EcsAdapter<Friflo.Engine.ECS.Entity>
{
    private readonly EntityStore _store = new(PidType.UsePidAsId);
    private readonly Archetype _archetype;

    public FrifloAdapter(int capacity) : base(capacity)
    {
        _archetype = _store.GetArchetype(ComponentTypes.Get<FrifloC1, FrifloC2>());
    }

    public override string Name => "Friflo";

    public override void Dispose() { }

    protected override Friflo.Engine.ECS.Entity Create() => _archetype.CreateEntity();

    protected override void Destroy(Friflo.Engine.ECS.Entity entity) => entity.DeleteEntity();
}

public sealed class DefaultEcsAdapter : EcsAdapter<DefaultEcs.Entity>
{
    private readonly DefaultEcs.World _world = new();

    public DefaultEcsAdapter(int capacity) : base(capacity) { }

    public override string Name => "DefaultEcs";

    public override bool TryTrim()
    {
        _world.TrimExcess();
        return true;
    }

    public override void Dispose() => _world.Dispose();

    protected override DefaultEcs.Entity Create()
    {
        var entity = _world.CreateEntity();
        entity.Set<DefaultC1>();
        entity.Set<DefaultC2>();
        return entity;
    }

    protected override void Destroy(DefaultEcs.Entity entity) => entity.Dispose();
}

public static class EcsAdapters
{
    /// <summary>One factory per library, each creates a new empty world.</summary>
    public static IReadOnlyList<Func<int, IEcsAdapter>> Factories { get; } =
    [
        capacity => new ArchAdapter(capacity),
        capacity => new FrentAdapter(capacity),
        capacity => new FrifloAdapter(capacity),
        capacity => new DefaultEcsAdapter(capacity),
    ];
}
