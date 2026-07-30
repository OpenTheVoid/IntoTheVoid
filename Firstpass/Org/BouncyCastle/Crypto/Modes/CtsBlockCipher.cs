// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Modes.CtsBlockCipher
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Modes;

public class CtsBlockCipher : BufferedBlockCipher
{
  private readonly int blockSize;

  public CtsBlockCipher(IBlockCipher cipher)
  {
    switch (cipher)
    {
      case OfbBlockCipher _:
      case CfbBlockCipher _:
        throw new ArgumentException("CtsBlockCipher can only accept ECB, or CBC ciphers");
      default:
        this.cipher = cipher;
        this.blockSize = cipher.GetBlockSize();
        this.buf = new byte[this.blockSize * 2];
        this.bufOff = 0;
        break;
    }
  }

  public override int GetUpdateOutputSize(int length)
  {
    int num1 = length + this.bufOff;
    int num2 = num1 % this.buf.Length;
    return num2 == 0 ? num1 - this.buf.Length : num1 - num2;
  }

  public override int GetOutputSize(int length) => length + this.bufOff;

  public override int ProcessByte(byte input, byte[] output, int outOff)
  {
    int num = 0;
    if (this.bufOff == this.buf.Length)
    {
      num = this.cipher.ProcessBlock(this.buf, 0, output, outOff);
      Array.Copy((Array) this.buf, this.blockSize, (Array) this.buf, 0, this.blockSize);
      this.bufOff = this.blockSize;
    }
    this.buf[this.bufOff++] = (byte) (int) input;
    return num;
  }

  public override int ProcessBytes(
    byte[] input,
    int inOff,
    int length,
    byte[] output,
    int outOff)
  {
    if (length < 0)
      throw new ArgumentException("Can't have a negative input outLength!");
    int blockSize = this.GetBlockSize();
    int updateOutputSize = this.GetUpdateOutputSize(length);
    if (updateOutputSize > 0 && outOff + updateOutputSize > output.Length)
      throw new DataLengthException("output buffer too short");
    int num = 0;
    int length1 = this.buf.Length - this.bufOff;
    if (length > length1)
    {
      Array.Copy((Array) input, inOff, (Array) this.buf, this.bufOff, length1);
      num += this.cipher.ProcessBlock(this.buf, 0, output, outOff);
      Array.Copy((Array) this.buf, blockSize, (Array) this.buf, 0, blockSize);
      this.bufOff = blockSize;
      length -= length1;
      inOff += length1;
      while (length > blockSize)
      {
        Array.Copy((Array) input, inOff, (Array) this.buf, this.bufOff, blockSize);
        num += this.cipher.ProcessBlock(this.buf, 0, output, outOff + num);
        Array.Copy((Array) this.buf, blockSize, (Array) this.buf, 0, blockSize);
        length -= blockSize;
        inOff += blockSize;
      }
    }
    Array.Copy((Array) input, inOff, (Array) this.buf, this.bufOff, length);
    this.bufOff += length;
    return num;
  }

  public override int DoFinal(byte[] output, int outOff)
  {
    if (this.bufOff + outOff > output.Length)
      throw new DataLengthException("output buffer too small in doFinal");
    int blockSize = this.cipher.GetBlockSize();
    int length = this.bufOff - blockSize;
    byte[] numArray = new byte[blockSize];
    if (this.forEncryption)
    {
      this.cipher.ProcessBlock(this.buf, 0, numArray, 0);
      if (this.bufOff < blockSize)
        throw new DataLengthException("need at least one block of input for CTS");
      for (int bufOff = this.bufOff; bufOff != this.buf.Length; ++bufOff)
        this.buf[bufOff] = numArray[bufOff - blockSize];
      for (int index = blockSize; index != this.bufOff; ++index)
        this.buf[index] ^= numArray[index - blockSize];
      (this.cipher is CbcBlockCipher ? ((CbcBlockCipher) this.cipher).GetUnderlyingCipher() : this.cipher).ProcessBlock(this.buf, blockSize, output, outOff);
      Array.Copy((Array) numArray, 0, (Array) output, outOff + blockSize, length);
    }
    else
    {
      byte[] sourceArray = new byte[blockSize];
      (this.cipher is CbcBlockCipher ? ((CbcBlockCipher) this.cipher).GetUnderlyingCipher() : this.cipher).ProcessBlock(this.buf, 0, numArray, 0);
      for (int index = blockSize; index != this.bufOff; ++index)
        sourceArray[index - blockSize] = (byte) ((uint) numArray[index - blockSize] ^ (uint) this.buf[index]);
      Array.Copy((Array) this.buf, blockSize, (Array) numArray, 0, length);
      this.cipher.ProcessBlock(numArray, 0, output, outOff);
      Array.Copy((Array) sourceArray, 0, (Array) output, outOff + blockSize, length);
    }
    int bufOff1 = this.bufOff;
    this.Reset();
    return bufOff1;
  }
}
