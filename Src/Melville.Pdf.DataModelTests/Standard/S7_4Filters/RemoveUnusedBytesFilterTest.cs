using Melville.Pdf.DataModelTests.SpanShould;
using Melville.Pdf.LowLevel.Filters.JpxDecodeFilters;
using System;
using System.Linq;

namespace Melville.Pdf.DataModelTests.Standard.S7_4Filters;

public class RemoveUnusedBytesFilterTest
{

    [Test]
    public void BaselineReduce1() => SlowMethodTest([0, 4, 8, 12], 1);
    [Test]
    public void BaselineReduce2() => SlowMethodTest([0, 1, 4,5, 8,9, 12, 13], 2);
    [Test]
    public void BaselineReduce3() => SlowMethodTest([0, 1, 2, 4,5,6, 8,9,10, 12,13, 14], 3);

    private static void SlowMethodTest(ReadOnlySpan<byte> answer, int bytesPerQuad)
    {
        Span<byte> target = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15];
        var source = (ReadOnlySpan<byte>)target;
        var origSource = source;
        RemoveUnusedBytesImpl.ReduceInPlaceSlow(ref source, ref target, bytesPerQuad);
        origSource[..(4*bytesPerQuad)].SequenceEqual<byte>(answer).Should().BeTrue();
    }

    [Test]
    [MatrixDataSource]
    public void CheckFastAlgorithm([Matrix(1,2,3)] int bytesPerQuad,
                                    [Matrix(100, 101, 102, 103)] int quads)
    {
        var source = Enumerable.Sequence(0, (4 * quads)-1, 1).Select(i => (byte)i).ToArray();
        Span<byte> targetFast = new byte[(quads * bytesPerQuad)+32];
        Span<byte> targetSlow = new byte[(quads * bytesPerQuad)+32];
        ReadOnlySpan<byte> innerSource = source;
        var target = targetFast;
        RemoveUnusedBytesImpl.ReduceInPlace(ref innerSource, ref target, bytesPerQuad);
        innerSource = source;
        target = targetSlow;
        RemoveUnusedBytesImpl.ReduceInPlaceSlow(ref innerSource, ref target, bytesPerQuad);

        targetFast[..(quads*bytesPerQuad)].Should().Be(targetSlow[..(quads*bytesPerQuad)]);
            
    }
}
