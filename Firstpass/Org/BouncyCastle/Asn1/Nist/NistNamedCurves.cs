// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.Nist.NistNamedCurves
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1.Sec;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;
using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Asn1.Nist;

public sealed class NistNamedCurves
{
  private static readonly IDictionary objIds = Platform.CreateHashtable();
  private static readonly IDictionary names = Platform.CreateHashtable();

  private NistNamedCurves()
  {
  }

  private static void DefineCurveAlias(string name, DerObjectIdentifier oid)
  {
    NistNamedCurves.objIds.Add((object) Platform.ToUpperInvariant(name), (object) oid);
    NistNamedCurves.names.Add((object) oid, (object) name);
  }

  static NistNamedCurves()
  {
    NistNamedCurves.DefineCurveAlias("B-163", SecObjectIdentifiers.SecT163r2);
    NistNamedCurves.DefineCurveAlias("B-233", SecObjectIdentifiers.SecT233r1);
    NistNamedCurves.DefineCurveAlias("B-283", SecObjectIdentifiers.SecT283r1);
    NistNamedCurves.DefineCurveAlias("B-409", SecObjectIdentifiers.SecT409r1);
    NistNamedCurves.DefineCurveAlias("B-571", SecObjectIdentifiers.SecT571r1);
    NistNamedCurves.DefineCurveAlias("K-163", SecObjectIdentifiers.SecT163k1);
    NistNamedCurves.DefineCurveAlias("K-233", SecObjectIdentifiers.SecT233k1);
    NistNamedCurves.DefineCurveAlias("K-283", SecObjectIdentifiers.SecT283k1);
    NistNamedCurves.DefineCurveAlias("K-409", SecObjectIdentifiers.SecT409k1);
    NistNamedCurves.DefineCurveAlias("K-571", SecObjectIdentifiers.SecT571k1);
    NistNamedCurves.DefineCurveAlias("P-192", SecObjectIdentifiers.SecP192r1);
    NistNamedCurves.DefineCurveAlias("P-224", SecObjectIdentifiers.SecP224r1);
    NistNamedCurves.DefineCurveAlias("P-256", SecObjectIdentifiers.SecP256r1);
    NistNamedCurves.DefineCurveAlias("P-384", SecObjectIdentifiers.SecP384r1);
    NistNamedCurves.DefineCurveAlias("P-521", SecObjectIdentifiers.SecP521r1);
  }

  public static X9ECParameters GetByName(string name)
  {
    DerObjectIdentifier oid = NistNamedCurves.GetOid(name);
    return oid != null ? NistNamedCurves.GetByOid(oid) : (X9ECParameters) null;
  }

  public static X9ECParameters GetByOid(DerObjectIdentifier oid) => SecNamedCurves.GetByOid(oid);

  public static DerObjectIdentifier GetOid(string name)
  {
    return (DerObjectIdentifier) NistNamedCurves.objIds[(object) Platform.ToUpperInvariant(name)];
  }

  public static string GetName(DerObjectIdentifier oid)
  {
    return (string) NistNamedCurves.names[(object) oid];
  }

  public static IEnumerable Names
  {
    get => (IEnumerable) new EnumerableProxy((IEnumerable) NistNamedCurves.names.Values);
  }
}
