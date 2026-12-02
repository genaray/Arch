using Arch.Core;
using static NUnit.Framework.Assert;

namespace Arch.Tests;

/// <summary>
///     The <see cref="ArchetypeIdTest"/> class
///     checks that <see cref="Archetype"/>s have stable ids, which <see cref="EntityData"/> uses to find them.
/// </summary>
[TestFixture]
public sealed class ArchetypeIdTest
{
    private World _world;

    [SetUp]
    public void Setup()
    {
        _world = World.Create();
    }

    [TearDown]
    public void Teardown()
    {
        World.Destroy(_world);
    }

    [Test]
    public void IdsAreUniqueAndResolveTheirArchetype()
    {
        _world.Create(new Transform());
        _world.Create(new Transform(), new Rotation());
        _world.Create(new Rotation());
        _world.Create(new Ai());

        var archetypes = _world.Archetypes.AsSpan().ToArray();

        That(archetypes.Select(archetype => archetype.Id), Is.Unique);
        foreach (var archetype in archetypes)
        {
            That(_world.Archetypes.GetById(archetype.Id), Is.SameAs(archetype));
        }
    }

    [Test]
    public void EntitiesFindTheirArchetypeAfterOthersWereDestroyed()
    {
        var first = _world.Create(new Transform());
        var second = _world.Create(new Transform(), new Rotation { X = 2 });
        var third = _world.Create(new Rotation { X = 3 });
        var firstArchetype = _world.GetArchetype(first);
        var secondArchetype = _world.GetArchetype(second);
        var thirdArchetype = _world.GetArchetype(third);

        _world.Destroy(first);
        _world.DestroyArchetype(firstArchetype);

        That(_world.GetArchetype(second), Is.SameAs(secondArchetype));
        That(_world.GetArchetype(third), Is.SameAs(thirdArchetype));
        That(_world.Get<Rotation>(second).X, Is.EqualTo(2));
        That(_world.Get<Rotation>(third).X, Is.EqualTo(3));
    }

    [Test]
    public void IdsOfDestroyedArchetypesAreReused()
    {
        var first = _world.Create(new Transform());
        _world.Create(new Rotation());
        var archetype = _world.GetArchetype(first);
        var id = archetype.Id;

        _world.Destroy(first);
        _world.DestroyArchetype(archetype);
        var created = _world.GetArchetype(_world.Create(new Ai()));

        That(created.Id, Is.EqualTo(id));
        That(_world.Archetypes.GetById(id), Is.SameAs(created));
    }

    [Test]
    public void TryGetByIdFindsOnlyArchetypesThatExist()
    {
        var kept = _world.GetArchetype(_world.Create(new Transform()));
        var entity = _world.Create(new Rotation());
        var removed = _world.GetArchetype(entity);
        var removedId = removed.Id;

        _world.Destroy(entity);
        _world.DestroyArchetype(removed);

        That(_world.Archetypes.TryGetById(kept.Id, out var found), Is.True);
        That(found, Is.SameAs(kept));
        That(_world.Archetypes.TryGetById(removedId, out _), Is.False);
        That(_world.Archetypes.TryGetById(-1, out _), Is.False);
        That(_world.Archetypes.TryGetById(int.MaxValue, out _), Is.False);
    }

    [Test]
    public void ClearResetsIds()
    {
        _world.Create(new Transform());
        _world.Create(new Rotation());

        _world.Clear();
        var archetype = _world.GetArchetype(_world.Create(new Ai()));

        That(archetype.Id, Is.EqualTo(0));
    }
}
