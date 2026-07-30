// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.ParametersWithIV
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class ParametersWithIV : ICipherParameters
{
  private readonly ICipherParameters parameters;
  private readonly byte[] iv;

  public ParametersWithIV(ICipherParameters parameters, byte[] iv)
    : this(parameters, iv, 0, iv.Length)
  {
  }

  public ParametersWithIV(ICipherParameters parameters, byte[] iv, int ivOff, int ivLen)
  {
    if (iv == null)
      throw new ArgumentNullException(nameof (iv));
    this.parameters = parameters;
    this.iv = new byte[ivLen];
    Array.Copy((Array) iv, ivOff, (Array) this.iv, 0, ivLen);
  }

  public byte[] GetIV() => (byte[]) this.iv.Clone();

  public ICipherParameters Parameters => this.parameters;
}
