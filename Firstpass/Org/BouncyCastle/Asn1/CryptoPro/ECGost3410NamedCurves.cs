// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.CryptoPro.ECGost3410NamedCurves
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;
using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Asn1.CryptoPro;

public sealed class ECGost3410NamedCurves
{
  internal static readonly IDictionary objIds = Platform.CreateHashtable();
  internal static readonly IDictionary parameters = Platform.CreateHashtable();
  internal static readonly IDictionary names = Platform.CreateHashtable();

  private ECGost3410NamedCurves()
  {
  }

  static ECGost3410NamedCurves()
  {
    BigInteger q1 = new BigInteger("115792089237316195423570985008687907853269984665640564039457584007913129639319");
    BigInteger n1 = new BigInteger("115792089237316195423570985008687907853073762908499243225378155805079068850323");
    BigInteger a1 = new BigInteger("115792089237316195423570985008687907853269984665640564039457584007913129639316");
    BigInteger b1 = new BigInteger("166");
    BigInteger order1 = n1;
    BigInteger one1 = BigInteger.One;
    FpCurve curve1 = new FpCurve(q1, a1, b1, order1, one1);
    ECDomainParameters domainParameters1 = new ECDomainParameters((ECCurve) curve1, curve1.CreatePoint(new BigInteger("1"), new BigInteger("64033881142927202683649881450433473985931760268884941288852745803908878638612")), n1);
    ECGost3410NamedCurves.parameters[(object) CryptoProObjectIdentifiers.GostR3410x2001CryptoProA] = (object) domainParameters1;
    BigInteger q2 = new BigInteger("115792089237316195423570985008687907853269984665640564039457584007913129639319");
    BigInteger n2 = new BigInteger("115792089237316195423570985008687907853073762908499243225378155805079068850323");
    BigInteger a2 = new BigInteger("115792089237316195423570985008687907853269984665640564039457584007913129639316");
    BigInteger b2 = new BigInteger("166");
    BigInteger order2 = n2;
    BigInteger one2 = BigInteger.One;
    FpCurve curve2 = new FpCurve(q2, a2, b2, order2, one2);
    ECDomainParameters domainParameters2 = new ECDomainParameters((ECCurve) curve2, curve2.CreatePoint(new BigInteger("1"), new BigInteger("64033881142927202683649881450433473985931760268884941288852745803908878638612")), n2);
    ECGost3410NamedCurves.parameters[(object) CryptoProObjectIdentifiers.GostR3410x2001CryptoProXchA] = (object) domainParameters2;
    BigInteger q3 = new BigInteger("57896044618658097711785492504343953926634992332820282019728792003956564823193");
    BigInteger n3 = new BigInteger("57896044618658097711785492504343953927102133160255826820068844496087732066703");
    BigInteger a3 = new BigInteger("57896044618658097711785492504343953926634992332820282019728792003956564823190");
    BigInteger b3 = new BigInteger("28091019353058090096996979000309560759124368558014865957655842872397301267595");
    BigInteger order3 = n3;
    BigInteger one3 = BigInteger.One;
    FpCurve curve3 = new FpCurve(q3, a3, b3, order3, one3);
    ECDomainParameters domainParameters3 = new ECDomainParameters((ECCurve) curve3, curve3.CreatePoint(new BigInteger("1"), new BigInteger("28792665814854611296992347458380284135028636778229113005756334730996303888124")), n3);
    ECGost3410NamedCurves.parameters[(object) CryptoProObjectIdentifiers.GostR3410x2001CryptoProB] = (object) domainParameters3;
    BigInteger q4 = new BigInteger("70390085352083305199547718019018437841079516630045180471284346843705633502619");
    BigInteger n4 = new BigInteger("70390085352083305199547718019018437840920882647164081035322601458352298396601");
    BigInteger a4 = new BigInteger("70390085352083305199547718019018437841079516630045180471284346843705633502616");
    BigInteger b4 = new BigInteger("32858");
    BigInteger order4 = n4;
    BigInteger one4 = BigInteger.One;
    FpCurve curve4 = new FpCurve(q4, a4, b4, order4, one4);
    ECDomainParameters domainParameters4 = new ECDomainParameters((ECCurve) curve4, curve4.CreatePoint(new BigInteger("0"), new BigInteger("29818893917731240733471273240314769927240550812383695689146495261604565990247")), n4);
    ECGost3410NamedCurves.parameters[(object) CryptoProObjectIdentifiers.GostR3410x2001CryptoProXchB] = (object) domainParameters4;
    BigInteger q5 = new BigInteger("70390085352083305199547718019018437841079516630045180471284346843705633502619");
    BigInteger n5 = new BigInteger("70390085352083305199547718019018437840920882647164081035322601458352298396601");
    BigInteger a5 = new BigInteger("70390085352083305199547718019018437841079516630045180471284346843705633502616");
    BigInteger b5 = new BigInteger("32858");
    BigInteger order5 = n5;
    BigInteger one5 = BigInteger.One;
    FpCurve curve5 = new FpCurve(q5, a5, b5, order5, one5);
    ECDomainParameters domainParameters5 = new ECDomainParameters((ECCurve) curve5, curve5.CreatePoint(new BigInteger("0"), new BigInteger("29818893917731240733471273240314769927240550812383695689146495261604565990247")), n5);
    ECGost3410NamedCurves.parameters[(object) CryptoProObjectIdentifiers.GostR3410x2001CryptoProC] = (object) domainParameters5;
    ECGost3410NamedCurves.objIds[(object) "GostR3410-2001-CryptoPro-A"] = (object) CryptoProObjectIdentifiers.GostR3410x2001CryptoProA;
    ECGost3410NamedCurves.objIds[(object) "GostR3410-2001-CryptoPro-B"] = (object) CryptoProObjectIdentifiers.GostR3410x2001CryptoProB;
    ECGost3410NamedCurves.objIds[(object) "GostR3410-2001-CryptoPro-C"] = (object) CryptoProObjectIdentifiers.GostR3410x2001CryptoProC;
    ECGost3410NamedCurves.objIds[(object) "GostR3410-2001-CryptoPro-XchA"] = (object) CryptoProObjectIdentifiers.GostR3410x2001CryptoProXchA;
    ECGost3410NamedCurves.objIds[(object) "GostR3410-2001-CryptoPro-XchB"] = (object) CryptoProObjectIdentifiers.GostR3410x2001CryptoProXchB;
    ECGost3410NamedCurves.names[(object) CryptoProObjectIdentifiers.GostR3410x2001CryptoProA] = (object) "GostR3410-2001-CryptoPro-A";
    ECGost3410NamedCurves.names[(object) CryptoProObjectIdentifiers.GostR3410x2001CryptoProB] = (object) "GostR3410-2001-CryptoPro-B";
    ECGost3410NamedCurves.names[(object) CryptoProObjectIdentifiers.GostR3410x2001CryptoProC] = (object) "GostR3410-2001-CryptoPro-C";
    ECGost3410NamedCurves.names[(object) CryptoProObjectIdentifiers.GostR3410x2001CryptoProXchA] = (object) "GostR3410-2001-CryptoPro-XchA";
    ECGost3410NamedCurves.names[(object) CryptoProObjectIdentifiers.GostR3410x2001CryptoProXchB] = (object) "GostR3410-2001-CryptoPro-XchB";
  }

  public static ECDomainParameters GetByOid(DerObjectIdentifier oid)
  {
    return (ECDomainParameters) ECGost3410NamedCurves.parameters[(object) oid];
  }

  public static IEnumerable Names
  {
    get => (IEnumerable) new EnumerableProxy((IEnumerable) ECGost3410NamedCurves.names.Values);
  }

  public static ECDomainParameters GetByName(string name)
  {
    DerObjectIdentifier objId = (DerObjectIdentifier) ECGost3410NamedCurves.objIds[(object) name];
    return objId != null ? (ECDomainParameters) ECGost3410NamedCurves.parameters[(object) objId] : (ECDomainParameters) null;
  }

  public static string GetName(DerObjectIdentifier oid)
  {
    return (string) ECGost3410NamedCurves.names[(object) oid];
  }

  public static DerObjectIdentifier GetOid(string name)
  {
    return (DerObjectIdentifier) ECGost3410NamedCurves.objIds[(object) name];
  }
}
