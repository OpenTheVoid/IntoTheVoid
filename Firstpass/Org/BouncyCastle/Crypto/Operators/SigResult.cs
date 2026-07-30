// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Operators.SigResult
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Operators;

internal class SigResult : IBlockResult
{
  private readonly ISigner sig;

  internal SigResult(ISigner sig) => this.sig = sig;

  public byte[] Collect() => this.sig.GenerateSignature();

  public int Collect(byte[] destination, int offset)
  {
    byte[] sourceArray = this.Collect();
    Array.Copy((Array) sourceArray, 0, (Array) destination, offset, sourceArray.Length);
    return sourceArray.Length;
  }
}
