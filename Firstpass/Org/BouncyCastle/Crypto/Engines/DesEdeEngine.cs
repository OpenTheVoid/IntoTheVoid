// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Engines.DesEdeEngine
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Engines;

public class DesEdeEngine : DesEngine
{
  private int[] workingKey1;
  private int[] workingKey2;
  private int[] workingKey3;
  private bool forEncryption;

  public override void Init(bool forEncryption, ICipherParameters parameters)
  {
    byte[] sourceArray = parameters is KeyParameter ? ((KeyParameter) parameters).GetKey() : throw new ArgumentException("invalid parameter passed to DESede init - " + Platform.GetTypeName((object) parameters));
    if (sourceArray.Length != 24 && sourceArray.Length != 16 /*0x10*/)
      throw new ArgumentException("key size must be 16 or 24 bytes.");
    this.forEncryption = forEncryption;
    byte[] numArray1 = new byte[8];
    Array.Copy((Array) sourceArray, 0, (Array) numArray1, 0, numArray1.Length);
    this.workingKey1 = DesEngine.GenerateWorkingKey(forEncryption, numArray1);
    byte[] numArray2 = new byte[8];
    Array.Copy((Array) sourceArray, 8, (Array) numArray2, 0, numArray2.Length);
    this.workingKey2 = DesEngine.GenerateWorkingKey(!forEncryption, numArray2);
    if (sourceArray.Length == 24)
    {
      byte[] numArray3 = new byte[8];
      Array.Copy((Array) sourceArray, 16 /*0x10*/, (Array) numArray3, 0, numArray3.Length);
      this.workingKey3 = DesEngine.GenerateWorkingKey(forEncryption, numArray3);
    }
    else
      this.workingKey3 = this.workingKey1;
  }

  public override string AlgorithmName => "DESede";

  public override int GetBlockSize() => 8;

  public override int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff)
  {
    if (this.workingKey1 == null)
      throw new InvalidOperationException("DESede engine not initialised");
    Org.BouncyCastle.Crypto.Check.DataLength(input, inOff, 8, "input buffer too short");
    Org.BouncyCastle.Crypto.Check.OutputLength(output, outOff, 8, "output buffer too short");
    byte[] numArray = new byte[8];
    if (this.forEncryption)
    {
      DesEngine.DesFunc(this.workingKey1, input, inOff, numArray, 0);
      DesEngine.DesFunc(this.workingKey2, numArray, 0, numArray, 0);
      DesEngine.DesFunc(this.workingKey3, numArray, 0, output, outOff);
    }
    else
    {
      DesEngine.DesFunc(this.workingKey3, input, inOff, numArray, 0);
      DesEngine.DesFunc(this.workingKey2, numArray, 0, numArray, 0);
      DesEngine.DesFunc(this.workingKey1, numArray, 0, output, outOff);
    }
    return 8;
  }

  public override void Reset()
  {
  }
}
