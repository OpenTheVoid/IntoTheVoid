// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.X509.X509NameEntryConverter
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities.Encoders;

#nullable disable
namespace Org.BouncyCastle.Asn1.X509;

public abstract class X509NameEntryConverter
{
  protected Asn1Object ConvertHexEncoded(string hexString, int offset)
  {
    return Asn1Object.FromByteArray(Hex.Decode(hexString.Substring(offset)));
  }

  protected bool CanBePrintable(string str) => DerPrintableString.IsPrintableString(str);

  public abstract Asn1Object GetConvertedValue(DerObjectIdentifier oid, string value);
}
