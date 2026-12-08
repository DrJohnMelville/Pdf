using System;
using System.IO;
using System.Security.Cryptography;
using Melville.Pdf.LowLevel.Filters.FilterProcessing;
using Melville.Pdf.LowLevel.Model.Objects;

namespace Melville.Pdf.LowLevel.Encryption.Cryptography.AesImplementation;

internal class AesDecryptor: ICipherOperations
{
    private readonly Aes encryptor;

    public AesDecryptor(Aes encryptor)
    {
        this.encryptor = encryptor;
    }

    public Span<byte> CryptSpan(Span<byte> input)
    {
        var blockSizeInBytes = encryptor.BlockSize / 8;
//        Span<byte> ret = stackalloc byte[input.Length - blockSizeInBytes];
        var len =
            encryptor.DecryptCbc(input[blockSizeInBytes..], input[..blockSizeInBytes],
            input[blockSizeInBytes..]);
        return input.Slice(blockSizeInBytes, len);
    }

    public IPdfStreamReader CryptStream(IPdfStreamReader input) => 
        new AesDecodeReader(input, encryptor);
}