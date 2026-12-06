using Melville.StreamInterfaces;
using Melville.StreamInterfaces.ParsingBuffers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Melville.Parsing.ReaderExtensions;

/// <summary>
/// Utility methods for getting data out of an IAsyncReader
/// </summary>
public static class ReaderTextExtensions
{
    extension(IAsyncReader reader)
    {
        /// <summary>
        /// Get all the contets of a reader as a string
        /// </summary>
        /// <returns>The string data contained in the reader.</returns>
        public async ValueTask<string> ReadAsStringAsync()
        {
            using var buf = new ParsingBuffer(reader);
            while (!buf.DoneReadingSource) await buf.ReadBytesAsync();
            return Encoding.UTF8.GetString(buf.Peek());
        }

        /// <summary>
        /// Return the contents of a reader as a byte array.
        /// </summary>
        /// <returns>The data previously contained in the reader as a byte array.</returns>
        public async ValueTask<byte[]> ReadAllBytesAsync()
        {
            var (ary, len) = await new AsyncReaderToByteArray(reader, false).ReadAsync();
            return ary;
        }
    }
}
