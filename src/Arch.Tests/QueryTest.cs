using System.Reflection;
using Arch.Core;
using Arch.Core.Utils;
using Schedulers;
using static NUnit.Framework.Assert;

namespace Arch.Tests;

[TestFixture]
public sealed partial class QueryTest
{
    private JobScheduler _jobScheduler;
    private World? _world;

    private static readonly ComponentType[] _entityGroup = [typeof(Transform), typeof(Rotation)];
    private static readonly ComponentType[] _entityAiGroup = [typeof(Transform), typeof(Rotation), typeof(Ai)];

    private readonly QueryDescription _withoutAiQuery = new( all: [typeof(Transform)], any: [typeof(Rotation)], none: [typeof(Ai)]);
    private readonly QueryDescription _allQuery = new(all: [typeof(Transform), typeof(Rotation)], any: [typeof(Ai)]);

    [OneTimeSetUp]
    public void Setup()
    {
        _jobScheduler = new JobScheduler();

        World.SharedJobScheduler = _jobScheduler;
    }

    [OneTimeTearDown]
    public void Teardown()
    {
        _jobScheduler.Dispose();
    }

    [Test]
    public void AllQuery()
    {
        var query = new QueryDescription(all: [typeof(Transform)]);

        _world = World.Create();
        for (var index = 0; index < 100; index++)
        {
            _world.Create(_entityGroup);
        }

        var count = 0;
        _world.Query(query, _ => count++);
        That(count, Is.EqualTo(100));
    }

    [Test]
    public void SignatureEqualityComparesComponentsWhenHashesCollide()
    {
        var a = WithForcedHash(new Signature([typeof(Transform), typeof(Rotation)]), 12345);
        var b = WithForcedHash(new Signature([typeof(Transform), typeof(Ai)]), 12345);

        That(a.Equals(b), Is.False);
        That(b.Equals(a), Is.False);
    }

    [Test]
    public void QueryDescriptionEqualityComparesSignaturesWhenHashesCollide()
    {
        var a = WithForcedHash(new QueryDescription(all: [typeof(Transform)]), 12345);
        var b = WithForcedHash(new QueryDescription(all: [typeof(Rotation)]), 12345);
        var matching = WithForcedHash(new QueryDescription(all: [typeof(Transform)]), 12345);

        That(a.Equals(b), Is.False);
        That(a.Equals(matching), Is.True);
    }

    private static T WithForcedHash<T>(T value, int hashCode) where T : struct
    {
        // Equal cached hashes model a collision without HashCode's per-process seed.
        object boxed = value;
        typeof(T).GetField("_hashCode", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(boxed, hashCode);
        return (T)boxed;
    }

    [Test]
    public void AnyQuery()
    {
        var query = new QueryDescription(any: [typeof(Transform)]);

        _world = World.Create();
        for (var index = 0; index < 100; index++)
        {
            _world.Create(_entityGroup);
        }

        var count = 0;
        _world.Query(query, _ => count++);
        That(count, Is.EqualTo(100));
    }

    [Test]
    public void NoneQuery()
    {
        var query = new QueryDescription(none: [typeof(Transform)]);

        _world = World.Create();
        for (var index = 0; index < 100; index++)
        {
            _world.Create(_entityGroup);
        }

        var count = 0;
        _world.Query(query, _ => count++);
        That(count, Is.EqualTo(0));
    }

    [Test]
    public void EmptyQuery()
    {
        var query = new QueryDescription(none: [typeof(int)]);

        _world = World.Create();
        _world.Create();

        var count = 0;
        _world.Query(query, _ => count++);
        That(count, Is.EqualTo(1));
    }

    [Test]
    public void ExclusiveQuery()
    {
        var exclusiveGroup = new ComponentType[] { typeof(Transform), typeof(Rotation) };
        var query = new QueryDescription(exclusive: exclusiveGroup);

        _world = World.Create();
        for (var index = 0; index < 100; index++)
        {
            _world.Create(_entityAiGroup);
        }

        var count = 0;
        _world.Query(query, (Entity entity) => count++);
        That(count, Is.EqualTo(0));

        for (var index = 0; index < 100; index++)
        {
            _world.Create(exclusiveGroup);
        }

        count = 0;
        _world.Query(query, (Entity entity) => count++);
        That(count, Is.EqualTo(100));
    }

    private struct HighIdComponent<T> { }

    [Test]
    public void ExclusiveQueryWithComponentInHigherBitSetWord()
    {
        var exclusiveGroup = new ComponentType[] { typeof(Transform), typeof(Rotation) };
        var query = new QueryDescription(exclusive: exclusiveGroup);
        var highestExclusiveWord = Math.Max(exclusiveGroup[0].Id, exclusiveGroup[1].Id) / 32;

        // Register components until one lands in a higher bitset word than the exclusive ones.
        var type = typeof(HighIdComponent<Transform>);
        ComponentType extra = type;
        while (extra.Id / 32 <= highestExclusiveWord)
        {
            type = typeof(HighIdComponent<>).MakeGenericType(type);
            extra = type;
        }

        _world = World.Create();
        _world.Create(new ComponentType[] { typeof(Transform), typeof(Rotation), extra });

        var count = 0;
        _world.Query(query, (Entity entity) => count++);
        That(count, Is.EqualTo(0));

        _world.Create(exclusiveGroup);

        count = 0;
        _world.Query(query, (Entity entity) => count++);
        That(count, Is.EqualTo(1));
    }

    [Test]
    public void ComplexQuery()
    {
        _world = World.Create();
        for (var index = 0; index < 100; index++)
        {
            _world.Create(_entityGroup);
        }

        var count = 0;
        _world.Query(_withoutAiQuery, (Entity entity) => count++);
        That(count, Is.EqualTo(100));
    }

    [Test]
    public void ComplexScenarioQuery()
    {
        _world = World.Create();
        for (var index = 0; index < 100; index++)
        {
            _world.Create(_entityGroup);
        }

        for (var index = 0; index < 100; index++)
        {
            _world.Create(_entityAiGroup);
        }

        var queryCount = 0;
        _world.Query(_withoutAiQuery, (Entity entity) => queryCount++);

        var otherQueryCount = 0;
        _world.Query(_allQuery, (Entity entity) => otherQueryCount++);

        That(queryCount, Is.EqualTo(100));
        That(otherQueryCount, Is.EqualTo(100));
    }
}

public partial class QueryTest
{

    [Test]
    public void GeneratedQueryTest()
    {
        _world = World.Create();
        for (var index = 0; index < 100; index++)
        {
            _world.Create(_entityGroup);
        }

        for (var index = 0; index < 100; index++)
        {
            _world.Create(_entityAiGroup);
        }

        var queryCount = 0;
        _world.Query(in _withoutAiQuery, (Entity entity, ref Transform t) => queryCount++);

        var otherQueryCount = 0;
        _world.Query(in _allQuery, (ref Rotation rot) => otherQueryCount++);

        That(queryCount, Is.EqualTo(100));
        That(otherQueryCount, Is.EqualTo(100));
    }

    [Test]
    public void GeneratedParallelQueryTest()
    {
        _world = World.Create();
        for (var index = 0; index < 1000; index++)
        {
            _world.Create(_entityGroup);
        }

        for (var index = 0; index < 1000; index++)
        {
            _world.Create(_entityAiGroup);
        }

        var queryCount = 0;
        _world.ParallelQuery(in _withoutAiQuery, (Entity entity, ref Transform t) => Interlocked.Increment(ref queryCount));

        var otherQueryCount = 0;
        _world.ParallelQuery(in _allQuery, (ref Rotation rot) => Interlocked.Increment(ref otherQueryCount));

        That(queryCount, Is.EqualTo(1000));
        That(otherQueryCount, Is.EqualTo(1000));
    }

    [Test]
    public void ParallelQueryVisitsEachEntityOnceWithSpareCapacityAndMultipleArchetypes()
    {
        _world = World.Create();
        _world.EnsureCapacity(_entityGroup, 20_000);

        const int amount = 5_000;
        _world.Create(new Span<Entity>(new Entity[amount]), _entityGroup, amount);
        _world.Create(new Span<Entity>(new Entity[amount]), _entityAiGroup, amount);

        var queryCount = 0;
        _world.ParallelQuery(in _allQuery, (ref Rotation rot) => Interlocked.Increment(ref queryCount));

        That(queryCount, Is.EqualTo(amount));

        var transformCount = 0;
        _world.ParallelQuery(new QueryDescription(all: [typeof(Transform)]), (ref Transform t) => Interlocked.Increment(ref transformCount));

        That(transformCount, Is.EqualTo(2 * amount));
    }

    public struct RotCounter : IForEach<Rotation>
    {
        public int Counter;

        public void Update(ref Rotation t0)
        {
            Counter++;
        }
    }

    public struct EntityCounter : IForEachWithEntity<Transform>
    {
        public int Counter;

        public void Update(Entity entity, ref Transform t0)
        {
            Counter++;
        }
    }

    [Test]
    public void GeneratedHpQueryTest()
    {
        _world = World.Create();
        for (var index = 0; index < 100; index++)
        {
            _world.Create(_entityGroup);
        }

        for (var index = 0; index < 100; index++)
        {
            _world.Create(_entityAiGroup);
        }

        var entityCounter = new EntityCounter { Counter = 0 };
        _world.InlineEntityQuery<EntityCounter, Transform>(in _withoutAiQuery, ref entityCounter);

        var rotCounter = new RotCounter { Counter = 0 };
        _world.InlineQuery<RotCounter, Rotation>(in _allQuery, ref rotCounter);

        That(entityCounter.Counter, Is.EqualTo(100));
        That(rotCounter.Counter, Is.EqualTo(100));
    }

    [Test]
    public void GeneratedHpParallelQueryTest()
    {
        _world = World.Create();
        for (var index = 0; index < 1000; index++)
        {
            _world.Create(_entityGroup);
        }

        for (var index = 0; index < 1000; index++)
        {
            _world.Create(_entityAiGroup);
        }

        var entityCounter = new EntityCounter { Counter = 0 };
        _world.InlineEntityQuery<EntityCounter, Transform>(in _withoutAiQuery, ref entityCounter);

        True(true);

        var rotCounter = new RotCounter { Counter = 0 };
        _world.InlineQuery<RotCounter, Rotation>(in _allQuery, ref rotCounter);

        True(true);
    }
}
