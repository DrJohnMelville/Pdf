using Melville.StreamInterfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Melville.Pdf.LowLevel.Parsing.ObjectParsers.IndirectValues;

/// <summary>
/// 
/// </summary>
/// <param name="internalReader"></param>
public class LimitedReader(IAsyncReader internalReader) : IAsyncReader, IStreamPosition, IStreamLength
{
    public long LengthLimit { get; set; } = long.MaxValue;
    public long Length => (LengthLimit, internalReader) switch
    {
        (< long.MaxValue, _) => LengthLimit,
        (_, IStreamLength isl) => isl.Length,
        _ => 0
    };

    public long Position { get; private set; }

    public async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellation = default)
    {
        var ret = await internalReader.ReadAsync(
            buffer.TakeMax((int)(LengthLimit - Position)), cancellation);
        Position += ret;
        return ret;

    }
}