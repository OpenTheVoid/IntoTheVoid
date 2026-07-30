// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.X509.X509CrlEntry
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Utilities;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.X509.Extension;
using System;
using System.Collections;
using System.Text;

#nullable disable
namespace Org.BouncyCastle.X509;

public class X509CrlEntry : X509ExtensionBase
{
  private CrlEntry c;
  private bool isIndirect;
  private X509Name previousCertificateIssuer;
  private X509Name certificateIssuer;

  public X509CrlEntry(CrlEntry c)
  {
    this.c = c;
    this.certificateIssuer = this.loadCertificateIssuer();
  }

  public X509CrlEntry(CrlEntry c, bool isIndirect, X509Name previousCertificateIssuer)
  {
    this.c = c;
    this.isIndirect = isIndirect;
    this.previousCertificateIssuer = previousCertificateIssuer;
    this.certificateIssuer = this.loadCertificateIssuer();
  }

  private X509Name loadCertificateIssuer()
  {
    if (!this.isIndirect)
      return (X509Name) null;
    Asn1OctetString extensionValue = this.GetExtensionValue(X509Extensions.CertificateIssuer);
    if (extensionValue == null)
      return this.previousCertificateIssuer;
    try
    {
      GeneralName[] names = GeneralNames.GetInstance((object) X509ExtensionUtilities.FromExtensionValue(extensionValue)).GetNames();
      for (int index = 0; index < names.Length; ++index)
      {
        if (names[index].TagNo == 4)
          return X509Name.GetInstance((object) names[index].Name);
      }
    }
    catch (Exception ex)
    {
    }
    return (X509Name) null;
  }

  public X509Name GetCertificateIssuer() => this.certificateIssuer;

  protected override X509Extensions GetX509Extensions() => this.c.Extensions;

  public byte[] GetEncoded()
  {
    try
    {
      return this.c.GetDerEncoded();
    }
    catch (Exception ex)
    {
      throw new CrlException(ex.ToString());
    }
  }

  public BigInteger SerialNumber => this.c.UserCertificate.Value;

  public DateTime RevocationDate => this.c.RevocationDate.ToDateTime();

  public bool HasExtensions => this.c.Extensions != null;

  public override string ToString()
  {
    StringBuilder stringBuilder = new StringBuilder();
    string newLine = Platform.NewLine;
    stringBuilder.Append("        userCertificate: ").Append((object) this.SerialNumber).Append(newLine);
    stringBuilder.Append("         revocationDate: ").Append((object) this.RevocationDate).Append(newLine);
    stringBuilder.Append("      certificateIssuer: ").Append((object) this.GetCertificateIssuer()).Append(newLine);
    X509Extensions extensions = this.c.Extensions;
    if (extensions != null)
    {
      IEnumerator enumerator = extensions.ExtensionOids.GetEnumerator();
      if (enumerator.MoveNext())
      {
        stringBuilder.Append("   crlEntryExtensions:").Append(newLine);
        do
        {
          DerObjectIdentifier current = (DerObjectIdentifier) enumerator.Current;
          X509Extension x509Extension = extensions.GetExtension(current);
          if (x509Extension.Value != null)
          {
            Asn1Object asn1Object = Asn1Object.FromByteArray(x509Extension.Value.GetOctets());
            stringBuilder.Append("                       critical(").Append(x509Extension.IsCritical).Append(") ");
            try
            {
              if (current.Equals((object) X509Extensions.ReasonCode))
                stringBuilder.Append((object) new CrlReason(DerEnumerated.GetInstance((object) asn1Object)));
              else if (current.Equals((object) X509Extensions.CertificateIssuer))
              {
                stringBuilder.Append("Certificate issuer: ").Append((object) GeneralNames.GetInstance((object) (Asn1Sequence) asn1Object));
              }
              else
              {
                stringBuilder.Append(current.Id);
                stringBuilder.Append(" value = ").Append(Asn1Dump.DumpAsString((Asn1Encodable) asn1Object));
              }
              stringBuilder.Append(newLine);
            }
            catch (Exception ex)
            {
              stringBuilder.Append(current.Id);
              stringBuilder.Append(" value = ").Append("*****").Append(newLine);
            }
          }
          else
            stringBuilder.Append(newLine);
        }
        while (enumerator.MoveNext());
      }
    }
    return stringBuilder.ToString();
  }
}
