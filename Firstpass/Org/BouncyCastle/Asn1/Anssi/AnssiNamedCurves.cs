// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.Anssi.AnssiNamedCurves
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.Utilities.Encoders;
using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Asn1.Anssi;

public class AnssiNamedCurves
{
  private static readonly IDictionary objIds = Platform.CreateHashtable();
  private static readonly IDictionary curves = Platform.CreateHashtable();
  private static readonly IDictionary names = Platform.CreateHashtable();

  private static ECCurve ConfigureCurve(ECCurve curve) => curve;

  private static BigInteger FromHex(string hex) => new BigInteger(1, Hex.Decode(hex));

  private static void DefineCurve(
    string name,
    DerObjectIdentifier oid,
    X9ECParametersHolder holder)
  {
    AnssiNamedCurves.objIds.Add((object) Platform.ToUpperInvariant(name), (object) oid);
    AnssiNamedCurves.names.Add((object) oid, (object) name);
    AnssiNamedCurves.curves.Add((object) oid, (object) holder);
  }

  static AnssiNamedCurves()
  {
    AnssiNamedCurves.DefineCurve("FRP256v1", AnssiObjectIdentifiers.FRP256v1, AnssiNamedCurves.Frp256v1Holder.Instance);
  }

  public static X9ECParameters GetByName(string name)
  {
    DerObjectIdentifier oid = AnssiNamedCurves.GetOid(name);
    return oid != null ? AnssiNamedCurves.GetByOid(oid) : (X9ECParameters) null;
  }

  public static X9ECParameters GetByOid(DerObjectIdentifier oid)
  {
    return ((X9ECParametersHolder) AnssiNamedCurves.curves[(object) oid])?.Parameters;
  }

  public static DerObjectIdentifier GetOid(string name)
  {
    return (DerObjectIdentifier) AnssiNamedCurves.objIds[(object) Platform.ToUpperInvariant(name)];
  }

  public static string GetName(DerObjectIdentifier oid)
  {
    return (string) AnssiNamedCurves.names[(object) oid];
  }

  public static IEnumerable Names
  {
    get => (IEnumerable) new EnumerableProxy((IEnumerable) AnssiNamedCurves.names.Values);
  }

  internal class Frp256v1Holder : X9ECParametersHolder
  {
    internal static readonly X9ECParametersHolder Instance = (X9ECParametersHolder) new AnssiNamedCurves.Frp256v1Holder();

    private Frp256v1Holder()
    {
    }

    protected override X9ECParameters CreateParameters()
    {
      BigInteger q = AnssiNamedCurves.FromHex("F1FD178C0B3AD58F10126DE8CE42435B3961ADBCABC8CA6DE8FCF353D86E9C03");
      BigInteger bigInteger1 = AnssiNamedCurves.FromHex("F1FD178C0B3AD58F10126DE8CE42435B3961ADBCABC8CA6DE8FCF353D86E9C00");
      BigInteger bigInteger2 = AnssiNamedCurves.FromHex("EE353FCA5428A9300D4ABA754A44C00FDFEC0C9AE4B1A1803075ED967B7BB73F");
      byte[] seed = (byte[]) null;
      BigInteger n = AnssiNamedCurves.FromHex("F1FD178C0B3AD58F10126DE8CE42435B53DC67E140D2BF941FFDD459C6D655E1");
      BigInteger one = BigInteger.One;
      BigInteger a = bigInteger1;
      BigInteger b = bigInteger2;
      BigInteger order = n;
      BigInteger cofactor = one;
      ECCurve ecCurve = AnssiNamedCurves.ConfigureCurve((ECCurve) new FpCurve(q, a, b, order, cofactor));
      return new X9ECParameters(ecCurve, new X9ECPoint(ecCurve, Hex.Decode("04B6B3D4C356C139EB31183D4749D423958C27D2DCAF98B70164C97A2DD98F5CFF6142E0F7C8B204911F9271F0F3ECEF8C2701C307E8E4C9E183115A1554062CFB")), n, one, seed);
    }
  }
}
