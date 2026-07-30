// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.X509.GeneralNames
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System;
using System.Text;

#nullable disable
namespace Org.BouncyCastle.Asn1.X509;

public class GeneralNames : Asn1Encodable
{
  private readonly GeneralName[] names;

  public static GeneralNames GetInstance(object obj)
  {
    switch (obj)
    {
      case null:
      case GeneralNames _:
        return (GeneralNames) obj;
      case Asn1Sequence _:
        return new GeneralNames((Asn1Sequence) obj);
      default:
        throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), nameof (obj));
    }
  }

  public static GeneralNames GetInstance(Asn1TaggedObject obj, bool explicitly)
  {
    return GeneralNames.GetInstance((object) Asn1Sequence.GetInstance(obj, explicitly));
  }

  public GeneralNames(GeneralName name)
  {
    this.names = new GeneralName[1]{ name };
  }

  public GeneralNames(GeneralName[] names) => this.names = (GeneralName[]) names.Clone();

  private GeneralNames(Asn1Sequence seq)
  {
    this.names = new GeneralName[seq.Count];
    for (int index = 0; index != seq.Count; ++index)
      this.names[index] = GeneralName.GetInstance((object) seq[index]);
  }

  public GeneralName[] GetNames() => (GeneralName[]) this.names.Clone();

  public override Asn1Object ToAsn1Object()
  {
    return (Asn1Object) new DerSequence((Asn1Encodable[]) this.names);
  }

  public override string ToString()
  {
    StringBuilder stringBuilder = new StringBuilder();
    string newLine = Platform.NewLine;
    stringBuilder.Append("GeneralNames:");
    stringBuilder.Append(newLine);
    foreach (GeneralName name in this.names)
    {
      stringBuilder.Append("    ");
      stringBuilder.Append((object) name);
      stringBuilder.Append(newLine);
    }
    return stringBuilder.ToString();
  }
}
