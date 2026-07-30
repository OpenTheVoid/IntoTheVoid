// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.X509.BasicConstraints
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;
using System;

#nullable disable
namespace Org.BouncyCastle.Asn1.X509;

public class BasicConstraints : Asn1Encodable
{
  private readonly DerBoolean cA;
  private readonly DerInteger pathLenConstraint;

  public static BasicConstraints GetInstance(Asn1TaggedObject obj, bool explicitly)
  {
    return BasicConstraints.GetInstance((object) Asn1Sequence.GetInstance(obj, explicitly));
  }

  public static BasicConstraints GetInstance(object obj)
  {
    switch (obj)
    {
      case null:
      case BasicConstraints _:
        return (BasicConstraints) obj;
      case Asn1Sequence _:
        return new BasicConstraints((Asn1Sequence) obj);
      case X509Extension _:
        return BasicConstraints.GetInstance((object) X509Extension.ConvertValueToObject((X509Extension) obj));
      default:
        throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), nameof (obj));
    }
  }

  private BasicConstraints(Asn1Sequence seq)
  {
    if (seq.Count <= 0)
      return;
    if (seq[0] is DerBoolean)
      this.cA = DerBoolean.GetInstance((object) seq[0]);
    else
      this.pathLenConstraint = DerInteger.GetInstance((object) seq[0]);
    if (seq.Count <= 1)
      return;
    if (this.cA == null)
      throw new ArgumentException("wrong sequence in constructor", nameof (seq));
    this.pathLenConstraint = DerInteger.GetInstance((object) seq[1]);
  }

  public BasicConstraints(bool cA)
  {
    if (!cA)
      return;
    this.cA = DerBoolean.True;
  }

  public BasicConstraints(int pathLenConstraint)
  {
    this.cA = DerBoolean.True;
    this.pathLenConstraint = new DerInteger(pathLenConstraint);
  }

  public bool IsCA() => this.cA != null && this.cA.IsTrue;

  public BigInteger PathLenConstraint
  {
    get => this.pathLenConstraint != null ? this.pathLenConstraint.Value : (BigInteger) null;
  }

  public override Asn1Object ToAsn1Object()
  {
    Asn1EncodableVector v = new Asn1EncodableVector(Array.Empty<Asn1Encodable>());
    if (this.cA != null)
      v.Add((Asn1Encodable) this.cA);
    if (this.pathLenConstraint != null)
      v.Add((Asn1Encodable) this.pathLenConstraint);
    return (Asn1Object) new DerSequence(v);
  }

  public override string ToString()
  {
    return this.pathLenConstraint == null ? $"BasicConstraints: isCa({this.IsCA().ToString()})" : $"BasicConstraints: isCa({this.IsCA().ToString()}), pathLenConstraint = {this.pathLenConstraint.Value?.ToString()}";
  }
}
