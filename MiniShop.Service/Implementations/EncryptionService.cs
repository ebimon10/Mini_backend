using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using MiniShop.Service.Interfaces;

namespace MiniShop.Service.Implementations;

public class EncryptionService : IEncryptionService
{
    private readonly byte[] _key;

    public EncryptionService(IConfiguration config)
    {
        var keyBase64 = config["Encryption:KeyBase64"]
            ?? throw new InvalidOperationException(
                "Encryption:KeyBase64 is not configured."
            );

        _key = Convert.FromBase64String(keyBase64);

        if (_key.Length != 32)
            throw new InvalidOperationException(
                "Encryption key must be 32 bytes (256 bits)."
            );
    }

    public string Encrypt(string plainText)
    {
        if (string.IsNullOrEmpty(plainText))
            return string.Empty;

        var nonce = RandomNumberGenerator.GetBytes(
            AesGcm.NonceByteSizes.MaxSize
        ); // 12 bytes

        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        var cipherBytes = new byte[plainBytes.Length];

        var tag = new byte[AesGcm.TagByteSizes.MaxSize]; // 16 bytes

        using var aes = new AesGcm(
            _key,
            AesGcm.TagByteSizes.MaxSize
        );

        aes.Encrypt(nonce, plainBytes, cipherBytes, tag);

        // Combine [nonce (12) + tag (16) + ciphertext] into one Base64 string
        var combined = new byte[
            nonce.Length + tag.Length + cipherBytes.Length
        ];

        Buffer.BlockCopy(nonce, 0, combined, 0, nonce.Length);
        Buffer.BlockCopy(tag, 0, combined, nonce.Length, tag.Length);

        Buffer.BlockCopy(
            cipherBytes,
            0,
            combined,
            nonce.Length + tag.Length,
            cipherBytes.Length
        );

        return Convert.ToBase64String(combined);
    }

    public string Decrypt(string cipherTextBase64)
    {
        if (string.IsNullOrEmpty(cipherTextBase64))
            return string.Empty;

        var combined = Convert.FromBase64String(cipherTextBase64);

        var nonceSize = AesGcm.NonceByteSizes.MaxSize; // 12
        var tagSize = AesGcm.TagByteSizes.MaxSize;     // 16

        var nonce = combined[..nonceSize];
        var tag = combined[nonceSize..(nonceSize + tagSize)];
        var cipherBytes = combined[(nonceSize + tagSize)..];

        var plainBytes = new byte[cipherBytes.Length];

        using var aes = new AesGcm(_key, tagSize);

        aes.Decrypt(nonce, cipherBytes, tag, plainBytes);

        return Encoding.UTF8.GetString(plainBytes);
    }
}