// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Operators.SigCalculator
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Operators;

internal class SigCalculator : IStreamCalculator
{
  private readonly ISigner sig;
  private readonly Stream stream;

  internal SigCalculator(ISigner sig)
  {
    this.sig = sig;
    this.stream = (Stream) new SignerBucket(sig);
  }

  public Stream Stream => this.stream;

  public object GetResult() => (object) new SigResult(this.sig);
}
