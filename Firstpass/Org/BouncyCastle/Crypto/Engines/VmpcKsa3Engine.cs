// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Engines.VmpcKsa3Engine
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Engines;

public class VmpcKsa3Engine : VmpcEngine
{
  public override string AlgorithmName => "VMPC-KSA3";

  protected override void InitKey(byte[] keyBytes, byte[] ivBytes)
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
    for (int index = 0; index < 768 /*0x0300*/; ++index)
    {
      this.s = this.P[(int) this.s + (int) this.P[index & (int) byte.MaxValue] + (int) keyBytes[index % keyBytes.Length] & (int) byte.MaxValue];
      byte num = this.P[index & (int) byte.MaxValue];
      this.P[index & (int) byte.MaxValue] = this.P[(int) this.s & (int) byte.MaxValue];
      this.P[(int) this.s & (int) byte.MaxValue] = num;
    }
    this.n = (byte) 0;
  }
}
