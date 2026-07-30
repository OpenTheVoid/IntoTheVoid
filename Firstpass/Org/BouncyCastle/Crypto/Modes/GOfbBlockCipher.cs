// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Modes.GOfbBlockCipher
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Parameters;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Modes;

public class GOfbBlockCipher : IBlockCipher
{
  private byte[] IV;
  private byte[] ofbV;
  private byte[] ofbOutV;
  private readonly int blockSize;
  private readonly IBlockCipher cipher;
  private bool firstStep = true;
  private int N3;
  private int N4;
  private const int C1 = 16843012;
  private const int C2 = 16843009;

  public GOfbBlockCipher(IBlockCipher cipher)
  {
    this.cipher = cipher;
    this.blockSize = cipher.GetBlockSize();
    if (this.blockSize != 8)
      throw new ArgumentException("GCTR only for 64 bit block ciphers");
    this.IV = new byte[cipher.GetBlockSize()];
    this.ofbV = new byte[cipher.GetBlockSize()];
    this.ofbOutV = new byte[cipher.GetBlockSize()];
  }

  public IBlockCipher GetUnderlyingCipher() => this.cipher;

  public void Init(bool forEncryption, ICipherParameters parameters)
  {
    this.firstStep = true;
    this.N3 = 0;
    this.N4 = 0;
    if (parameters is ParametersWithIV)
    {
      ParametersWithIV parametersWithIv = (ParametersWithIV) parameters;
      byte[] iv = parametersWithIv.GetIV();
      if (iv.Length < this.IV.Length)
      {
        Array.Copy((Array) iv, 0, (Array) this.IV, this.IV.Length - iv.Length, iv.Length);
        for (int index = 0; index < this.IV.Length - iv.Length; ++index)
          this.IV[index] = (byte) 0;
      }
      else
        Array.Copy((Array) iv, 0, (Array) this.IV, 0, this.IV.Length);
      parameters = parametersWithIv.Parameters;
    }
    this.Reset();
    if (parameters == null)
      return;
    this.cipher.Init(true, parameters);
  }

  public string AlgorithmName => this.cipher.AlgorithmName + "/GCTR";

  public bool IsPartialBlockOkay => true;

  public int GetBlockSize() => this.blockSize;

  public int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff)
  {
    if (inOff + this.blockSize > input.Length)
      throw new DataLengthException("input buffer too short");
    if (outOff + this.blockSize > output.Length)
      throw new DataLengthException("output buffer too short");
    if (this.firstStep)
    {
      this.firstStep = false;
      this.cipher.ProcessBlock(this.ofbV, 0, this.ofbOutV, 0);
      this.N3 = this.bytesToint(this.ofbOutV, 0);
      this.N4 = this.bytesToint(this.ofbOutV, 4);
    }
    this.N3 += 16843009;
    this.N4 += 16843012;
    this.intTobytes(this.N3, this.ofbV, 0);
    this.intTobytes(this.N4, this.ofbV, 4);
    this.cipher.ProcessBlock(this.ofbV, 0, this.ofbOutV, 0);
    for (int index = 0; index < this.blockSize; ++index)
      output[outOff + index] = (byte) ((uint) this.ofbOutV[index] ^ (uint) input[inOff + index]);
    Array.Copy((Array) this.ofbV, this.blockSize, (Array) this.ofbV, 0, this.ofbV.Length - this.blockSize);
    Array.Copy((Array) this.ofbOutV, 0, (Array) this.ofbV, this.ofbV.Length - this.blockSize, this.blockSize);
    return this.blockSize;
  }

  public void Reset()
  {
    Array.Copy((Array) this.IV, 0, (Array) this.ofbV, 0, this.IV.Length);
    this.cipher.Reset();
  }

  private int bytesToint(byte[] inBytes, int inOff)
  {
    return (int) ((long) ((int) inBytes[inOff + 3] << 24) & 4278190080L /*0xFF000000*/) + ((int) inBytes[inOff + 2] << 16 /*0x10*/ & 16711680 /*0xFF0000*/) + ((int) inBytes[inOff + 1] << 8 & 65280) + ((int) inBytes[inOff] & (int) byte.MaxValue);
  }

  private void intTobytes(int num, byte[] outBytes, int outOff)
  {
    outBytes[outOff + 3] = (byte) (num >> 24);
    outBytes[outOff + 2] = (byte) (num >> 16 /*0x10*/);
    outBytes[outOff + 1] = (byte) (num >> 8);
    outBytes[outOff] = (byte) num;
  }
}
