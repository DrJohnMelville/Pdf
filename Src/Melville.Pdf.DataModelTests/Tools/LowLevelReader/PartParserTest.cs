using System;
using System.Linq;
using System.Threading.Tasks;
using Melville.MVVM.WaitingServices;
using Melville.Parsing.MultiplexSources;
using Melville.Pdf.DataModelTests.Asserts;
using Melville.Pdf.DataModelTests.ParsingTestUtils;
using Melville.Pdf.LowLevel.Model.Conventions;
using Melville.Pdf.LowLevel.Model.Objects;
using Melville.Pdf.LowLevel.Parsing.ParserContext;
using Melville.Pdf.LowLevel.Writers.Builder;
using Melville.Pdf.LowLevelViewerParts.LowLevelViewer.DocumentParts;
using Melville.Pdf.LowLevelViewerParts.LowLevelViewer.DocumentParts.References;
using Melville.Pdf.LowLevelViewerParts.LowLevelViewer.DocumentParts.Streams;
using Melville.Pdf.Model.Creators;
using Melville.Pdf.ReferenceDocuments.LowLevel;
using Moq;
using DocumentPart = Melville.Pdf.LowLevelViewerParts.LowLevelViewer.DocumentParts.DocumentPart;

namespace Melville.Pdf.WpfToolTests.LowLevelReader;

public class PartParserTest
{
    private readonly Mock<IWaitingService> waitingService = new();
        
    private readonly PartParser sut = new(Mock.Of<IPasswordSource>());
    [Test]
    [Arguments(1,7)]
    [Arguments(1,3)]
    [Arguments(2,0)]
    public async Task ParseHeaderAsync(byte major, byte minor)
    {
        using var model =  await sut.ParseAsync(
            await MinimalPdfParser.MinimalPdf(major, minor).AsMultiplexSourceAsync(),waitingService.Object);
        Assert.Equal($"PDF-{major}.{minor}", model.Root[0].Title);
    }

    [Test]
    public async Task ParseFinalDictionaryAsync()
    {
        using var model = await sut.ParseAsync(
            await MinimalPdfParser.MinimalPdf().AsMultiplexSourceAsync(),
            waitingService.Object);
        var trailerNode = model.Root.Last();
        Assert.Equal("Trailer: Dictionary", trailerNode.Title);
        Assert.Equal(2, trailerNode.Children.Count);
        Assert.Equal("/Size: 5", trailerNode.Children[1].Title);
        Assert.Equal("/Root: 4 0 R", trailerNode.Children[0].Title);
    }

    [Test]
    public async Task ReportWaitingTimeAsync()
    {
        using var model = await sut.ParseAsync(
            await MinimalPdfParser.MinimalPdf().AsMultiplexSourceAsync(),
            waitingService.Object);
        waitingService.Verify(i=>i.WaitBlock("Loading File", 4, false), Times.Once);
        waitingService.Verify(i=>i.MakeProgress(It.IsAny<string?>()), Times.Exactly(4));
        waitingService.VerifyNoOtherCalls();
    }

    [Test]
    public async Task ParseArrayAsync()
    {
        using var model = await BuildSingleElementFileAsync(_=>
            new PdfArray(new PdfIndirectObject[]{true, false, KnownNames.Max}));
        var array = model.Root[1];
        Assert.Equal("1 0: Array", array.Title);
        Assert.Equal("[0]: true", array.Children[0].Title);
        Assert.Equal("[1]: false", array.Children[1].Title);
        Assert.Equal("[2]: /Max", array.Children[2].Title);
    }
    [Test]
    public async Task ParseSteamAsync()
    {
        using var model = await BuildSingleElementFileAsync(i=>
            new DictionaryBuilder().WithItem(KnownNames.Type, KnownNames.C1).AsStream("The Stream Data"));
        var stream = (StreamPartViewModel)model.Root[1];
        Assert.Equal("1 0: Stream", stream.Title);
        Assert.Equal("/Type: /C1", stream.Children[0].Title);
        Assert.Equal("/Length: 15", stream.Children[1].Title);
        stream.SelectedFormat = stream.Formats.Last();
        var str = (ByteStringViewModel)stream.Content!;
        Assert.Equal("00000000  54 68 65 20 53 74 72 65 61 6D 20 44 61 74 61      The Stream Data", str.HexDump);
        Assert.Equal("The Stream Data", str.AsAsciiString);
    }

    private async Task TestSingleElementAsync(PdfDirectObject item, string renderAs)
    {
        {
            using var model = await BuildSingleElementFileAsync(_ => item);
            Assert.Equal("1 0: " + renderAs, model.Root[1].Title);
        }
    }

    private async Task<ParsedLowLevelDocument> BuildSingleElementFileAsync(
        Func<IPdfObjectCreatorRegistry,PdfDirectObject> item)
    {
        var builder = new LowLevelDocumentBuilder();
        builder.Add(item(builder));
        return await CreateParsedFileAsync(builder);
    }

    private async Task<ParsedLowLevelDocument> CreateParsedFileAsync(ILowLevelDocumentCreator builder) => 
        (await sut.ParseAsync(await builder.AsMultiplexSourceAsync(), waitingService.Object));

    [Test] public Task RenderDoubleValueAsync()=>TestSingleElementAsync(3.14, "3.14");
    [Test] public Task RenderIntegerValueAsync()=>TestSingleElementAsync(314, "314");
    [Test] public Task RenderTrueValueAsync()=>TestSingleElementAsync(true, "true");
    [Test] public Task RenderFalseValueAsync()=>TestSingleElementAsync(false, "false");
    [Test] public Task RenderStringValueAsync()=>TestSingleElementAsync(PdfDirectObject.CreateString("Foo"u8), "(Foo)");
    [Test] public Task RenderSpecialtringValueAsync()=>TestSingleElementAsync(PdfDirectObject.CreateString("o\no"u8), "(o\no)");

    [Test]
    public async Task ParseFourPagesAsync()
    {
        var builder = new PdfDocumentCreator();
        builder.Pages.CreatePage();
        builder.Pages.CreatePage();
        builder.Pages.CreatePage();
        builder.Pages.CreatePage();
        builder.CreateDocument();
        using var doc = await CreateParsedFileAsync(builder.LowLevelCreator);
        Assert.Equal(new CrossReference(3,0), await doc.Pages.PageForNumberAsync(0));
        Assert.Equal(new CrossReference(4,0), await doc.Pages.PageForNumberAsync(1));
        Assert.Equal(new CrossReference(5,0), await doc.Pages.PageForNumberAsync(2));
        Assert.Equal(new CrossReference(6,0), await doc.Pages.PageForNumberAsync(3));
        
    }
}