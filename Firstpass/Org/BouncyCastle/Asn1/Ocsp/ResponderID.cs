// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.Ocsp.ResponderID
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1.X509;
using System;

#nullable disable
namespace Org.BouncyCastle.Asn1.Ocsp;

public class ResponderID : Asn1Encodable, IAsn1Choice
{
  private readonly Asn1Encodable id;

  public static ResponderID GetInstance(object obj)
  {
    switch (obj)
    {
      case null:
      case ResponderID _:
        return (ResponderID) obj;
      case DerOctetString _:
        return new ResponderID((Asn1OctetString) obj);
      case Asn1TaggedObject _:
        Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject) obj;
        return asn1TaggedObject.TagNo == 1 ? new ResponderID(X509Name.GetInstance(asn1TaggedObject, true)) : new ResponderID(Asn1OctetString.GetInstance(asn1TaggedObject, true));
      default:
        return new ResponderID(X509Name.GetInstance(obj));
    }
  }

  public ResponderID(Asn1OctetString id)
  {
    this.id = id != null ? (Asn1Encodable) id : throw new ArgumentNullException(nameof (id));
  }

  public ResponderID(X509Name id)
  {
    this.id = id != null ? (Asn1Encodable) id : throw new ArgumentNullException(nameof (id));
  }

  public static ResponderID GetInstance(Asn1TaggedObject obj, bool isExplicit)
  {
    return ResponderID.GetInstance((object) obj.GetObject());
  }

  public virtual byte[] GetKeyHash()
  {
    return this.id is Asn1OctetString ? ((Asn1OctetString) this.id).GetOctets() : (byte[]) null;
  }

  public virtual X509Name Name
  {
    get => this.id is Asn1OctetString ? (X509Name) null : X509Name.GetInstance((object) this.id);
  }

  public override Asn1Object ToAsn1Object()
  {
    return this.id is Asn1OctetString ? (Asn1Object) new DerTaggedObject(true, 2, this.id) : (Asn1Object) new DerTaggedObject(true, 1, this.id);
  }
}
