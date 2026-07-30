// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Engines.VmpcEngine
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Parameters;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Engines;

public class VmpcEngine : IStreamCipher
{
  protected byte n;
  protected byte[] P;
  protected byte s;
  protected byte[] workingIV;
  protected byte[] workingKey;

  public virtual string AlgorithmName => "VMPC";

  public virtual void Init(bool forEncryption, ICipherParameters parameters)
  {
    ParametersWithIV parametersWithIv = parameters is ParametersWithIV ? (ParametersWithIV) parameters : throw new ArgumentException("VMPC Init parameters must include an IV");
    KeyParameter keyParameter = parametersWithIv.Parameters is KeyParameter ? (KeyParameter) parametersWithIv.Parameters : throw new ArgumentException("VMPC Init parameters must include a key");
    this.workingIV = parametersWithIv.GetIV();
    if (this.workingIV == null || this.workingIV.Length < 1 || this.workingIV.Length > 768 /*0x0300*/)
      throw new ArgumentException("VMPC requires 1 to 768 bytes of IV");
    this.workingKey = keyParameter.GetKey();
    this.InitKey(this.workingKey, this.workingIV);
  }

  protected virtual void InitKey(byte[] keyBytes, byte[] ivBytes)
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

  public virtual void ProcessBytes(byte[] input, int inOff, int len, byte[] output, int outOff)
  {
    Org.BouncyCastle.Crypto.Check.DataLength(input, inOff, len, "input buffer too short");
    Org.BouncyCastle.Crypto.Check.OutputLength(output, outOff, len, "output buffer too short");
    for (int index = 0; index < len; ++index)
    {
      this.s = this.P[(int) this.s + (int) this.P[(int) this.n & (int) byte.MaxValue] & (int) byte.MaxValue];
      byte num1 = this.P[(int) this.P[(int) this.P[(int) this.s & (int) byte.MaxValue] & (int) byte.MaxValue] + 1 & (int) byte.MaxValue];
      byte num2 = this.P[(int) this.n & (int) byte.MaxValue];
      this.P[(int) this.n & (int) byte.MaxValue] = this.P[(int) this.s & (int) byte.MaxValue];
      this.P[(int) this.s & (int) byte.MaxValue] = num2;
      this.n = (byte) ((int) this.n + 1 & (int) byte.MaxValue);
      output[index + outOff] = (byte) ((uint) input[index + inOff] ^ (uint) num1);
    }
  }

  public virtual void Reset() => this.InitKey(this.workingKey, this.workingIV);

  public virtual byte ReturnByte(byte input)
  {
    this.s = this.P[(int) this.s + (int) this.P[(int) this.n & (int) byte.MaxValue] & (int) byte.MaxValue];
    byte num1 = this.P[(int) this.P[(int) this.P[(int) this.s & (int) byte.MaxValue] & (int) byte.MaxValue] + 1 & (int) byte.MaxValue];
    byte num2 = this.P[(int) this.n & (int) byte.MaxValue];
    this.P[(int) this.n & (int) byte.MaxValue] = this.P[(int) this.s & (int) byte.MaxValue];
    this.P[(int) this.s & (int) byte.MaxValue] = num2;
    this.n = (byte) ((int) this.n + 1 & (int) byte.MaxValue);
    return (byte) ((uint) input ^ (uint) num1);
  }
}
