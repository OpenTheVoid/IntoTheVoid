// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.X509.Extension.X509ExtensionUtilities
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.X509.Extension;

public class X509ExtensionUtilities
{
  public static Asn1Object FromExtensionValue(Asn1OctetString extensionValue)
  {
    return Asn1Object.FromByteArray(extensionValue.GetOctets());
  }

  public static ICollection GetIssuerAlternativeNames(X509Certificate cert)
  {
    return X509ExtensionUtilities.GetAlternativeName(cert.GetExtensionValue(X509Extensions.IssuerAlternativeName));
  }

  public static ICollection GetSubjectAlternativeNames(X509Certificate cert)
  {
    return X509ExtensionUtilities.GetAlternativeName(cert.GetExtensionValue(X509Extensions.SubjectAlternativeName));
  }

  private static ICollection GetAlternativeName(Asn1OctetString extVal)
  {
    IList arrayList1 = Platform.CreateArrayList();
    if (extVal != null)
    {
      try
      {
        foreach (GeneralName generalName in Asn1Sequence.GetInstance((object) X509ExtensionUtilities.FromExtensionValue(extVal)))
        {
          IList arrayList2 = Platform.CreateArrayList();
          arrayList2.Add((object) generalName.TagNo);
          switch (generalName.TagNo)
          {
            case 0:
            case 3:
            case 5:
              arrayList2.Add((object) generalName.Name.ToAsn1Object());
              break;
            case 1:
            case 2:
            case 6:
              arrayList2.Add((object) ((IAsn1String) generalName.Name).GetString());
              break;
            case 4:
              arrayList2.Add((object) X509Name.GetInstance((object) generalName.Name).ToString());
              break;
            case 7:
              arrayList2.Add((object) Asn1OctetString.GetInstance((object) generalName.Name).GetOctets());
              break;
            case 8:
              arrayList2.Add((object) DerObjectIdentifier.GetInstance((object) generalName.Name).Id);
              break;
            default:
              throw new IOException("Bad tag number: " + generalName.TagNo.ToString());
          }
          arrayList1.Add((object) arrayList2);
        }
      }
      catch (Exception ex)
      {
        throw new CertificateParsingException(ex.Message);
      }
    }
    return (ICollection) arrayList1;
  }
}
