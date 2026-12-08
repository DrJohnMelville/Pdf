using Melville.StreamInterfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Melville.Pdf.LowLevel.Parsing.ObjectParsers.IndirectValues;

/// <summary>
/// This is a reader that wraps another reader and limits the number of bytes that can be read from it.
/// </summary>
/// <param name="internalReader">The reader to wrap and limit.</param>
public class LimitedReader(IAsyncReader internalReader) : IAsyncReader, IStreamPosition, IStreamLength
{
    /// <summary>
    /// Gets or sets the maximum number of bytes that can be read.
    /// </summary>
    /// <remarks>The default value is <see cref="long.MaxValue" />, which does not impose a practical length
    /// limit.</remarks>
    public long LengthLimit { get; set; } = long.MaxValue;

    /// <inheritdoc/>
    public long Length => (LengthLimit, internalReader) switch
    {
        (< long.MaxValue, _) => LengthLimit,
        (_, IStreamLength isl) => isl.Length,
        _ => 0
    };

    /// <inheritdoc/>
    public long Position { get; private set; }

    /// <inheritdoc/>
    public async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellation = default)
    {
        var ret = await internalReader.ReadAsync(
            buffer.TakeMax((int)(LengthLimit - Position)), cancellation);
        Position += ret;
        return ret;

    }
}