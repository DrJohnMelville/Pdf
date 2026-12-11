using CoreJ2K.Util;
using Melville.INPC;
using System;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace Melville.Pdf.LowLevel.Filters.JpxDecodeFilters;

internal static partial class RemoveUnusedBytesImpl
{

    static RemoveUnusedBytesImpl() => ImageFactory.Register(RawImageCreator.Instance);

    public static ReadOnlyMemory<byte> GetUsedBytes(this InterleavedImage image)
    {
        var bytesPerQuad = image.NumberOfComponents;
        var data = image.As<RawImage>();

        if (bytesPerQuad >= data.Components) return new ReadOnlyMemory<byte>(data.Bytes);
      
        var bytes = data.Bytes.AsSpan();
        if (bytes.Length % bytesPerQuad != 0) throw new ArgumentException("Invalid length for JPX image");
        
        //start on the second pixel because the first one is in place.
        var sourceSpan = (ReadOnlySpan<byte>)bytes[4..];
        var targetSpan = bytes[bytesPerQuad..];

        ReduceInPlace(ref sourceSpan, ref targetSpan, bytesPerQuad);
        
        return new ReadOnlyMemory<byte>(data.Bytes, 0, bytes.Length - targetSpan.Length);
    }


    public static void ReduceInPlaceSlow(ref ReadOnlySpan<byte> source, ref Span<byte> target, int bytesPerQuad)
    {
        while (source.Length >= 4)
        {
            source[..bytesPerQuad].CopyTo(target);
            source = source[4..];
            target = target[bytesPerQuad..];
        }
    }
    public static void ReduceInPlace(ref ReadOnlySpan<byte> source, ref Span<byte> target, int bytesPerQuad)
    {

        ReduceInPlace512(ref source, ref target, bytesPerQuad);
        ReduceInPlace256(ref source, ref target, bytesPerQuad);
        ReduceInPlace128(ref source, ref target, bytesPerQuad);
        ReduceInPlace64(ref source, ref target, bytesPerQuad);
        ReduceInPlaceSlow(ref source, ref target, bytesPerQuad);
    }


    [MacroItem(512,64, typeof(Vector256))]
    [MacroItem(256,32, typeof(MemoryMarshal))]
    [MacroItem(128, 16)]
    [MacroItem(64, 8)]
    [MacroCode("""
        static void ReduceInPlace~0~(ref ReadOnlySpan<byte> source, ref Span<byte> target, int bytesPerQuad)
        {
            if (!(Vector~0~.IsHardwareAccelerated && source.Length >= ~1~)) return;
            var destIncrement = ~1~ * bytesPerQuad / 4;
    
            var srcBlocks = MemoryMarshal.Cast<byte, Vector~0~<byte>>(source);
            var shuffle = Vector~0~.Create<byte>(FillSpan(bytesPerQuad, stackalloc byte[~1~]));
            foreach(var block in srcBlocks)
            {
                var thisTarget = MemoryMarshal.Cast<byte, Vector~0~<byte>>(target);
                thisTarget[0] = Vector~0~.Shuffle(block, shuffle);
                target = target[destIncrement..];
            }
            source = source[(~1~*srcBlocks.Length)..];
        }
        """)]
    private static Span<byte> FillSpan(int bytes, Span<byte> input)
    {
        input.Fill(255);
        int pos = 0;
        for (int source = 0; source < input.Length; source += 4)
        {
            for (int i = 0; i< bytes; i++)
            {
                input[pos++] = (byte) (source + i);
            }
        }
        return input;

    }

}