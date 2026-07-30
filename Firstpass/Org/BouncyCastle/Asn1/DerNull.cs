// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.DerNull
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class DerNull : Asn1Null
{
  public static readonly DerNull Instance = new DerNull(0);
  private byte[] zeroBytes = new byte[0];

  [Obsolete("Use static Instance object")]
  public DerNull()
  {
  }

  protected internal DerNull(int dummy)
  {
  }

  internal override void Encode(DerOutputStream derOut) => derOut.WriteEncoded(5, this.zeroBytes);

  protected override bool Asn1Equals(Asn1Object asn1Object) => asn1Object is DerNull;

  protected override int Asn1GetHashCode() => -1;
}
