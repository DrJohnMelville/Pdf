using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Melville.INPC;
using Melville.Parsing.MultiplexSources;
using Melville.Pdf.ComparingReader.Renderers;
using Melville.Pdf.LowLevel.Parsing.ParserContext;
using Melville.StreamInterfaces.Adapters;
using Melville.StreamInterfaces.Streams;

namespace Melville.Pdf.ComparingReader.Viewers.SystemViewers;

public partial class SystemRenderViewModel: IRenderer
{
    public string DisplayName => "Shell Viewer";
    public object RenderTarget => this;
    [AutoNotify] private string message = "";
    private IMultiplexSource? savedTarget;

    public void SetTarget(IMultiplexSource pdfBits, IPasswordSource source) => 
        savedTarget = pdfBits;
    public void SetPage(int page) { /* Do Nothing -- has no current page concept*/ }

    public async Task OpenFileAsync()
    {
        Message = "Saving";
        var name = await WriteToUniqueFileAsync();
        if (name is null)
        {
            Message = "No file to Write";
            return;
        }
        Message = "Opening";
        var process = LaunchViewer(name);
        Message = "Waiting for exit";
        await DeleteFileWhenDoneAsync(process, name);
    }

    private async Task<string?> WriteToUniqueFileAsync()
    {
        if (savedTarget == null) return null;
        var name = UniquePdfName();
        using (var file = File.OpenWrite(name))
        {
            using var _ = Force.Using(savedTarget.ReaderFrom(0), out var reader);
            await reader.AsStream().CopyToAsync(file);
        }

        return name;
    }

    private Process LaunchViewer(string name)
    {
        var process = new Process();
        process.EnableRaisingEvents = true;
        process.StartInfo = new ProcessStartInfo()
        {
            UseShellExecute = true, FileName = name,
        };
        process.Start();
        return process;
    }

    private async ValueTask DeleteFileWhenDoneAsync(Process process, string name)
    {
        await process.WaitForExitAsync();
        await Task.Delay(500);
        while (true)
        {
            try
            {
                Message = "Deleting file.";
                File.Delete(name);
                return;
            }
            catch (Exception)
            {
                Message = "Retrying";
                await Task.Delay(1000);
            }
        }
    }

    private string UniquePdfName() => Path.Join(Path.GetTempPath(), Guid.NewGuid() + ".pdf");
}