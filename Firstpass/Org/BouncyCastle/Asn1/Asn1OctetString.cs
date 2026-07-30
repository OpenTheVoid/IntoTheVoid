// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.Asn1OctetString
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Encoders;
using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public abstract class Asn1OctetString : Asn1Object, Asn1OctetStringParser, IAsn1Convertible
{
  internal byte[] str;

  public static Asn1OctetString GetInstance(Asn1TaggedObject obj, bool isExplicit)
  {
    Asn1Object asn1Object = obj.GetObject();
    return isExplicit || asn1Object is Asn1OctetString ? Asn1OctetString.GetInstance((object) asn1Object) : (Asn1OctetString) BerOctetString.FromSequence(Asn1Sequence.GetInstance((object) asn1Object));
  }

  public static Asn1OctetString GetInstance(object obj)
  {
    switch (obj)
    {
      case null:
      case Asn1OctetString _:
        return (Asn1OctetString) obj;
      case Asn1TaggedObject _:
        return Asn1OctetString.GetInstance((object) ((Asn1TaggedObject) obj).GetObject());
      default:
        throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj));
    }
  }

  internal Asn1OctetString(byte[] str)
  {
    this.str = str != null ? str : throw new ArgumentNullException(nameof (str));
  }

  internal Asn1OctetString(Asn1Encodable obj)
  {
    try
    {
      this.str = obj.GetEncoded("DER");
    }
    catch (IOException ex)
    {
      throw new ArgumentException("Error processing object : " + ex.ToString());
    }
  }

  public Stream GetOctetStream() => (Stream) new MemoryStream(this.str, false);

  public Asn1OctetStringParser Parser => (Asn1OctetStringParser) this;

  public virtual byte[] GetOctets() => this.str;

  protected override int Asn1GetHashCode() => Arrays.GetHashCode(this.GetOctets());

  protected override bool Asn1Equals(Asn1Object asn1Object)
  {
    return asn1Object is DerOctetString derOctetString && Arrays.AreEqual(this.GetOctets(), derOctetString.GetOctets());
  }

  public override string ToString() => "#" + Hex.ToHexString(this.str);
}
