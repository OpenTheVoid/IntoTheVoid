// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.DHValidationParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class DHValidationParameters
{
  private readonly byte[] seed;
  private readonly int counter;

  public DHValidationParameters(byte[] seed, int counter)
  {
    this.seed = seed != null ? (byte[]) seed.Clone() : throw new ArgumentNullException(nameof (seed));
    this.counter = counter;
  }

  public byte[] GetSeed() => (byte[]) this.seed.Clone();

  public int Counter => this.counter;

  public override bool Equals(object obj)
  {
    if (obj == this)
      return true;
    return obj is DHValidationParameters other && this.Equals(other);
  }

  protected bool Equals(DHValidationParameters other)
  {
    return this.counter == other.counter && Arrays.AreEqual(this.seed, other.seed);
  }

  public override int GetHashCode() => this.counter.GetHashCode() ^ Arrays.GetHashCode(this.seed);
}
