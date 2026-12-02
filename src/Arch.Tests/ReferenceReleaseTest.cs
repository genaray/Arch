using System.Runtime.CompilerServices;
using Arch.Core;
using static NUnit.Framework.Assert;

namespace Arch.Tests;

/// <summary>
///     The <see cref="ReferenceReleaseTest"/> class
///     checks that components do not keep objects alive after their <see cref="Entity"/> was moved or destroyed.
/// </summary>
[TestFixture]
public sealed class ReferenceReleaseTest
{
    private struct Holder
    {
        public object? Target;
    }

    private static readonly QueryDescription _query = new QueryDescription().WithAll<Holder>();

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

    [MethodImpl(MethodImplOptions.NoInlining)]
    private WeakReference CreateHolders(int amount, out Entity first)
    {
        var target = new object();
        first = _world.Create(new Holder { Target = target });
        for (var index = 1; index < amount; index++)
        {
            _world.Create(new Holder { Target = new object() });
        }

        return new WeakReference(target);
    }

    private static bool IsAlive(WeakReference reference)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        return reference.IsAlive;
    }

    [Test]
    public void DestroyEntity()
    {
        var reference = CreateHolders(3, out var first);
        _world.Destroy(first);

        That(IsAlive(reference), Is.False);
    }

    [Test]
    public void RemoveComponentFromEntity()
    {
        var reference = CreateHolders(3, out var first);
        _world.Remove<Holder>(first);

        That(IsAlive(reference), Is.False);
    }

    [Test]
    public void DestroyQuery()
    {
        var reference = CreateHolders(3, out _);
        _world.Destroy(_query);

        That(IsAlive(reference), Is.False);
    }

    [Test]
    public void RemoveComponentFromQuery()
    {
        var reference = CreateHolders(3, out _);
        _world.Add<int>(_query);
        _world.Remove<Holder>(_query);

        That(IsAlive(reference), Is.False);
    }

    [Test]
    public void AddComponentToQuery()
    {
        var reference = CreateHolders(3, out _);
        _world.Add<int>(_query);
        _world.Destroy(_query);

        That(IsAlive(reference), Is.False);
    }
}
