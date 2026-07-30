// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.X509.CrlNumber
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Math;

#nullable disable
namespace Org.BouncyCastle.Asn1.X509;

public class CrlNumber(BigInteger number) : DerInteger(number)
{
  public BigInteger Number => this.PositiveValue;

  public override string ToString() => "CRLNumber: " + this.Number?.ToString();
}
