// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Macs.VmpcMac
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Parameters;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Macs;

public class VmpcMac : IMac
{
  private byte g;
  private byte n;
  private byte[] P;
  private byte s;
  private byte[] T;
  private byte[] workingIV;
  private byte[] workingKey;
  private byte x1;
  private byte x2;
  private byte x3;
  private byte x4;

  public virtual int DoFinal(byte[] output, int outOff)
  {
    for (int index = 1; index < 25; ++index)
    {
      this.s = this.P[(int) this.s + (int) this.P[(int) this.n & (int) byte.MaxValue] & (int) byte.MaxValue];
      this.x4 = this.P[(int) this.x4 + (int) this.x3 + index & (int) byte.MaxValue];
      this.x3 = this.P[(int) this.x3 + (int) this.x2 + index & (int) byte.MaxValue];
      this.x2 = this.P[(int) this.x2 + (int) this.x1 + index & (int) byte.MaxValue];
      this.x1 = this.P[(int) this.x1 + (int) this.s + index & (int) byte.MaxValue];
      this.T[(int) this.g & 31 /*0x1F*/] = (byte) ((uint) this.T[(int) this.g & 31 /*0x1F*/] ^ (uint) this.x1);
      this.T[(int) this.g + 1 & 31 /*0x1F*/] = (byte) ((uint) this.T[(int) this.g + 1 & 31 /*0x1F*/] ^ (uint) this.x2);
      this.T[(int) this.g + 2 & 31 /*0x1F*/] = (byte) ((uint) this.T[(int) this.g + 2 & 31 /*0x1F*/] ^ (uint) this.x3);
      this.T[(int) this.g + 3 & 31 /*0x1F*/] = (byte) ((uint) this.T[(int) this.g + 3 & 31 /*0x1F*/] ^ (uint) this.x4);
      this.g = (byte) ((int) this.g + 4 & 31 /*0x1F*/);
      byte num = this.P[(int) this.n & (int) byte.MaxValue];
      this.P[(int) this.n & (int) byte.MaxValue] = this.P[(int) this.s & (int) byte.MaxValue];
      this.P[(int) this.s & (int) byte.MaxValue] = num;
      this.n = (byte) ((int) this.n + 1 & (int) byte.MaxValue);
    }
    for (int index = 0; index < 768 /*0x0300*/; ++index)
    {
      this.s = this.P[(int) this.s + (int) this.P[index & (int) byte.MaxValue] + (int) this.T[index & 31 /*0x1F*/] & (int) byte.MaxValue];
      byte num = this.P[index & (int) byte.MaxValue];
      this.P[index & (int) byte.MaxValue] = this.P[(int) this.s & (int) byte.MaxValue];
      this.P[(int) this.s & (int) byte.MaxValue] = num;
    }
    byte[] sourceArray = new byte[20];
    for (int index = 0; index < 20; ++index)
    {
      this.s = this.P[(int) this.s + (int) this.P[index & (int) byte.MaxValue] & (int) byte.MaxValue];
      sourceArray[index] = this.P[(int) this.P[(int) this.P[(int) this.s & (int) byte.MaxValue] & (int) byte.MaxValue] + 1 & (int) byte.MaxValue];
      byte num = this.P[index & (int) byte.MaxValue];
      this.P[index & (int) byte.MaxValue] = this.P[(int) this.s & (int) byte.MaxValue];
      this.P[(int) this.s & (int) byte.MaxValue] = num;
    }
    Array.Copy((Array) sourceArray, 0, (Array) output, outOff, sourceArray.Length);
    this.Reset();
    return sourceArray.Length;
  }

  public virtual string AlgorithmName => "VMPC-MAC";

  public virtual int GetMacSize() => 20;

  public virtual void Init(ICipherParameters parameters)
  {
    ParametersWithIV parametersWithIv = parameters is ParametersWithIV ? (ParametersWithIV) parameters : throw new ArgumentException("VMPC-MAC Init parameters must include an IV", nameof (parameters));
    KeyParameter parameters1 = (KeyParameter) parametersWithIv.Parameters;
    this.workingIV = parametersWithIv.Parameters is KeyParameter ? parametersWithIv.GetIV() : throw new ArgumentException("VMPC-MAC Init parameters must include a key", nameof (parameters));
    if (this.workingIV == null || this.workingIV.Length < 1 || this.workingIV.Length > 768 /*0x0300*/)
      throw new ArgumentException("VMPC-MAC requires 1 to 768 bytes of IV", nameof (parameters));
    this.workingKey = parameters1.GetKey();
    this.Reset();
  }

  private void initKey(byte[] keyBytes, byte[] ivBytes)
  {
    this.s = (byte) 0;
    this.P = new byte[256 /*0x0100*/];
    for (int index = 0; index < 256 /*0x0100*/; ++index)
      this.P[index] = (byte) index;
    for (int index = 0; index < 768 /*0x0300*/; ++index)
    {
      this.s = this.P[(int) this.s + (int) this.P[index & (int) byte.MaxValue] + (int) keyBytes[index % keyBytes.Length] & (int) byte.MaxValue];
      byte num = this.P[index & (int) byte.MaxValue];
      this.P[index & (int) byte.MaxValue] = this.P[(int) this.s & (int) byte.MaxValue];
      this.P[(int) this.s & (int) byte.MaxValue] = num;
    }
    for (int index = 0; index < 768 /*0x0300*/; ++index)
    {
      this.s = this.P[(int) this.s + (int) this.P[index & (int) byte.MaxValue] + (int) ivBytes[index % ivBytes.Length] & (int) byte.MaxValue];
      byte num = this.P[index & (int) byte.MaxValue];
      this.P[index & (int) byte.MaxValue] = this.P[(int) this.s & (int) byte.MaxValue];
      this.P[(int) this.s & (int) byte.MaxValue] = num;
    }
    this.n = (byte) 0;
  }

  public virtual void Reset()
  {
    this.initKey(this.workingKey, this.workingIV);
    this.g = this.x1 = this.x2 = this.x3 = this.x4 = this.n = (byte) 0;
    this.T = new byte[32 /*0x20*/];
    for (int index = 0; index < 32 /*0x20*/; ++index)
      this.T[index] = (byte) 0;
  }

  public virtual void Update(byte input)
  {
    this.s = this.P[(int) this.s + (int) this.P[(int) this.n & (int) byte.MaxValue] & (int) byte.MaxValue];
    byte num1 = (byte) ((uint) input ^ (uint) this.P[(int) this.P[(int) this.P[(int) this.s & (int) byte.MaxValue] & (int) byte.MaxValue] + 1 & (int) byte.MaxValue]);
    this.x4 = this.P[(int) this.x4 + (int) this.x3 & (int) byte.MaxValue];
    this.x3 = this.P[(int) this.x3 + (int) this.x2 & (int) byte.MaxValue];
    this.x2 = this.P[(int) this.x2 + (int) this.x1 & (int) byte.MaxValue];
    this.x1 = this.P[(int) this.x1 + (int) this.s + (int) num1 & (int) byte.MaxValue];
    this.T[(int) this.g & 31 /*0x1F*/] = (byte) ((uint) this.T[(int) this.g & 31 /*0x1F*/] ^ (uint) this.x1);
    this.T[(int) this.g + 1 & 31 /*0x1F*/] = (byte) ((uint) this.T[(int) this.g + 1 & 31 /*0x1F*/] ^ (uint) this.x2);
    this.T[(int) this.g + 2 & 31 /*0x1F*/] = (byte) ((uint) this.T[(int) this.g + 2 & 31 /*0x1F*/] ^ (uint) this.x3);
    this.T[(int) this.g + 3 & 31 /*0x1F*/] = (byte) ((uint) this.T[(int) this.g + 3 & 31 /*0x1F*/] ^ (uint) this.x4);
    this.g = (byte) ((int) this.g + 4 & 31 /*0x1F*/);
    byte num2 = this.P[(int) this.n & (int) byte.MaxValue];
    this.P[(int) this.n & (int) byte.MaxValue] = this.P[(int) this.s & (int) byte.MaxValue];
    this.P[(int) this.s & (int) byte.MaxValue] = num2;
    this.n = (byte) ((int) this.n + 1 & (int) byte.MaxValue);
  }

  public virtual void BlockUpdate(byte[] input, int inOff, int len)
  {
    if (inOff + len > input.Length)
      throw new DataLengthException("input buffer too short");
    for (int index = 0; index < len; ++index)
      this.Update(input[inOff + index]);
  }
}
