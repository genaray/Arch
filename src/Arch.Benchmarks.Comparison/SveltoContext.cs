using System;
using Svelto.DataStructures;
using Svelto.ECS;
using Svelto.ECS.Schedulers;

namespace Arch.Benchmarks.Comparison;

/// <summary>
///     The parts of Svelto.ECS every benchmark needs: a root, a group and an engine that can query the entities.
///     Svelto entities have a fixed set of components, so it takes no part in the add and remove benchmark.
/// </summary>
public sealed class SveltoContext : IDisposable
{
    public static readonly ExclusiveGroup Group = new();

    public sealed class Descriptor : GenericEntityDescriptor<SveltoC1, SveltoC2> { }

    public sealed class Engine : IQueryingEntitiesEngine
    {
        public EntitiesDB entitiesDB { get; set; }

        public void Ready() { }

        public void Sum()
        {
            (NB<SveltoC1> c1, NB<SveltoC2> c2, int count) = entitiesDB.QueryEntities<SveltoC1, SveltoC2>(Group);
            for (var index = 0; index < count; index++)
            {
                c1[index].Value += c2[index].Value;
            }
        }
    }

    public SimpleEntitiesSubmissionScheduler Scheduler { get; } = new();
    public EnginesRoot Root { get; }
    public IEntityFactory Factory { get; }
    public IEntityFunctions Functions { get; }
    public Engine Queries { get; } = new();

    public SveltoContext()
    {
        Root = new EnginesRoot(Scheduler);
        Factory = Root.GenerateEntityFactory();
        Functions = Root.GenerateEntityFunctions();
        Root.AddEngine(Queries);
    }

    public void Create(int amount)
    {
        for (uint id = 0; id < amount; id++)
        {
            Factory.BuildEntity<Descriptor>(id, Group).GetOrAdd<SveltoC2>() = new SveltoC2 { Value = 1 };
        }

        Scheduler.SubmitEntities();
    }

    public void Dispose()
    {
        Root.Dispose();
        Scheduler.Dispose();
    }
}
