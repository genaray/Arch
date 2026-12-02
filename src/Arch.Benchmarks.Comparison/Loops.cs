using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using Arch.Core;
using Friflo.Engine.ECS;

namespace Arch.Benchmarks.Comparison;

/// <summary>
///     The hand written ways to add the value of the second component to the first one, shared by the benchmarks that iterate.
/// </summary>
public static class ArchLoops
{
    /// <summary>What <c>Arch.System.SourceGenerator</c> emits: the first element of every array once per chunk and <c>Unsafe.Add</c>.</summary>
    public static void UnsafeAdd(Query query)
    {
        foreach (ref var chunk in query)
        {
            ref var first1 = ref chunk.GetFirst<ArchA1>();
            ref var first2 = ref chunk.GetFirst<ArchA2>();
            foreach (var index in chunk)
            {
                Unsafe.Add(ref first1, index).Value += Unsafe.Add(ref first2, index).Value;
            }
        }
    }

    public static void Span(Query query)
    {
        foreach (ref var chunk in query)
        {
            var a = chunk.GetUsedSpan<ArchA1>();
            var b = chunk.GetUsedSpan<ArchA2>();
            for (var index = 0; index < a.Length; index++)
            {
                a[index].Value += b[index].Value;
            }
        }
    }

    public static void Simd(Query query)
    {
        foreach (ref var chunk in query)
        {
            Simd(ref chunk);
        }
    }

    /// <summary>Adds eight values at once, the rest one by one.</summary>
    public static void Simd(ref Chunk chunk)
    {
        var a = MemoryMarshal.Cast<ArchA1, int>(chunk.GetUsedSpan<ArchA1>());
        var b = MemoryMarshal.Cast<ArchA2, int>(chunk.GetUsedSpan<ArchA2>());
        var length = a.Length - (a.Length & (Vector256<int>.Count - 1));
        var vectorsA = MemoryMarshal.Cast<int, Vector256<int>>(a[..length]);
        var vectorsB = MemoryMarshal.Cast<int, Vector256<int>>(b[..length]);
        for (var index = 0; index < vectorsA.Length; index++)
        {
            vectorsA[index] += vectorsB[index];
        }

        for (var index = length; index < a.Length; index++)
        {
            a[index] += b[index];
        }
    }
}

public static class FrentLoops
{
    public static void Simd(Frent.Systems.Query query)
    {
        foreach ((var s1, var s2) in query.EnumerateChunks<FrentC1, FrentC2>())
        {
            var length = s1.Length - (s1.Length & 7);
            var ints = MemoryMarshal.Cast<FrentC1, Vector256<int>>(s1.Slice(0, length));
            var values = MemoryMarshal.Cast<FrentC2, Vector256<int>>(s2.Slice(0, length))[..ints.Length];
            for (var index = 0; index < ints.Length; index++)
            {
                ints[index] += values[index];
            }

            for (var index = length; index < s1.Length; index++)
            {
                s1[index].Value += s2[index].Value;
            }
        }
    }
}

public static class FrifloLoops
{
    public static void Chunks(ArchetypeQuery<FrifloC1, FrifloC2> query)
    {
        foreach ((Chunk<FrifloC1> c1, Chunk<FrifloC2> c2, ChunkEntities _) in query.Chunks)
        {
            var a = c1.Span;
            var b = c2.Span;
            for (var index = 0; index < a.Length; index++)
            {
                a[index].Value += b[index].Value;
            }
        }
    }

    public static void Simd(ArchetypeQuery<FrifloC1, FrifloC2> query)
    {
        foreach ((Chunk<FrifloC1> c1, Chunk<FrifloC2> c2, ChunkEntities _) in query.Chunks)
        {
            var a = c1.AsSpan256<int>();
            var b = c2.AsSpan256<int>();
            var step = c1.StepSpan256;
            for (var index = 0; index < a.Length; index += step)
            {
                var slice = a.Slice(index, step);
                Vector256.Add(Vector256.Create<int>(slice), Vector256.Create<int>(b.Slice(index, step))).CopyTo(slice);
            }
        }
    }
}
