using Melville.INPC;
using Melville.Pdf.ReferenceDocuments.Utility;
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Melville.Pdf.DataModelTests.CmapParsers;

public partial class CmapToCodeTest
{
    private static readonly ParsedCMaps maps = new ParsedCMaps();

    [Before(HookType.Class)]
    public static ValueTask InitializeMapsAsync() => maps.InitializeAsync();

    [Test]
    [Arguments(0, "10", "0000" , 1)]
    [Arguments(0, "19", "0000" , 1)]
    [Arguments(0, "20", "0001" , 1)]
    [Arguments(0, "21", "0002" , 1)]
    [Arguments(0, "30", "0011" , 1)]
    [Arguments(0, "7D", "005E" , 1)]
    [Arguments(0, "7E", "005F" , 1)]
    [Arguments(0, "7F", "000F" , 1)]
    [Arguments(0, "8147", "0000" , 2)]
    [Arguments(0, "8148", "8149" , 2)]
    [Arguments(1, "3A51", "D840DC3E" , 2)]
    [Arguments(1, "0000", "12340020" , 2)]
    [Arguments(1, "0001", "12340021" , 2)]
    [Arguments(1, "0010", "12340030" , 2)]
    [Arguments(1, "005F", "00660066" , 2)]
    [Arguments(1, "0060", "00660069" , 2)]
    [Arguments(1, "0061", "00660066006C" , 2)]
    [Arguments(1, "3A52", "0397" , 2)]
    [Arguments(2, "01", "0020" , 1)]
    public void CMapTest(int map, string hexSource, string hexDest, int expecteDConsumed)
    {
        var soura = hexSource.BitsFromHex();
        var target = new uint[10];
        var result = maps.Maps[map].GetCharacters(soura.AsSpan(), target, out var consumed);
        Assert.Equal(expecteDConsumed, consumed);
        Assert.Equal(hexDest, string.Join("",
            result.ToArray().Select(i=> i.ToString("X4", CultureInfo.InvariantCulture))));
    }

    [Test]
    public void CMapWithInsufficientBufferText()
    {
        var soura = "0061".BitsFromHex();
        var target = new uint[2];
        var result = maps.Maps[1].GetCharacters(soura.AsSpan(), target, out var consumed);
        Assert.Equal(2, consumed);
        Assert.Equal("00660066006C", string.Join("",
            result.ToArray().Select(i=> i.ToString("X4", CultureInfo.InvariantCulture))));

    }
}