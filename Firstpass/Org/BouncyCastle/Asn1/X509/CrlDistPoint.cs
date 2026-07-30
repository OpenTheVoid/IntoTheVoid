// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.X509.CrlDistPoint
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System;
using System.Text;

#nullable disable
namespace Org.BouncyCastle.Asn1.X509;

public class CrlDistPoint : Asn1Encodable
{
  internal readonly Asn1Sequence seq;

  public static CrlDistPoint GetInstance(Asn1TaggedObject obj, bool explicitly)
  {
    return CrlDistPoint.GetInstance((object) Asn1Sequence.GetInstance(obj, explicitly));
  }

  public static CrlDistPoint GetInstance(object obj)
  {
    switch (obj)
    {
      case CrlDistPoint _:
      case null:
        return (CrlDistPoint) obj;
      case Asn1Sequence _:
        return new CrlDistPoint((Asn1Sequence) obj);
      default:
        throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), nameof (obj));
    }
  }

  private CrlDistPoint(Asn1Sequence seq) => this.seq = seq;

  public CrlDistPoint(DistributionPoint[] points)
  {
    this.seq = (Asn1Sequence) new DerSequence((Asn1Encodable[]) points);
  }

  public DistributionPoint[] GetDistributionPoints()
  {
    DistributionPoint[] distributionPoints = new DistributionPoint[this.seq.Count];
    for (int index = 0; index != this.seq.Count; ++index)
      distributionPoints[index] = DistributionPoint.GetInstance((object) this.seq[index]);
    return distributionPoints;
  }

  public override Asn1Object ToAsn1Object() => (Asn1Object) this.seq;

  public override string ToString()
  {
    StringBuilder stringBuilder = new StringBuilder();
    string newLine = Platform.NewLine;
    stringBuilder.Append("CRLDistPoint:");
    stringBuilder.Append(newLine);
    DistributionPoint[] distributionPoints = this.GetDistributionPoints();
    for (int index = 0; index != distributionPoints.Length; ++index)
    {
      stringBuilder.Append("    ");
      stringBuilder.Append((object) distributionPoints[index]);
      stringBuilder.Append(newLine);
    }
    return stringBuilder.ToString();
  }
}
