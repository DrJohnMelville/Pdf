using BenchmarkDotNet.Attributes;
using Melville.Pdf.LowLevel.Filters.JpxDecodeFilters;
using System;
using System.Buffers;
using System.Linq;

namespace Performance.Playground.Rendering;

public class RemoveUnusedBytes
{
    private static byte[] source = Enumerable.Sequence(0, 30_000, 1).Select(i => (byte)i).ToArray();

    [Benchmark(Baseline = true)]
    public void New()
    {
        ReadOnlySpan<byte> src = source;
        Span<byte> target = source;
        RemoveUnusedBytesImpl.ReduceInPlace(ref src, ref target, 2);
    }

    [Benchmark]
    public void Old()
    {
        ReadOnlySpan<byte> src = source;
        Span<byte> target = source;
        RemoveUnusedBytesImpl.ReduceInPlaceSlow(ref src, ref target, 2);
    }

}