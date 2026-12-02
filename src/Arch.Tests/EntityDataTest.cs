using Arch.Core;
using static NUnit.Framework.Assert;

namespace Arch.Tests;

/// <summary>
///     The <see cref="EntityDataTest"/> class
///     checks that the <see cref="EntityData"/> of an <see cref="Entity"/> gives access to its archetype, chunk and components.
/// </summary>
[TestFixture]
public sealed class EntityDataTest
{
    private World _world;
    private Entity _entity;

    [SetUp]
    public void Setup()
    {
        _world = World.Create();
        _world.Create(new Transform());
        _entity = _world.Create(new Transform { X = 1 }, new Rotation { X = 2 });
    }

    [TearDown]
    public void Teardown()
    {
        World.Destroy(_world);
    }

    [Test]
    public void ResolvesArchetypeEntityAndChunk()
    {
        var data = _world.GetEntityData(_entity);

        That(data.GetArchetype(_world.Archetypes), Is.SameAs(_world.GetArchetype(_entity)));
        That(data.GetEntity(_world.Archetypes), Is.EqualTo(_entity));
        That(data.GetChunk(_world.Archetypes).Count, Is.EqualTo(1));
    }

    [Test]
    public void GetsComponents()
    {
        var data = _world.GetEntityData(_entity);

        That(data.Get<Transform>(_world.Archetypes).X, Is.EqualTo(1));
        That(data.Get<Rotation>(_world.Archetypes).X, Is.EqualTo(2));
    }

    [Test]
    public void SetsComponents()
    {
        var data = _world.GetEntityData(_entity);
        data.Set(_world.Archetypes, new Rotation { X = 5 });
        data.Get<Transform>(_world.Archetypes).X = 7;

        That(_world.Get<Rotation>(_entity).X, Is.EqualTo(5));
        That(_world.Get<Transform>(_entity).X, Is.EqualTo(7));
    }
}
