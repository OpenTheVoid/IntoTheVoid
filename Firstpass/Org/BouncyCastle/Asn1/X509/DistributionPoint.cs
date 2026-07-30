// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.X509.DistributionPoint
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System;
using System.Text;

#nullable disable
namespace Org.BouncyCastle.Asn1.X509;

public class DistributionPoint : Asn1Encodable
{
  internal readonly DistributionPointName distributionPoint;
  internal readonly ReasonFlags reasons;
  internal readonly GeneralNames cRLIssuer;

  public static DistributionPoint GetInstance(Asn1TaggedObject obj, bool explicitly)
  {
    return DistributionPoint.GetInstance((object) Asn1Sequence.GetInstance(obj, explicitly));
  }

  public static DistributionPoint GetInstance(object obj)
  {
    switch (obj)
    {
      case null:
      case DistributionPoint _:
        return (DistributionPoint) obj;
      case Asn1Sequence _:
        return new DistributionPoint((Asn1Sequence) obj);
      default:
        throw new ArgumentException("Invalid DistributionPoint: " + Platform.GetTypeName(obj));
    }
  }

  private DistributionPoint(Asn1Sequence seq)
  {
    for (int index = 0; index != seq.Count; ++index)
    {
      Asn1TaggedObject instance = Asn1TaggedObject.GetInstance((object) seq[index]);
      switch (instance.TagNo)
      {
        case 0:
          this.distributionPoint = DistributionPointName.GetInstance(instance, true);
          break;
        case 1:
          this.reasons = new ReasonFlags(DerBitString.GetInstance(instance, false));
          break;
        case 2:
          this.cRLIssuer = GeneralNames.GetInstance(instance, false);
          break;
      }
    }
  }

  public DistributionPoint(
    DistributionPointName distributionPointName,
    ReasonFlags reasons,
    GeneralNames crlIssuer)
  {
    this.distributionPoint = distributionPointName;
    this.reasons = reasons;
    this.cRLIssuer = crlIssuer;
  }

  public DistributionPointName DistributionPointName => this.distributionPoint;

  public ReasonFlags Reasons => this.reasons;

  public GeneralNames CrlIssuer => this.cRLIssuer;

  public override Asn1Object ToAsn1Object()
  {
    Asn1EncodableVector v = new Asn1EncodableVector(Array.Empty<Asn1Encodable>());
    if (this.distributionPoint != null)
      v.Add((Asn1Encodable) new DerTaggedObject(0, (Asn1Encodable) this.distributionPoint));
    if (this.reasons != null)
      v.Add((Asn1Encodable) new DerTaggedObject(false, 1, (Asn1Encodable) this.reasons));
    if (this.cRLIssuer != null)
      v.Add((Asn1Encodable) new DerTaggedObject(false, 2, (Asn1Encodable) this.cRLIssuer));
    return (Asn1Object) new DerSequence(v);
  }

  public override string ToString()
  {
    string newLine = Platform.NewLine;
    StringBuilder buf = new StringBuilder();
    buf.Append("DistributionPoint: [");
    buf.Append(newLine);
    if (this.distributionPoint != null)
      this.appendObject(buf, newLine, "distributionPoint", this.distributionPoint.ToString());
    if (this.reasons != null)
      this.appendObject(buf, newLine, "reasons", this.reasons.ToString());
    if (this.cRLIssuer != null)
      this.appendObject(buf, newLine, "cRLIssuer", this.cRLIssuer.ToString());
    buf.Append("]");
    buf.Append(newLine);
    return buf.ToString();
  }

  private void appendObject(StringBuilder buf, string sep, string name, string val)
  {
    string str = "    ";
    buf.Append(str);
    buf.Append(name);
    buf.Append(":");
    buf.Append(sep);
    buf.Append(str);
    buf.Append(str);
    buf.Append(val);
    buf.Append(sep);
  }
}
