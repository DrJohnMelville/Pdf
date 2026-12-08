using System.IO;
using Melville.Parsing.MultiplexSources;
using Melville.Parsing.Streams;
using Melville.Pdf.LowLevel.Filters.FilterProcessing;
using System;
using Melville.StreamInterfaces.Memory;
using Melville.StreamInterfaces;

namespace Melville.Pdf.LowLevel.Model.Objects.StreamParts;

internal class LiteralStreamSource(MultiBufferStreamSource source, StreamFormat sourceFormat) : IStreamDataSource
{
    public StreamFormat SourceFormat { get; } = sourceFormat;

    // this needs to ignore the streamLength parameter or else the writers do not work.
    public IPdfStreamReader OpenRawReader(long streamLength) =>
        new PdfMemoryReader(source.AsMemory());

    public IPdfStreamReader WrapStreamWithDecryptor(
        IPdfStreamReader encryptedStream, PdfDirectObject cryptFilterName) =>
        encryptedStream;
    public IPdfStreamReader WrapStreamWithDecryptor(IPdfStreamReader encryptedStream) =>
        encryptedStream;
}

/// <summary>
/// This is a memory reader that fits into the IPdfStreamReader type
/// </summary>
/// <param name="source">The data to stream from the reader.</param>
public class PdfMemoryReader(ReadOnlyMemory<byte> source) : MemoryReader(source), IPdfStreamReader
{
    /// <inheritdoc/>
    public void Dispose()
    {
        // we do not have and disposal, we just need to implement the interface
    }
}