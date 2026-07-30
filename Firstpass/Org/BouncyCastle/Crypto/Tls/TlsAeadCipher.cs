// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsAeadCipher
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class TlsAeadCipher : TlsCipher
{
  public const int NONCE_RFC5288 = 1;
  internal const int NONCE_DRAFT_CHACHA20_POLY1305 = 2;
  protected readonly TlsContext context;
  protected readonly int macSize;
  protected readonly int record_iv_length;
  protected readonly IAeadBlockCipher encryptCipher;
  protected readonly IAeadBlockCipher decryptCipher;
  protected readonly byte[] encryptImplicitNonce;
  protected readonly byte[] decryptImplicitNonce;
  protected readonly int nonceMode;

  public TlsAeadCipher(
    TlsContext context,
    IAeadBlockCipher clientWriteCipher,
    IAeadBlockCipher serverWriteCipher,
    int cipherKeySize,
    int macSize)
    : this(context, clientWriteCipher, serverWriteCipher, cipherKeySize, macSize, 1)
  {
  }

  internal TlsAeadCipher(
    TlsContext context,
    IAeadBlockCipher clientWriteCipher,
    IAeadBlockCipher serverWriteCipher,
    int cipherKeySize,
    int macSize,
    int nonceMode)
  {
    if (!TlsUtilities.IsTlsV12(context))
      throw new TlsFatalAlert((byte) 80 /*0x50*/);
    this.nonceMode = nonceMode;
    int num;
    if (nonceMode != 1)
    {
      if (nonceMode != 2)
        throw new TlsFatalAlert((byte) 80 /*0x50*/);
      num = 12;
      this.record_iv_length = 0;
    }
    else
    {
      num = 4;
      this.record_iv_length = 8;
    }
    this.context = context;
    this.macSize = macSize;
    int size = 2 * cipherKeySize + 2 * num;
    byte[] keyBlock = TlsUtilities.CalculateKeyBlock(context, size);
    int keyOff1 = 0;
    KeyParameter keyParameter1 = new KeyParameter(keyBlock, keyOff1, cipherKeySize);
    int keyOff2 = keyOff1 + cipherKeySize;
    KeyParameter keyParameter2 = new KeyParameter(keyBlock, keyOff2, cipherKeySize);
    int from1 = keyOff2 + cipherKeySize;
    byte[] numArray1 = Arrays.CopyOfRange(keyBlock, from1, from1 + num);
    int from2 = from1 + num;
    byte[] numArray2 = Arrays.CopyOfRange(keyBlock, from2, from2 + num);
    if (from2 + num != size)
      throw new TlsFatalAlert((byte) 80 /*0x50*/);
    KeyParameter key1;
    KeyParameter key2;
    if (context.IsServer)
    {
      this.encryptCipher = serverWriteCipher;
      this.decryptCipher = clientWriteCipher;
      this.encryptImplicitNonce = numArray2;
      this.decryptImplicitNonce = numArray1;
      key1 = keyParameter2;
      key2 = keyParameter1;
    }
    else
    {
      this.encryptCipher = clientWriteCipher;
      this.decryptCipher = serverWriteCipher;
      this.encryptImplicitNonce = numArray1;
      this.decryptImplicitNonce = numArray2;
      key1 = keyParameter1;
      key2 = keyParameter2;
    }
    byte[] nonce = new byte[num + this.record_iv_length];
    this.encryptCipher.Init(true, (ICipherParameters) new AeadParameters(key1, 8 * macSize, nonce));
    this.decryptCipher.Init(false, (ICipherParameters) new AeadParameters(key2, 8 * macSize, nonce));
  }

  public virtual int GetPlaintextLimit(int ciphertextLimit)
  {
    return ciphertextLimit - this.macSize - this.record_iv_length;
  }

  public virtual byte[] EncodePlaintext(
    long seqNo,
    byte type,
    byte[] plaintext,
    int offset,
    int len)
  {
    byte[] numArray1 = new byte[this.encryptImplicitNonce.Length + this.record_iv_length];
    switch (this.nonceMode)
    {
      case 1:
        Array.Copy((Array) this.encryptImplicitNonce, 0, (Array) numArray1, 0, this.encryptImplicitNonce.Length);
        TlsUtilities.WriteUint64(seqNo, numArray1, this.encryptImplicitNonce.Length);
        break;
      case 2:
        TlsUtilities.WriteUint64(seqNo, numArray1, numArray1.Length - 8);
        for (int index = 0; index < this.encryptImplicitNonce.Length; ++index)
          numArray1[index] ^= this.encryptImplicitNonce[index];
        break;
      default:
        throw new TlsFatalAlert((byte) 80 /*0x50*/);
    }
    int inOff = offset;
    int len1 = len;
    byte[] numArray2 = new byte[this.record_iv_length + this.encryptCipher.GetOutputSize(len1)];
    if (this.record_iv_length != 0)
      Array.Copy((Array) numArray1, numArray1.Length - this.record_iv_length, (Array) numArray2, 0, this.record_iv_length);
    int recordIvLength = this.record_iv_length;
    byte[] additionalData = this.GetAdditionalData(seqNo, type, len1);
    AeadParameters parameters = new AeadParameters((KeyParameter) null, 8 * this.macSize, numArray1, additionalData);
    int num;
    try
    {
      this.encryptCipher.Init(true, (ICipherParameters) parameters);
      int outOff = recordIvLength + this.encryptCipher.ProcessBytes(plaintext, inOff, len1, numArray2, recordIvLength);
      num = outOff + this.encryptCipher.DoFinal(numArray2, outOff);
    }
    catch (Exception ex)
    {
      throw new TlsFatalAlert((byte) 80 /*0x50*/, ex);
    }
    if (num != numArray2.Length)
      throw new TlsFatalAlert((byte) 80 /*0x50*/);
    return numArray2;
  }

  public virtual byte[] DecodeCiphertext(
    long seqNo,
    byte type,
    byte[] ciphertext,
    int offset,
    int len)
  {
    if (this.GetPlaintextLimit(len) < 0)
      throw new TlsFatalAlert((byte) 50);
    byte[] numArray = new byte[this.decryptImplicitNonce.Length + this.record_iv_length];
    switch (this.nonceMode)
    {
      case 1:
        Array.Copy((Array) this.decryptImplicitNonce, 0, (Array) numArray, 0, this.decryptImplicitNonce.Length);
        Array.Copy((Array) ciphertext, offset, (Array) numArray, numArray.Length - this.record_iv_length, this.record_iv_length);
        break;
      case 2:
        TlsUtilities.WriteUint64(seqNo, numArray, numArray.Length - 8);
        for (int index = 0; index < this.decryptImplicitNonce.Length; ++index)
          numArray[index] ^= this.decryptImplicitNonce[index];
        break;
      default:
        throw new TlsFatalAlert((byte) 80 /*0x50*/);
    }
    int inOff = offset + this.record_iv_length;
    int len1 = len - this.record_iv_length;
    int outputSize = this.decryptCipher.GetOutputSize(len1);
    byte[] outBytes = new byte[outputSize];
    int outOff1 = 0;
    byte[] additionalData = this.GetAdditionalData(seqNo, type, outputSize);
    AeadParameters parameters = new AeadParameters((KeyParameter) null, 8 * this.macSize, numArray, additionalData);
    int num;
    try
    {
      this.decryptCipher.Init(false, (ICipherParameters) parameters);
      int outOff2 = outOff1 + this.decryptCipher.ProcessBytes(ciphertext, inOff, len1, outBytes, outOff1);
      num = outOff2 + this.decryptCipher.DoFinal(outBytes, outOff2);
    }
    catch (Exception ex)
    {
      throw new TlsFatalAlert((byte) 20, ex);
    }
    if (num != outBytes.Length)
      throw new TlsFatalAlert((byte) 80 /*0x50*/);
    return outBytes;
  }

  protected virtual byte[] GetAdditionalData(long seqNo, byte type, int len)
  {
    byte[] buf = new byte[13];
    TlsUtilities.WriteUint64(seqNo, buf, 0);
    TlsUtilities.WriteUint8(type, buf, 8);
    TlsUtilities.WriteVersion(this.context.ServerVersion, buf, 9);
    TlsUtilities.WriteUint16(len, buf, 11);
    return buf;
  }
}
