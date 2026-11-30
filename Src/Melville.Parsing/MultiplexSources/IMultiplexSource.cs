using Melville.StreamInterfaces;
using Melville.StreamInterfaces.ParsingBuffers;

namespace Melville.Parsing.MultiplexSources;

/// <summary>
/// Represents a source of PDF data.  The various streams returned from this reader are threadsafe and
/// will serialize IO operations among themselves.
/// </summary>
public interface IMultiplexSource : IDisposable
{
#warning eventually I would like to get rid of this -- but the stream filters have to come first.
    /// <summary>
    /// Create a multiplexed reader that begins at a given position.  The readers are threadsafe
    /// </summary>
    /// <param name="position"></param>
    Stream ReadFrom(long position);

    /// <summary>
    /// Create a multiplexed reader that begins at a given position.  The readers are threadsafe
    /// </summary>
    /// <param name="position"></param>
    IMultiplexReader ReaderFrom(long position);
 
    /// <summary>
    /// Create a parsing buffer starting at the given location.  The buffer disposes 
    /// of its underlying reader if needed
    /// </summary>
    /// <param name="position">Starting position to be read from.</param>
    /// <param name="bufferSize">Desired starting size of the buffer, or 0 for default.</param>
    /// <returns>A parsing buffer initialized to the given position</returns>
    ParsingBuffer ParsingBufferFrom(long position, int bufferSize = 0)
    {
        var reader = ReaderFrom(position);
        return new ParsingBuffer(reader, bufferSize).WithDisposedDependency(reader);
    }

    /// <summary>
    /// The length of the represented data.
    /// </summary>
    long Length { get; }

    /// <summary>
    /// Returns a multiplex source with an offset from the current source
    /// </summary>
    /// <param name="offset">Number of bytes into the current source where the new
    /// source should begin</param>
    /// <returns>A, IMultiplexSource that shares data with this one, but with an offset</returns>
    IMultiplexSource OffsetFrom(uint offset);
}

public interface IMultiplexReader: IAsyncReader, ISyncReader, ISeekableStream, IStreamPosition, IStreamLength, IDisposable
{

}