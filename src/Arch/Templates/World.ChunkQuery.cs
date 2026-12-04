
using System;

namespace Arch.Core;
public partial class World
{
    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0}"/> delegate.</param>
    public void Query<T0>(in QueryDescription description, ChunkForEach<T0> forEach)
    {
        Query<T0>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0}"/> delegate.</param>
    public void Query<T0>(Query query, ChunkForEach<T0> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1}"/> delegate.</param>
    public void Query<T0, T1>(in QueryDescription description, ChunkForEach<T0, T1> forEach)
    {
        Query<T0, T1>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1}"/> delegate.</param>
    public void Query<T0, T1>(Query query, ChunkForEach<T0, T1> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2}"/> delegate.</param>
    public void Query<T0, T1, T2>(in QueryDescription description, ChunkForEach<T0, T1, T2> forEach)
    {
        Query<T0, T1, T2>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2}"/> delegate.</param>
    public void Query<T0, T1, T2>(Query query, ChunkForEach<T0, T1, T2> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3}"/> delegate.</param>
    public void Query<T0, T1, T2, T3>(in QueryDescription description, ChunkForEach<T0, T1, T2, T3> forEach)
    {
        Query<T0, T1, T2, T3>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3}"/> delegate.</param>
    public void Query<T0, T1, T2, T3>(Query query, ChunkForEach<T0, T1, T2, T3> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>(), chunk.GetUsedSpan<T3>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4>(in QueryDescription description, ChunkForEach<T0, T1, T2, T3, T4> forEach)
    {
        Query<T0, T1, T2, T3, T4>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4>(Query query, ChunkForEach<T0, T1, T2, T3, T4> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>(), chunk.GetUsedSpan<T3>(), chunk.GetUsedSpan<T4>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5>(in QueryDescription description, ChunkForEach<T0, T1, T2, T3, T4, T5> forEach)
    {
        Query<T0, T1, T2, T3, T4, T5>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5>(Query query, ChunkForEach<T0, T1, T2, T3, T4, T5> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>(), chunk.GetUsedSpan<T3>(), chunk.GetUsedSpan<T4>(), chunk.GetUsedSpan<T5>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6>(in QueryDescription description, ChunkForEach<T0, T1, T2, T3, T4, T5, T6> forEach)
    {
        Query<T0, T1, T2, T3, T4, T5, T6>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6>(Query query, ChunkForEach<T0, T1, T2, T3, T4, T5, T6> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>(), chunk.GetUsedSpan<T3>(), chunk.GetUsedSpan<T4>(), chunk.GetUsedSpan<T5>(), chunk.GetUsedSpan<T6>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7>(in QueryDescription description, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7> forEach)
    {
        Query<T0, T1, T2, T3, T4, T5, T6, T7>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7>(Query query, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>(), chunk.GetUsedSpan<T3>(), chunk.GetUsedSpan<T4>(), chunk.GetUsedSpan<T5>(), chunk.GetUsedSpan<T6>(), chunk.GetUsedSpan<T7>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8>(in QueryDescription description, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8> forEach)
    {
        Query<T0, T1, T2, T3, T4, T5, T6, T7, T8>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8>(Query query, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>(), chunk.GetUsedSpan<T3>(), chunk.GetUsedSpan<T4>(), chunk.GetUsedSpan<T5>(), chunk.GetUsedSpan<T6>(), chunk.GetUsedSpan<T7>(), chunk.GetUsedSpan<T8>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(in QueryDescription description, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> forEach)
    {
        Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(Query query, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>(), chunk.GetUsedSpan<T3>(), chunk.GetUsedSpan<T4>(), chunk.GetUsedSpan<T5>(), chunk.GetUsedSpan<T6>(), chunk.GetUsedSpan<T7>(), chunk.GetUsedSpan<T8>(), chunk.GetUsedSpan<T9>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(in QueryDescription description, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> forEach)
    {
        Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(Query query, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>(), chunk.GetUsedSpan<T3>(), chunk.GetUsedSpan<T4>(), chunk.GetUsedSpan<T5>(), chunk.GetUsedSpan<T6>(), chunk.GetUsedSpan<T7>(), chunk.GetUsedSpan<T8>(), chunk.GetUsedSpan<T9>(), chunk.GetUsedSpan<T10>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(in QueryDescription description, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11> forEach)
    {
        Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(Query query, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>(), chunk.GetUsedSpan<T3>(), chunk.GetUsedSpan<T4>(), chunk.GetUsedSpan<T5>(), chunk.GetUsedSpan<T6>(), chunk.GetUsedSpan<T7>(), chunk.GetUsedSpan<T8>(), chunk.GetUsedSpan<T9>(), chunk.GetUsedSpan<T10>(), chunk.GetUsedSpan<T11>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(in QueryDescription description, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12> forEach)
    {
        Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(Query query, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>(), chunk.GetUsedSpan<T3>(), chunk.GetUsedSpan<T4>(), chunk.GetUsedSpan<T5>(), chunk.GetUsedSpan<T6>(), chunk.GetUsedSpan<T7>(), chunk.GetUsedSpan<T8>(), chunk.GetUsedSpan<T9>(), chunk.GetUsedSpan<T10>(), chunk.GetUsedSpan<T11>(), chunk.GetUsedSpan<T12>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(in QueryDescription description, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13> forEach)
    {
        Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(Query query, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>(), chunk.GetUsedSpan<T3>(), chunk.GetUsedSpan<T4>(), chunk.GetUsedSpan<T5>(), chunk.GetUsedSpan<T6>(), chunk.GetUsedSpan<T7>(), chunk.GetUsedSpan<T8>(), chunk.GetUsedSpan<T9>(), chunk.GetUsedSpan<T10>(), chunk.GetUsedSpan<T11>(), chunk.GetUsedSpan<T12>(), chunk.GetUsedSpan<T13>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(in QueryDescription description, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> forEach)
    {
        Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(Query query, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>(), chunk.GetUsedSpan<T3>(), chunk.GetUsedSpan<T4>(), chunk.GetUsedSpan<T5>(), chunk.GetUsedSpan<T6>(), chunk.GetUsedSpan<T7>(), chunk.GetUsedSpan<T8>(), chunk.GetUsedSpan<T9>(), chunk.GetUsedSpan<T10>(), chunk.GetUsedSpan<T11>(), chunk.GetUsedSpan<T12>(), chunk.GetUsedSpan<T13>(), chunk.GetUsedSpan<T14>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(in QueryDescription description, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15> forEach)
    {
        Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(Query query, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>(), chunk.GetUsedSpan<T3>(), chunk.GetUsedSpan<T4>(), chunk.GetUsedSpan<T5>(), chunk.GetUsedSpan<T6>(), chunk.GetUsedSpan<T7>(), chunk.GetUsedSpan<T8>(), chunk.GetUsedSpan<T9>(), chunk.GetUsedSpan<T10>(), chunk.GetUsedSpan<T11>(), chunk.GetUsedSpan<T12>(), chunk.GetUsedSpan<T13>(), chunk.GetUsedSpan<T14>(), chunk.GetUsedSpan<T15>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(in QueryDescription description, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16> forEach)
    {
        Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(Query query, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>(), chunk.GetUsedSpan<T3>(), chunk.GetUsedSpan<T4>(), chunk.GetUsedSpan<T5>(), chunk.GetUsedSpan<T6>(), chunk.GetUsedSpan<T7>(), chunk.GetUsedSpan<T8>(), chunk.GetUsedSpan<T9>(), chunk.GetUsedSpan<T10>(), chunk.GetUsedSpan<T11>(), chunk.GetUsedSpan<T12>(), chunk.GetUsedSpan<T13>(), chunk.GetUsedSpan<T14>(), chunk.GetUsedSpan<T15>(), chunk.GetUsedSpan<T16>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17>(in QueryDescription description, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17> forEach)
    {
        Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17>(Query query, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>(), chunk.GetUsedSpan<T3>(), chunk.GetUsedSpan<T4>(), chunk.GetUsedSpan<T5>(), chunk.GetUsedSpan<T6>(), chunk.GetUsedSpan<T7>(), chunk.GetUsedSpan<T8>(), chunk.GetUsedSpan<T9>(), chunk.GetUsedSpan<T10>(), chunk.GetUsedSpan<T11>(), chunk.GetUsedSpan<T12>(), chunk.GetUsedSpan<T13>(), chunk.GetUsedSpan<T14>(), chunk.GetUsedSpan<T15>(), chunk.GetUsedSpan<T16>(), chunk.GetUsedSpan<T17>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18>(in QueryDescription description, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18> forEach)
    {
        Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18>(Query query, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>(), chunk.GetUsedSpan<T3>(), chunk.GetUsedSpan<T4>(), chunk.GetUsedSpan<T5>(), chunk.GetUsedSpan<T6>(), chunk.GetUsedSpan<T7>(), chunk.GetUsedSpan<T8>(), chunk.GetUsedSpan<T9>(), chunk.GetUsedSpan<T10>(), chunk.GetUsedSpan<T11>(), chunk.GetUsedSpan<T12>(), chunk.GetUsedSpan<T13>(), chunk.GetUsedSpan<T14>(), chunk.GetUsedSpan<T15>(), chunk.GetUsedSpan<T16>(), chunk.GetUsedSpan<T17>(), chunk.GetUsedSpan<T18>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19>(in QueryDescription description, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19> forEach)
    {
        Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19>(Query query, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>(), chunk.GetUsedSpan<T3>(), chunk.GetUsedSpan<T4>(), chunk.GetUsedSpan<T5>(), chunk.GetUsedSpan<T6>(), chunk.GetUsedSpan<T7>(), chunk.GetUsedSpan<T8>(), chunk.GetUsedSpan<T9>(), chunk.GetUsedSpan<T10>(), chunk.GetUsedSpan<T11>(), chunk.GetUsedSpan<T12>(), chunk.GetUsedSpan<T13>(), chunk.GetUsedSpan<T14>(), chunk.GetUsedSpan<T15>(), chunk.GetUsedSpan<T16>(), chunk.GetUsedSpan<T17>(), chunk.GetUsedSpan<T18>(), chunk.GetUsedSpan<T19>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20>(in QueryDescription description, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20> forEach)
    {
        Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20>(Query query, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>(), chunk.GetUsedSpan<T3>(), chunk.GetUsedSpan<T4>(), chunk.GetUsedSpan<T5>(), chunk.GetUsedSpan<T6>(), chunk.GetUsedSpan<T7>(), chunk.GetUsedSpan<T8>(), chunk.GetUsedSpan<T9>(), chunk.GetUsedSpan<T10>(), chunk.GetUsedSpan<T11>(), chunk.GetUsedSpan<T12>(), chunk.GetUsedSpan<T13>(), chunk.GetUsedSpan<T14>(), chunk.GetUsedSpan<T15>(), chunk.GetUsedSpan<T16>(), chunk.GetUsedSpan<T17>(), chunk.GetUsedSpan<T18>(), chunk.GetUsedSpan<T19>(), chunk.GetUsedSpan<T20>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21>(in QueryDescription description, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21> forEach)
    {
        Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21>(Query query, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>(), chunk.GetUsedSpan<T3>(), chunk.GetUsedSpan<T4>(), chunk.GetUsedSpan<T5>(), chunk.GetUsedSpan<T6>(), chunk.GetUsedSpan<T7>(), chunk.GetUsedSpan<T8>(), chunk.GetUsedSpan<T9>(), chunk.GetUsedSpan<T10>(), chunk.GetUsedSpan<T11>(), chunk.GetUsedSpan<T12>(), chunk.GetUsedSpan<T13>(), chunk.GetUsedSpan<T14>(), chunk.GetUsedSpan<T15>(), chunk.GetUsedSpan<T16>(), chunk.GetUsedSpan<T17>(), chunk.GetUsedSpan<T18>(), chunk.GetUsedSpan<T19>(), chunk.GetUsedSpan<T20>(), chunk.GetUsedSpan<T21>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22>(in QueryDescription description, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22> forEach)
    {
        Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22>(Query query, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>(), chunk.GetUsedSpan<T3>(), chunk.GetUsedSpan<T4>(), chunk.GetUsedSpan<T5>(), chunk.GetUsedSpan<T6>(), chunk.GetUsedSpan<T7>(), chunk.GetUsedSpan<T8>(), chunk.GetUsedSpan<T9>(), chunk.GetUsedSpan<T10>(), chunk.GetUsedSpan<T11>(), chunk.GetUsedSpan<T12>(), chunk.GetUsedSpan<T13>(), chunk.GetUsedSpan<T14>(), chunk.GetUsedSpan<T15>(), chunk.GetUsedSpan<T16>(), chunk.GetUsedSpan<T17>(), chunk.GetUsedSpan<T18>(), chunk.GetUsedSpan<T19>(), chunk.GetUsedSpan<T20>(), chunk.GetUsedSpan<T21>(), chunk.GetUsedSpan<T22>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23>(in QueryDescription description, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23> forEach)
    {
        Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23>(Query query, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>(), chunk.GetUsedSpan<T3>(), chunk.GetUsedSpan<T4>(), chunk.GetUsedSpan<T5>(), chunk.GetUsedSpan<T6>(), chunk.GetUsedSpan<T7>(), chunk.GetUsedSpan<T8>(), chunk.GetUsedSpan<T9>(), chunk.GetUsedSpan<T10>(), chunk.GetUsedSpan<T11>(), chunk.GetUsedSpan<T12>(), chunk.GetUsedSpan<T13>(), chunk.GetUsedSpan<T14>(), chunk.GetUsedSpan<T15>(), chunk.GetUsedSpan<T16>(), chunk.GetUsedSpan<T17>(), chunk.GetUsedSpan<T18>(), chunk.GetUsedSpan<T19>(), chunk.GetUsedSpan<T20>(), chunk.GetUsedSpan<T21>(), chunk.GetUsedSpan<T22>(), chunk.GetUsedSpan<T23>());
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s by a <see cref="QueryDescription"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24>(in QueryDescription description, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24> forEach)
    {
        Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24>(Query(in description), forEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s of a <see cref="Core.Query"/> and calls the <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24}"/> once for each,
    ///     with the components of its entities as <see cref="Span{T}"/>s. Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24}"/> delegate.</param>
    public void Query<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24>(Query query, ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24> forEach)
    {
        foreach (ref var chunk in query)
        {
            if (chunk.Count == 0)
            {
                continue;
            }

            forEach(chunk.GetUsedSpan<T0>(), chunk.GetUsedSpan<T1>(), chunk.GetUsedSpan<T2>(), chunk.GetUsedSpan<T3>(), chunk.GetUsedSpan<T4>(), chunk.GetUsedSpan<T5>(), chunk.GetUsedSpan<T6>(), chunk.GetUsedSpan<T7>(), chunk.GetUsedSpan<T8>(), chunk.GetUsedSpan<T9>(), chunk.GetUsedSpan<T10>(), chunk.GetUsedSpan<T11>(), chunk.GetUsedSpan<T12>(), chunk.GetUsedSpan<T13>(), chunk.GetUsedSpan<T14>(), chunk.GetUsedSpan<T15>(), chunk.GetUsedSpan<T16>(), chunk.GetUsedSpan<T17>(), chunk.GetUsedSpan<T18>(), chunk.GetUsedSpan<T19>(), chunk.GetUsedSpan<T20>(), chunk.GetUsedSpan<T21>(), chunk.GetUsedSpan<T22>(), chunk.GetUsedSpan<T23>(), chunk.GetUsedSpan<T24>());
        }
    }

}
