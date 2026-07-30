// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsNullCipher
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class TlsNullCipher : TlsCipher
{
  protected readonly TlsContext context;
  protected readonly TlsMac writeMac;
  protected readonly TlsMac readMac;

  public TlsNullCipher(TlsContext context)
  {
    this.context = context;
    this.writeMac = (TlsMac) null;
    this.readMac = (TlsMac) null;
  }

  public TlsNullCipher(TlsContext context, IDigest clientWriteDigest, IDigest serverWriteDigest)
  {
    if (clientWriteDigest == null != (serverWriteDigest == null))
      throw new TlsFatalAlert((byte) 80 /*0x50*/);
    this.context = context;
    TlsMac tlsMac1 = (TlsMac) null;
    TlsMac tlsMac2 = (TlsMac) null;
    if (clientWriteDigest != null)
    {
      int size = clientWriteDigest.GetDigestSize() + serverWriteDigest.GetDigestSize();
      byte[] keyBlock = TlsUtilities.CalculateKeyBlock(context, size);
      int keyOff1 = 0;
      tlsMac1 = new TlsMac(context, clientWriteDigest, keyBlock, keyOff1, clientWriteDigest.GetDigestSize());
      int keyOff2 = keyOff1 + clientWriteDigest.GetDigestSize();
      tlsMac2 = new TlsMac(context, serverWriteDigest, keyBlock, keyOff2, serverWriteDigest.GetDigestSize());
      if (keyOff2 + serverWriteDigest.GetDigestSize() != size)
        throw new TlsFatalAlert((byte) 80 /*0x50*/);
    }
    if (context.IsServer)
    {
      this.writeMac = tlsMac2;
      this.readMac = tlsMac1;
    }
    else
    {
      this.writeMac = tlsMac1;
      this.readMac = tlsMac2;
    }
  }

  public virtual int GetPlaintextLimit(int ciphertextLimit)
  {
    int plaintextLimit = ciphertextLimit;
    if (this.writeMac != null)
      plaintextLimit -= this.writeMac.Size;
    return plaintextLimit;
  }

  public virtual byte[] EncodePlaintext(
    long seqNo,
    byte type,
    byte[] plaintext,
    int offset,
    int len)
  {
    if (this.writeMac == null)
      return Arrays.CopyOfRange(plaintext, offset, offset + len);
    byte[] mac = this.writeMac.CalculateMac(seqNo, type, plaintext, offset, len);
    byte[] destinationArray = new byte[len + mac.Length];
    Array.Copy((Array) plaintext, offset, (Array) destinationArray, 0, len);
    Array.Copy((Array) mac, 0, (Array) destinationArray, len, mac.Length);
    return destinationArray;
  }

  public virtual byte[] DecodeCiphertext(
    long seqNo,
    byte type,
    byte[] ciphertext,
    int offset,
    int len)
  {
    if (this.readMac == null)
      return Arrays.CopyOfRange(ciphertext, offset, offset + len);
    int size = this.readMac.Size;
    if (len < size)
      throw new TlsFatalAlert((byte) 50);
    int length = len - size;
    if (!Arrays.ConstantTimeAreEqual(Arrays.CopyOfRange(ciphertext, offset + length, offset + len), this.readMac.CalculateMac(seqNo, type, ciphertext, offset, length)))
      throw new TlsFatalAlert((byte) 20);
    return Arrays.CopyOfRange(ciphertext, offset, offset + length);
  }
}
