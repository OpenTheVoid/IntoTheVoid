// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.X509.DistributionPointName
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System;
using System.Text;

#nullable disable
namespace Org.BouncyCastle.Asn1.X509;

public class DistributionPointName : Asn1Encodable, IAsn1Choice
{
  internal readonly Asn1Encodable name;
  internal readonly int type;
  public const int FullName = 0;
  public const int NameRelativeToCrlIssuer = 1;

  public static DistributionPointName GetInstance(Asn1TaggedObject obj, bool explicitly)
  {
    return DistributionPointName.GetInstance((object) Asn1TaggedObject.GetInstance(obj, true));
  }

  public static DistributionPointName GetInstance(object obj)
  {
    switch (obj)
    {
      case null:
      case DistributionPointName _:
        return (DistributionPointName) obj;
      case Asn1TaggedObject _:
        return new DistributionPointName((Asn1TaggedObject) obj);
      default:
        throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), nameof (obj));
    }
  }

  public DistributionPointName(int type, Asn1Encodable name)
  {
    this.type = type;
    this.name = name;
  }

  public DistributionPointName(GeneralNames name)
    : this(0, (Asn1Encodable) name)
  {
  }

  public int PointType => this.type;

  public Asn1Encodable Name => this.name;

  public DistributionPointName(Asn1TaggedObject obj)
  {
    this.type = obj.TagNo;
    if (this.type == 0)
      this.name = (Asn1Encodable) GeneralNames.GetInstance(obj, false);
    else
      this.name = (Asn1Encodable) Asn1Set.GetInstance(obj, false);
  }

  public override Asn1Object ToAsn1Object()
  {
    return (Asn1Object) new DerTaggedObject(false, this.type, this.name);
  }

  public override string ToString()
  {
    string newLine = Platform.NewLine;
    StringBuilder buf = new StringBuilder();
    buf.Append("DistributionPointName: [");
    buf.Append(newLine);
    if (this.type == 0)
      this.appendObject(buf, newLine, "fullName", this.name.ToString());
    else
      this.appendObject(buf, newLine, "nameRelativeToCRLIssuer", this.name.ToString());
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
