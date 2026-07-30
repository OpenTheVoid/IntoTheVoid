// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.X9.ECNamedCurveTable
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1.Anssi;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Sec;
using Org.BouncyCastle.Asn1.TeleTrust;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;
using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Asn1.X9;

public class ECNamedCurveTable
{
  public static X9ECParameters GetByName(string name)
  {
    return (((X962NamedCurves.GetByName(name) ?? SecNamedCurves.GetByName(name)) ?? NistNamedCurves.GetByName(name)) ?? TeleTrusTNamedCurves.GetByName(name)) ?? AnssiNamedCurves.GetByName(name);
  }

  public static string GetName(DerObjectIdentifier oid)
  {
    return (((X962NamedCurves.GetName(oid) ?? SecNamedCurves.GetName(oid)) ?? NistNamedCurves.GetName(oid)) ?? TeleTrusTNamedCurves.GetName(oid)) ?? AnssiNamedCurves.GetName(oid);
  }

  public static DerObjectIdentifier GetOid(string name)
  {
    return (((X962NamedCurves.GetOid(name) ?? SecNamedCurves.GetOid(name)) ?? NistNamedCurves.GetOid(name)) ?? TeleTrusTNamedCurves.GetOid(name)) ?? AnssiNamedCurves.GetOid(name);
  }

  public static X9ECParameters GetByOid(DerObjectIdentifier oid)
  {
    return ((X962NamedCurves.GetByOid(oid) ?? SecNamedCurves.GetByOid(oid)) ?? TeleTrusTNamedCurves.GetByOid(oid)) ?? AnssiNamedCurves.GetByOid(oid);
  }

  public static IEnumerable Names
  {
    get
    {
      IList arrayList = Platform.CreateArrayList();
      CollectionUtilities.AddRange(arrayList, X962NamedCurves.Names);
      CollectionUtilities.AddRange(arrayList, SecNamedCurves.Names);
      CollectionUtilities.AddRange(arrayList, NistNamedCurves.Names);
      CollectionUtilities.AddRange(arrayList, TeleTrusTNamedCurves.Names);
      CollectionUtilities.AddRange(arrayList, AnssiNamedCurves.Names);
      return (IEnumerable) arrayList;
    }
  }
}
