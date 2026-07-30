// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.Chacha20Poly1305
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class Chacha20Poly1305 : TlsCipher
{
  private static readonly byte[] Zeroes = new byte[15];
  protected readonly TlsContext context;
  protected readonly ChaCha7539Engine encryptCipher;
  protected readonly ChaCha7539Engine decryptCipher;
  protected readonly byte[] encryptIV;
  protected readonly byte[] decryptIV;

  public Chacha20Poly1305(TlsContext context)
  {
    this.context = TlsUtilities.IsTlsV12(context) ? context : throw new TlsFatalAlert((byte) 80 /*0x50*/);
    int keyLen = 32 /*0x20*/;
    int num = 12;
    int size = 2 * keyLen + 2 * num;
    byte[] keyBlock = TlsUtilities.CalculateKeyBlock(context, size);
    int keyOff1 = 0;
    KeyParameter keyParameter1 = new KeyParameter(keyBlock, keyOff1, keyLen);
    int keyOff2 = keyOff1 + keyLen;
    KeyParameter keyParameter2 = new KeyParameter(keyBlock, keyOff2, keyLen);
    int from1 = keyOff2 + keyLen;
    byte[] numArray1 = Arrays.CopyOfRange(keyBlock, from1, from1 + num);
    int from2 = from1 + num;
    byte[] numArray2 = Arrays.CopyOfRange(keyBlock, from2, from2 + num);
    if (from2 + num != size)
      throw new TlsFatalAlert((byte) 80 /*0x50*/);
    this.encryptCipher = new ChaCha7539Engine();
    this.decryptCipher = new ChaCha7539Engine();
    KeyParameter parameters1;
    KeyParameter parameters2;
    if (context.IsServer)
    {
      parameters1 = keyParameter2;
      parameters2 = keyParameter1;
      this.encryptIV = numArray2;
      this.decryptIV = numArray1;
    }
    else
    {
      parameters1 = keyParameter1;
      parameters2 = keyParameter2;
      this.encryptIV = numArray1;
      this.decryptIV = numArray2;
    }
    this.encryptCipher.Init(true, (ICipherParameters) new ParametersWithIV((ICipherParameters) parameters1, this.encryptIV));
    this.decryptCipher.Init(false, (ICipherParameters) new ParametersWithIV((ICipherParameters) parameters2, this.decryptIV));
  }

  public virtual int GetPlaintextLimit(int ciphertextLimit) => ciphertextLimit - 16 /*0x10*/;

  public virtual byte[] EncodePlaintext(
    long seqNo,
    byte type,
    byte[] plaintext,
    int offset,
    int len)
  {
    KeyParameter macKey = this.InitRecord((IStreamCipher) this.encryptCipher, true, seqNo, this.encryptIV);
    byte[] numArray = new byte[len + 16 /*0x10*/];
    this.encryptCipher.ProcessBytes(plaintext, offset, len, numArray, 0);
    byte[] additionalData = this.GetAdditionalData(seqNo, type, len);
    byte[] recordMac = this.CalculateRecordMac(macKey, additionalData, numArray, 0, len);
    Array.Copy((Array) recordMac, 0, (Array) numArray, len, recordMac.Length);
    return numArray;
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
    KeyParameter macKey = this.InitRecord((IStreamCipher) this.decryptCipher, false, seqNo, this.decryptIV);
    int len1 = len - 16 /*0x10*/;
    byte[] additionalData = this.GetAdditionalData(seqNo, type, len1);
    if (!Arrays.ConstantTimeAreEqual(this.CalculateRecordMac(macKey, additionalData, ciphertext, offset, len1), Arrays.CopyOfRange(ciphertext, offset + len1, offset + len)))
      throw new TlsFatalAlert((byte) 20);
    byte[] outBytes = new byte[len1];
    this.decryptCipher.ProcessBytes(ciphertext, offset, len1, outBytes, 0);
    return outBytes;
  }

  protected virtual KeyParameter InitRecord(
    IStreamCipher cipher,
    bool forEncryption,
    long seqNo,
    byte[] iv)
  {
    byte[] nonce = this.CalculateNonce(seqNo, iv);
    cipher.Init(forEncryption, (ICipherParameters) new ParametersWithIV((ICipherParameters) null, nonce));
    return this.GenerateRecordMacKey(cipher);
  }

  protected virtual byte[] CalculateNonce(long seqNo, byte[] iv)
  {
    byte[] buf = new byte[12];
    TlsUtilities.WriteUint64(seqNo, buf, 4);
    for (int index = 0; index < 12; ++index)
      buf[index] ^= iv[index];
    return buf;
  }

  protected virtual KeyParameter GenerateRecordMacKey(IStreamCipher cipher)
  {
    byte[] numArray = new byte[64 /*0x40*/];
    cipher.ProcessBytes(numArray, 0, numArray.Length, numArray, 0);
    KeyParameter recordMacKey = new KeyParameter(numArray, 0, 32 /*0x20*/);
    Arrays.Fill(numArray, (byte) 0);
    return recordMacKey;
  }

  protected virtual byte[] CalculateRecordMac(
    KeyParameter macKey,
    byte[] additionalData,
    byte[] buf,
    int off,
    int len)
  {
    IMac mac = (IMac) new Poly1305();
    mac.Init((ICipherParameters) macKey);
    this.UpdateRecordMacText(mac, additionalData, 0, additionalData.Length);
    this.UpdateRecordMacText(mac, buf, off, len);
    this.UpdateRecordMacLength(mac, additionalData.Length);
    this.UpdateRecordMacLength(mac, len);
    return MacUtilities.DoFinal(mac);
  }

  protected virtual void UpdateRecordMacLength(IMac mac, int len)
  {
    byte[] le = Pack.UInt64_To_LE((ulong) len);
    mac.BlockUpdate(le, 0, le.Length);
  }

  protected virtual void UpdateRecordMacText(IMac mac, byte[] buf, int off, int len)
  {
    mac.BlockUpdate(buf, off, len);
    int num = len % 16 /*0x10*/;
    if (num == 0)
      return;
    mac.BlockUpdate(Chacha20Poly1305.Zeroes, 0, 16 /*0x10*/ - num);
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
