// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.Asn1Encodable
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public abstract class Asn1Encodable : IAsn1Convertible
{
  public const string Der = "DER";
  public const string Ber = "BER";

  public byte[] GetEncoded()
  {
    MemoryStream os = new MemoryStream();
    new Asn1OutputStream((Stream) os).WriteObject(this);
    return os.ToArray();
  }

  public byte[] GetEncoded(string encoding)
  {
    if (!encoding.Equals("DER"))
      return this.GetEncoded();
    MemoryStream os = new MemoryStream();
    new DerOutputStream((Stream) os).WriteObject(this);
    return os.ToArray();
  }

  public byte[] GetDerEncoded()
  {
    try
    {
      return this.GetEncoded("DER");
    }
    catch (IOException ex)
    {
      return (byte[]) null;
    }
  }

  public sealed override int GetHashCode() => this.ToAsn1Object().CallAsn1GetHashCode();

  public sealed override bool Equals(object obj)
  {
    if (obj == this)
      return true;
    if (!(obj is IAsn1Convertible asn1Convertible))
      return false;
    Asn1Object asn1Object1 = this.ToAsn1Object();
    Asn1Object asn1Object2 = asn1Convertible.ToAsn1Object();
    return asn1Object1 == asn1Object2 || asn1Object1.CallAsn1Equals(asn1Object2);
  }

  public abstract Asn1Object ToAsn1Object();
}
