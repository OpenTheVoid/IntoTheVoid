// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.ElGamalParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Math;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class ElGamalParameters : ICipherParameters
{
  private readonly BigInteger p;
  private readonly BigInteger g;
  private readonly int l;

  public ElGamalParameters(BigInteger p, BigInteger g)
    : this(p, g, 0)
  {
  }

  public ElGamalParameters(BigInteger p, BigInteger g, int l)
  {
    if (p == null)
      throw new ArgumentNullException(nameof (p));
    if (g == null)
      throw new ArgumentNullException(nameof (g));
    this.p = p;
    this.g = g;
    this.l = l;
  }

  public BigInteger P => this.p;

  public BigInteger G => this.g;

  public int L => this.l;

  public override bool Equals(object obj)
  {
    if (obj == this)
      return true;
    return obj is ElGamalParameters other && this.Equals(other);
  }

  protected bool Equals(ElGamalParameters other)
  {
    return this.p.Equals((object) other.p) && this.g.Equals((object) other.g) && this.l == other.l;
  }

  public override int GetHashCode() => this.p.GetHashCode() ^ this.g.GetHashCode() ^ this.l;
}
