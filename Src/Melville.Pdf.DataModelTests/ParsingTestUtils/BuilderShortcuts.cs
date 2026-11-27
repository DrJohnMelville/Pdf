using System;
using System.IO;
using System.Threading.Tasks;
using Melville.FileSystem;
using Melville.Parsing.MultiplexSources;
using Melville.Parsing.Streams;
using Melville.Pdf.DataModelTests.StreamUtilities;
using Melville.Pdf.LowLevel.Model.Conventions;
using Melville.Pdf.LowLevel.Model.Document;
using Melville.Pdf.LowLevel.Writers.Builder;
using Melville.Pdf.LowLevel.Writers.DocumentWriters;

namespace Melville.Pdf.DataModelTests.ParsingTestUtils;

public static class BuilderShortcuts
{
    public static async Task<Stream> AsStreamAsync(this ILowLevelDocumentCreator creator, byte major = 1, byte minor = 7)
    {
        var doc = creator.CreateDocument(major, minor);
        using var output = WritableBuffer.Create();
        using var writer = output.WritingStream();
        await doc.WriteToAsync(writer);
        return output.ReadFrom(0);
    }

    public static async Task<byte[]> AsBytesAsync(this ILowLevelDocumentCreator creator, byte major = 1, byte minor = 7)
    {
        using var asStreamAsync = await AsStreamAsync(creator, major, minor);
        return asStreamAsync.ReadToArray();
    }

    public static async Task<IFile> AsFileAsync(this ILowLevelDocumentCreator creator, byte major = 1, byte minor = 7) =>
        new MemoryFile("S:\\d.pdf", await creator.AsBytesAsync(major, minor));
    public static async Task<IMultiplexSource> AsMultiplexSourceAsync(this ILowLevelDocumentCreator creator, byte major = 1, byte minor = 7) =>
        new MemoryMultiplexer( await creator.AsBytesAsync(major, minor));

    public static async Task<String> AsStringAsync(this ILowLevelDocumentCreator creator, byte major = 1, byte minor = 7) =>
        ExtendedAsciiEncoding.ExtendedAsciiString(await creator.AsBytesAsync(major, minor));

    public static async Task<Stream> AsStreamAsync(this PdfLowLevelDocument creator)
    {
        var doc = creator;
        using var output = WritableBuffer.Create();
        using var writer = output.WritingStream();
        await doc.WriteToAsync(writer);
        return output.ReadFrom(0);
    }

    public static async Task<byte[]> AsBytesAsync(this PdfLowLevelDocument creator)
    {
        using var stream = await AsStreamAsync(creator);
        return stream.ReadToArray();
    }

    public static async Task<IFile> AsFileAsync(this PdfLowLevelDocument creator) =>
        new MemoryFile("S:\\d.pdf", await creator.AsBytesAsync());
    public static async Task<IMultiplexSource> AsMultiplexSource(this PdfLowLevelDocument creator) =>
        new MemoryMultiplexer( await creator.AsBytesAsync());

    public static async Task<String> AsStringAsync(this PdfLowLevelDocument creator) =>
        ExtendedAsciiEncoding.ExtendedAsciiString(await creator.AsBytesAsync());
}