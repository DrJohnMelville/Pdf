using System;
using System.Buffers;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Melville.Hacks;
using Melville.Parsing.IStreamAdaptors;
using Melville.Pdf.ComparingReader.Renderers;
using Melville.Pdf.LowLevel.Model.Conventions;
using Melville.Pdf.LowLevel.Model.Objects;
using Melville.Pdf.LowLevelViewerParts.LowLevelViewer.DocumentParts.References;
using Melville.Pdf.Model.Documents;
using Melville.Pdf.Wpf.Controls;
using Melville.StreamInterfaces;
using Melville.StreamInterfaces.Streams;

namespace Melville.Pdf.ComparingReader.REPLs;

public readonly struct ReplViewModelFactory
{
    private readonly IMultiRenderer renderer;
    private readonly IPageSelector pageSel;

    public ReplViewModelFactory(IMultiRenderer renderer, IPageSelector pageSel)
    {
        this.renderer = renderer;
        this.pageSel = pageSel;
    }

    public async ValueTask<ReplViewModel> CreateAsync(CrossReference? crossReference)
    {
        using var srcReader = renderer.GetCurrentTargetReader();
        using var src2Reader = srcReader.ReaderFrom(0).AsStream();
#warning fix this to load a byte stream directly
        var buffer = new byte[srcReader.Length];
        await buffer.FillBufferAsync(0, (int)srcReader.Length, src2Reader);
        var doc = await PdfDocument.ReadAsync(new MemoryStream(buffer));

        if (crossReference.HasValue && doc.LowLevel.Objects.TryGetValue(
                (crossReference.Value.Object, crossReference.Value.Generation), out var indir) &&
            (await indir.LoadValueAsync()).TryGet(out PdfStream? stream))
        {
            var text = await ReadContentStringAsync(stream);
            return new ReplViewModel(text, renderer, buffer, indir, pageSel);
        }
        return await CreateFromCurrentPageAsync(doc, buffer);
    }

    private static async Task<string> ReadContentStringAsync(PdfStream stream)
    {
        using var source = await stream.ReaderForContentAsync();
        return await ReadContentStringAsync(source);
    }

    private static async Task<string> ReadContentStringAsync(IAsyncReader source)
    {
        var sb = new StringBuilder();
        using var strBuffer = new PooledBuffer<byte>(4096);
        int len = 0;
        do
        {
            len = await source.ReadAsync(strBuffer.AsMemory());
            sb.Append(ExtendedAsciiEncoding.ExtendedAsciiString(strBuffer.AsSpan(0, len)));
        } while (len > 0);

        var text = sb.ToString();
        return text;
    }

    private async Task<ReplViewModel> CreateFromCurrentPageAsync(PdfDocument doc, byte[] buffer)
    {
        var page = await (await doc.PagesAsync()).GetPageAsync(pageSel.Page - 1);
        var content = page.LowLevel.RawItems[KnownNames.Contents];
        var replContent = await ReadContentStringAsync(await page.GetContentBytesAsync());
        return new(replContent, renderer, buffer, content, pageSel);
    }
}