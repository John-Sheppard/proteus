using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;

namespace Proteus.Crypto;

public class Cipher
{
    public EncryptionCipher Encryptor { get; private set; }
    public DecryptionCipher Decryptor { get; private set; }

    public Cipher(byte[] secretKey, CipherKind kind)
    {
        if (secretKey.Length != 32)
            throw new ArgumentException("Secret key must be 32 bytes", nameof(secretKey));

        Encryptor = new EncryptionCipher(secretKey, kind);
        Decryptor = new DecryptionCipher(secretKey, kind);
    }

    public (byte[] Ciphertext, byte[] Mac) Encrypt(byte[] plaintext)
    {
        return Encryptor.Encrypt(plaintext);
    }

    public byte[] EncryptUnauth(byte[] plaintext)
    {
        return Encryptor.EncryptUnauth(plaintext);
    }

    public byte[] Decrypt(byte[] ciphertext, byte[] mac)
    {
        return Decryptor.Decrypt(ciphertext, mac);
    }

    public byte[] DecryptUnauth(byte[] ciphertext)
    {
        return Decryptor.DecryptUnauth(ciphertext);
    }

    public (EncryptionCipher, DecryptionCipher) Split()
    {
        return (Encryptor, Decryptor);
    }

    public static Cipher Reunite(EncryptionCipher encryptor, DecryptionCipher decryptor)
    {
        return new Cipher
        {
            Encryptor = encryptor,
            Decryptor = decryptor
        };
    }

    private Cipher() { }
}

internal class CipherInner
{
    private const int MacNBytes = 16;
    private static readonly byte[] NonceA = Enumerable.Repeat((byte)0xAA, 8).ToArray();
    private static readonly byte[] NonceB = Enumerable.Repeat((byte)0xBB, 8).ToArray();

    private readonly Salsa20Engine _noMac;
    private readonly Salsa20Engine _nonceGen;
    private readonly ChaCha20Poly1305 _cipher;
    private int _nBytesCiphered;
    private byte[]? _key;

    public CipherInner(byte[] secretKey, byte[] nonce)
    {
        _noMac = new Salsa20Engine();
        _noMac.Init(true, new ParametersWithIV(new KeyParameter(secretKey), nonce));

        _nonceGen = new Salsa20Engine();
        _nonceGen.Init(true, new ParametersWithIV(new KeyParameter(secretKey), nonce));

        _cipher = new ChaCha20Poly1305();
        _cipher.Init(true, new KeyParameter(secretKey));

        _nBytesCiphered = 0;
    }

    public byte[] GenerateNonce()
    {
        var buf = new byte[12];
        _nonceGen.ProcessBytes(buf, 0, buf.Length, buf, 0);
        return buf;
    }

    public void InitKey(byte[] keyBytes, byte[] nonce)
    {
        if (_key != null) return;

        _key = new byte[32];
        var copyLen = Math.Min(_key.Length, keyBytes.Length);
        Array.Copy(keyBytes, _key, copyLen);

        _nonceGen.Init(true, new ParametersWithIV(new KeyParameter(_key), nonce));
        _noMac.Init(true, new ParametersWithIV(new KeyParameter(_key), nonce));
    }

    public (byte[] Ciphertext, byte[] Mac) Encrypt(byte[] plaintext)
    {
        _nBytesCiphered += plaintext.Length;
        var nonce = GenerateNonce();

        var output = new byte[plaintext.Length + MacNBytes];
        _cipher.Init(true, new AeadParameters(new KeyParameter(_key ?? throw new InvalidOperationException("Key not initialized")), 128, nonce));
        var len = _cipher.ProcessBytes(plaintext, 0, plaintext.Length, output, 0);
        _cipher.DoFinal(output, len);

        var ciphertext = new byte[plaintext.Length];
        var mac = new byte[MacNBytes];
        Array.Copy(output, 0, ciphertext, 0, plaintext.Length);
        Array.Copy(output, plaintext.Length, mac, 0, MacNBytes);

        return (ciphertext, mac);
    }

    public byte[] EncryptUnauth(byte[] plaintext)
    {
        var ciphertext = (byte[])plaintext.Clone();
        _noMac.ProcessBytes(ciphertext, 0, ciphertext.Length, ciphertext, 0);
        return ciphertext;
    }

    public byte[] Decrypt(byte[] ciphertext, byte[] mac)
    {
        var ctextAndMac = ciphertext.Concat(mac).ToArray();
        _nBytesCiphered += ciphertext.Length;

        var nonce = GenerateNonce();
        var plaintext = new byte[ciphertext.Length];

        _cipher.Init(false, new AeadParameters(new KeyParameter(_key ?? throw new InvalidOperationException("Key not initialized")), 128, nonce));
        var len = _cipher.ProcessBytes(ctextAndMac, 0, ctextAndMac.Length, plaintext, 0);
        _cipher.DoFinal(plaintext, len);

        return plaintext;
    }

    public byte[] DecryptUnauth(byte[] ciphertext)
    {
        var plaintext = (byte[])ciphertext.Clone();
        _noMac.ProcessBytes(plaintext, 0, plaintext.Length, plaintext, 0);
        return plaintext;
    }

    public static byte[] FixedNonceForSender(CipherKind kind) =>
        kind == CipherKind.Sender ? NonceA : NonceB;

    public static byte[] FixedNonceForReceiver(CipherKind kind) =>
        kind == CipherKind.Sender ? NonceB : NonceA;
}

public class EncryptionCipher
{
    private readonly CipherInner _inner;
    private readonly CipherKind _kind;

    public EncryptionCipher(byte[] secretKey, CipherKind kind)
    {
        _kind = kind;
        _inner = new CipherInner(secretKey, CipherInner.FixedNonceForSender(kind));
    }

    public void InitKey(byte[] keyBytes)
    {
        _inner.InitKey(keyBytes, CipherInner.FixedNonceForSender(_kind));
    }

    public (byte[] Ciphertext, byte[] Mac) Encrypt(byte[] plaintext)
    {
        return _inner.Encrypt(plaintext);
    }

    public byte[] EncryptUnauth(byte[] plaintext)
    {
        return _inner.EncryptUnauth(plaintext);
    }
}

public class DecryptionCipher
{
    private readonly CipherInner _inner;
    private readonly CipherKind _kind;

    public DecryptionCipher(byte[] secretKey, CipherKind kind)
    {
        _kind = kind;
        _inner = new CipherInner(secretKey, CipherInner.FixedNonceForReceiver(kind));
    }

    public void InitKey(byte[] keyBytes)
    {
        _inner.InitKey(keyBytes, CipherInner.FixedNonceForReceiver(_kind));
    }

    public byte[] Decrypt(byte[] ciphertext, byte[] mac)
    {
        return _inner.Decrypt(ciphertext, mac);
    }

    public byte[] DecryptUnauth(byte[] ciphertext)
    {
        return _inner.DecryptUnauth(ciphertext);
    }
}
