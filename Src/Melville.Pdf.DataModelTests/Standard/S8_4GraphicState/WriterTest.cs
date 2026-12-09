using Melville.Pdf.LowLevel.Model.Conventions;
using Melville.Pdf.LowLevel.Writers.ContentStreams;
using System;
using System.IO;
using System.IO.Pipelines;
using System.Threading.Tasks;

namespace Melville.Pdf.DataModelTests.Standard.S8_4GraphicState;

public abstract class WriterTest: IDisposable
{
    private readonly MemoryStream destStream = new ();
    private readonly PipeWriter destPipe;
    protected readonly ContentStreamWriter sut;

    protected WriterTest()
    {
        destPipe = PipeWriter.Create(destStream);
        sut = new ContentStreamWriter(destPipe);
    }
    protected async Task<string> WrittenTextAsync()
    {
        await destPipe.FlushAsync();
        return destStream.GetBuffer().AsSpan(0,(int)destStream.Length).ExtendedAsciiString();
    }

    public void Dispose() => ((IDisposable)sut).Dispose();
}