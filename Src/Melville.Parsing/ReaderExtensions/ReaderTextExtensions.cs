using Melville.StreamInterfaces;
using Melville.StreamInterfaces.ParsingBuffers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Melville.Parsing.ReaderExtensions;

public static class ReaderTextExtensions
{
    extension(IAsyncReader reader)
    {
        public async ValueTask<string> ReadAsStringAsync()
        {
            using var buf = new ParsingBuffer(reader);
            while (!buf.DoneReadingSource) await buf.ReadBytesAsync();
            return Encoding.UTF8.GetString(buf.Peek());
        }

        public async ValueTask<byte[]> ReadAllBytesAsync()
        {
            var (ary, len) = await new AsyncReaderToByteArray(reader, false).ReadAsync();
            return ary;
        }
    }
}
