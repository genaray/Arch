
using System;

namespace Arch.Core;

/// <summary>
///     The <see cref="ChunkForEach{T0}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0>(Span<T0> t0Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1>(Span<T0> t0Span, Span<T1> t1Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2, T3}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2, T3>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span, Span<T3> t3Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2, T3, T4}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2, T3, T4>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span, Span<T3> t3Span, Span<T4> t4Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2, T3, T4, T5>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span, Span<T3> t3Span, Span<T4> t4Span, Span<T5> t5Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2, T3, T4, T5, T6>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span, Span<T3> t3Span, Span<T4> t4Span, Span<T5> t5Span, Span<T6> t6Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span, Span<T3> t3Span, Span<T4> t4Span, Span<T5> t5Span, Span<T6> t6Span, Span<T7> t7Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span, Span<T3> t3Span, Span<T4> t4Span, Span<T5> t5Span, Span<T6> t6Span, Span<T7> t7Span, Span<T8> t8Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span, Span<T3> t3Span, Span<T4> t4Span, Span<T5> t5Span, Span<T6> t6Span, Span<T7> t7Span, Span<T8> t8Span, Span<T9> t9Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span, Span<T3> t3Span, Span<T4> t4Span, Span<T5> t5Span, Span<T6> t6Span, Span<T7> t7Span, Span<T8> t8Span, Span<T9> t9Span, Span<T10> t10Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span, Span<T3> t3Span, Span<T4> t4Span, Span<T5> t5Span, Span<T6> t6Span, Span<T7> t7Span, Span<T8> t8Span, Span<T9> t9Span, Span<T10> t10Span, Span<T11> t11Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span, Span<T3> t3Span, Span<T4> t4Span, Span<T5> t5Span, Span<T6> t6Span, Span<T7> t7Span, Span<T8> t8Span, Span<T9> t9Span, Span<T10> t10Span, Span<T11> t11Span, Span<T12> t12Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span, Span<T3> t3Span, Span<T4> t4Span, Span<T5> t5Span, Span<T6> t6Span, Span<T7> t7Span, Span<T8> t8Span, Span<T9> t9Span, Span<T10> t10Span, Span<T11> t11Span, Span<T12> t12Span, Span<T13> t13Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span, Span<T3> t3Span, Span<T4> t4Span, Span<T5> t5Span, Span<T6> t6Span, Span<T7> t7Span, Span<T8> t8Span, Span<T9> t9Span, Span<T10> t10Span, Span<T11> t11Span, Span<T12> t12Span, Span<T13> t13Span, Span<T14> t14Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span, Span<T3> t3Span, Span<T4> t4Span, Span<T5> t5Span, Span<T6> t6Span, Span<T7> t7Span, Span<T8> t8Span, Span<T9> t9Span, Span<T10> t10Span, Span<T11> t11Span, Span<T12> t12Span, Span<T13> t13Span, Span<T14> t14Span, Span<T15> t15Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span, Span<T3> t3Span, Span<T4> t4Span, Span<T5> t5Span, Span<T6> t6Span, Span<T7> t7Span, Span<T8> t8Span, Span<T9> t9Span, Span<T10> t10Span, Span<T11> t11Span, Span<T12> t12Span, Span<T13> t13Span, Span<T14> t14Span, Span<T15> t15Span, Span<T16> t16Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span, Span<T3> t3Span, Span<T4> t4Span, Span<T5> t5Span, Span<T6> t6Span, Span<T7> t7Span, Span<T8> t8Span, Span<T9> t9Span, Span<T10> t10Span, Span<T11> t11Span, Span<T12> t12Span, Span<T13> t13Span, Span<T14> t14Span, Span<T15> t15Span, Span<T16> t16Span, Span<T17> t17Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span, Span<T3> t3Span, Span<T4> t4Span, Span<T5> t5Span, Span<T6> t6Span, Span<T7> t7Span, Span<T8> t8Span, Span<T9> t9Span, Span<T10> t10Span, Span<T11> t11Span, Span<T12> t12Span, Span<T13> t13Span, Span<T14> t14Span, Span<T15> t15Span, Span<T16> t16Span, Span<T17> t17Span, Span<T18> t18Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span, Span<T3> t3Span, Span<T4> t4Span, Span<T5> t5Span, Span<T6> t6Span, Span<T7> t7Span, Span<T8> t8Span, Span<T9> t9Span, Span<T10> t10Span, Span<T11> t11Span, Span<T12> t12Span, Span<T13> t13Span, Span<T14> t14Span, Span<T15> t15Span, Span<T16> t16Span, Span<T17> t17Span, Span<T18> t18Span, Span<T19> t19Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span, Span<T3> t3Span, Span<T4> t4Span, Span<T5> t5Span, Span<T6> t6Span, Span<T7> t7Span, Span<T8> t8Span, Span<T9> t9Span, Span<T10> t10Span, Span<T11> t11Span, Span<T12> t12Span, Span<T13> t13Span, Span<T14> t14Span, Span<T15> t15Span, Span<T16> t16Span, Span<T17> t17Span, Span<T18> t18Span, Span<T19> t19Span, Span<T20> t20Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span, Span<T3> t3Span, Span<T4> t4Span, Span<T5> t5Span, Span<T6> t6Span, Span<T7> t7Span, Span<T8> t8Span, Span<T9> t9Span, Span<T10> t10Span, Span<T11> t11Span, Span<T12> t12Span, Span<T13> t13Span, Span<T14> t14Span, Span<T15> t15Span, Span<T16> t16Span, Span<T17> t17Span, Span<T18> t18Span, Span<T19> t19Span, Span<T20> t20Span, Span<T21> t21Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span, Span<T3> t3Span, Span<T4> t4Span, Span<T5> t5Span, Span<T6> t6Span, Span<T7> t7Span, Span<T8> t8Span, Span<T9> t9Span, Span<T10> t10Span, Span<T11> t11Span, Span<T12> t12Span, Span<T13> t13Span, Span<T14> t14Span, Span<T15> t15Span, Span<T16> t16Span, Span<T17> t17Span, Span<T18> t18Span, Span<T19> t19Span, Span<T20> t20Span, Span<T21> t21Span, Span<T22> t22Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span, Span<T3> t3Span, Span<T4> t4Span, Span<T5> t5Span, Span<T6> t6Span, Span<T7> t7Span, Span<T8> t8Span, Span<T9> t9Span, Span<T10> t10Span, Span<T11> t11Span, Span<T12> t12Span, Span<T13> t13Span, Span<T14> t14Span, Span<T15> t15Span, Span<T16> t16Span, Span<T17> t17Span, Span<T18> t18Span, Span<T19> t19Span, Span<T20> t20Span, Span<T21> t21Span, Span<T22> t22Span, Span<T23> t23Span);

/// <summary>
///     The <see cref="ChunkForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24}"/> delegate is called by <see cref="World"/>.Query once for each <see cref="Chunk"/> with entities,
///     with the components of all its entities as <see cref="Span{T}"/>s. Allows to process whole chunks, for example with SIMD.
/// </summary>
public delegate void ChunkForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24>(Span<T0> t0Span, Span<T1> t1Span, Span<T2> t2Span, Span<T3> t3Span, Span<T4> t4Span, Span<T5> t5Span, Span<T6> t6Span, Span<T7> t7Span, Span<T8> t8Span, Span<T9> t9Span, Span<T10> t10Span, Span<T11> t11Span, Span<T12> t12Span, Span<T13> t13Span, Span<T14> t14Span, Span<T15> t15Span, Span<T16> t16Span, Span<T17> t17Span, Span<T18> t18Span, Span<T19> t19Span, Span<T20> t20Span, Span<T21> t21Span, Span<T22> t22Span, Span<T23> t23Span, Span<T24> t24Span);
