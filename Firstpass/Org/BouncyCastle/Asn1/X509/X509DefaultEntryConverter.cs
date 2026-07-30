// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.X509.X509DefaultEntryConverter
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1.X509;

public class X509DefaultEntryConverter : X509NameEntryConverter
{
  public override Asn1Object GetConvertedValue(DerObjectIdentifier oid, string value)
  {
    if (value.Length != 0)
    {
      if (value[0] == '#')
      {
        try
        {
          return this.ConvertHexEncoded(value, 1);
        }
        catch (IOException ex)
        {
          throw new Exception("can't recode value for oid " + oid.Id);
        }
      }
    }
    if (value.Length != 0 && value[0] == '\\')
      value = value.Substring(1);
    if (oid.Equals((object) X509Name.EmailAddress) || oid.Equals((object) X509Name.DC))
      return (Asn1Object) new DerIA5String(value);
    if (oid.Equals((object) X509Name.DateOfBirth))
      return (Asn1Object) new DerGeneralizedTime(value);
    return oid.Equals((object) X509Name.C) || oid.Equals((object) X509Name.SerialNumber) || oid.Equals((object) X509Name.DnQualifier) || oid.Equals((object) X509Name.TelephoneNumber) ? (Asn1Object) new DerPrintableString(value) : (Asn1Object) new DerUtf8String(value);
  }
}
