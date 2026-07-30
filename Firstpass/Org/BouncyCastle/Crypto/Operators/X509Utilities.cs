// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Operators.X509Utilities
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.CryptoPro;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Oiw;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.TeleTrust;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;
using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Crypto.Operators;

internal class X509Utilities
{
  private static readonly Asn1Null derNull = (Asn1Null) DerNull.Instance;
  private static readonly IDictionary algorithms = Platform.CreateHashtable();
  private static readonly IDictionary exParams = Platform.CreateHashtable();
  private static readonly ISet noParams = (ISet) new HashSet();

  static X509Utilities()
  {
    X509Utilities.algorithms.Add((object) "MD2WITHRSAENCRYPTION", (object) PkcsObjectIdentifiers.MD2WithRsaEncryption);
    X509Utilities.algorithms.Add((object) "MD2WITHRSA", (object) PkcsObjectIdentifiers.MD2WithRsaEncryption);
    X509Utilities.algorithms.Add((object) "MD5WITHRSAENCRYPTION", (object) PkcsObjectIdentifiers.MD5WithRsaEncryption);
    X509Utilities.algorithms.Add((object) "MD5WITHRSA", (object) PkcsObjectIdentifiers.MD5WithRsaEncryption);
    X509Utilities.algorithms.Add((object) "SHA1WITHRSAENCRYPTION", (object) PkcsObjectIdentifiers.Sha1WithRsaEncryption);
    X509Utilities.algorithms.Add((object) "SHA1WITHRSA", (object) PkcsObjectIdentifiers.Sha1WithRsaEncryption);
    X509Utilities.algorithms.Add((object) "SHA224WITHRSAENCRYPTION", (object) PkcsObjectIdentifiers.Sha224WithRsaEncryption);
    X509Utilities.algorithms.Add((object) "SHA224WITHRSA", (object) PkcsObjectIdentifiers.Sha224WithRsaEncryption);
    X509Utilities.algorithms.Add((object) "SHA256WITHRSAENCRYPTION", (object) PkcsObjectIdentifiers.Sha256WithRsaEncryption);
    X509Utilities.algorithms.Add((object) "SHA256WITHRSA", (object) PkcsObjectIdentifiers.Sha256WithRsaEncryption);
    X509Utilities.algorithms.Add((object) "SHA384WITHRSAENCRYPTION", (object) PkcsObjectIdentifiers.Sha384WithRsaEncryption);
    X509Utilities.algorithms.Add((object) "SHA384WITHRSA", (object) PkcsObjectIdentifiers.Sha384WithRsaEncryption);
    X509Utilities.algorithms.Add((object) "SHA512WITHRSAENCRYPTION", (object) PkcsObjectIdentifiers.Sha512WithRsaEncryption);
    X509Utilities.algorithms.Add((object) "SHA512WITHRSA", (object) PkcsObjectIdentifiers.Sha512WithRsaEncryption);
    X509Utilities.algorithms.Add((object) "SHA1WITHRSAANDMGF1", (object) PkcsObjectIdentifiers.IdRsassaPss);
    X509Utilities.algorithms.Add((object) "SHA224WITHRSAANDMGF1", (object) PkcsObjectIdentifiers.IdRsassaPss);
    X509Utilities.algorithms.Add((object) "SHA256WITHRSAANDMGF1", (object) PkcsObjectIdentifiers.IdRsassaPss);
    X509Utilities.algorithms.Add((object) "SHA384WITHRSAANDMGF1", (object) PkcsObjectIdentifiers.IdRsassaPss);
    X509Utilities.algorithms.Add((object) "SHA512WITHRSAANDMGF1", (object) PkcsObjectIdentifiers.IdRsassaPss);
    X509Utilities.algorithms.Add((object) "RIPEMD160WITHRSAENCRYPTION", (object) TeleTrusTObjectIdentifiers.RsaSignatureWithRipeMD160);
    X509Utilities.algorithms.Add((object) "RIPEMD160WITHRSA", (object) TeleTrusTObjectIdentifiers.RsaSignatureWithRipeMD160);
    X509Utilities.algorithms.Add((object) "RIPEMD128WITHRSAENCRYPTION", (object) TeleTrusTObjectIdentifiers.RsaSignatureWithRipeMD128);
    X509Utilities.algorithms.Add((object) "RIPEMD128WITHRSA", (object) TeleTrusTObjectIdentifiers.RsaSignatureWithRipeMD128);
    X509Utilities.algorithms.Add((object) "RIPEMD256WITHRSAENCRYPTION", (object) TeleTrusTObjectIdentifiers.RsaSignatureWithRipeMD256);
    X509Utilities.algorithms.Add((object) "RIPEMD256WITHRSA", (object) TeleTrusTObjectIdentifiers.RsaSignatureWithRipeMD256);
    X509Utilities.algorithms.Add((object) "SHA1WITHDSA", (object) X9ObjectIdentifiers.IdDsaWithSha1);
    X509Utilities.algorithms.Add((object) "DSAWITHSHA1", (object) X9ObjectIdentifiers.IdDsaWithSha1);
    X509Utilities.algorithms.Add((object) "SHA224WITHDSA", (object) NistObjectIdentifiers.DsaWithSha224);
    X509Utilities.algorithms.Add((object) "SHA256WITHDSA", (object) NistObjectIdentifiers.DsaWithSha256);
    X509Utilities.algorithms.Add((object) "SHA384WITHDSA", (object) NistObjectIdentifiers.DsaWithSha384);
    X509Utilities.algorithms.Add((object) "SHA512WITHDSA", (object) NistObjectIdentifiers.DsaWithSha512);
    X509Utilities.algorithms.Add((object) "SHA1WITHECDSA", (object) X9ObjectIdentifiers.ECDsaWithSha1);
    X509Utilities.algorithms.Add((object) "ECDSAWITHSHA1", (object) X9ObjectIdentifiers.ECDsaWithSha1);
    X509Utilities.algorithms.Add((object) "SHA224WITHECDSA", (object) X9ObjectIdentifiers.ECDsaWithSha224);
    X509Utilities.algorithms.Add((object) "SHA256WITHECDSA", (object) X9ObjectIdentifiers.ECDsaWithSha256);
    X509Utilities.algorithms.Add((object) "SHA384WITHECDSA", (object) X9ObjectIdentifiers.ECDsaWithSha384);
    X509Utilities.algorithms.Add((object) "SHA512WITHECDSA", (object) X9ObjectIdentifiers.ECDsaWithSha512);
    X509Utilities.algorithms.Add((object) "GOST3411WITHGOST3410", (object) CryptoProObjectIdentifiers.GostR3411x94WithGostR3410x94);
    X509Utilities.algorithms.Add((object) "GOST3411WITHGOST3410-94", (object) CryptoProObjectIdentifiers.GostR3411x94WithGostR3410x94);
    X509Utilities.algorithms.Add((object) "GOST3411WITHECGOST3410", (object) CryptoProObjectIdentifiers.GostR3411x94WithGostR3410x2001);
    X509Utilities.algorithms.Add((object) "GOST3411WITHECGOST3410-2001", (object) CryptoProObjectIdentifiers.GostR3411x94WithGostR3410x2001);
    X509Utilities.algorithms.Add((object) "GOST3411WITHGOST3410-2001", (object) CryptoProObjectIdentifiers.GostR3411x94WithGostR3410x2001);
    X509Utilities.noParams.Add((object) X9ObjectIdentifiers.ECDsaWithSha1);
    X509Utilities.noParams.Add((object) X9ObjectIdentifiers.ECDsaWithSha224);
    X509Utilities.noParams.Add((object) X9ObjectIdentifiers.ECDsaWithSha256);
    X509Utilities.noParams.Add((object) X9ObjectIdentifiers.ECDsaWithSha384);
    X509Utilities.noParams.Add((object) X9ObjectIdentifiers.ECDsaWithSha512);
    X509Utilities.noParams.Add((object) X9ObjectIdentifiers.IdDsaWithSha1);
    X509Utilities.noParams.Add((object) NistObjectIdentifiers.DsaWithSha224);
    X509Utilities.noParams.Add((object) NistObjectIdentifiers.DsaWithSha256);
    X509Utilities.noParams.Add((object) NistObjectIdentifiers.DsaWithSha384);
    X509Utilities.noParams.Add((object) NistObjectIdentifiers.DsaWithSha512);
    X509Utilities.noParams.Add((object) CryptoProObjectIdentifiers.GostR3411x94WithGostR3410x94);
    X509Utilities.noParams.Add((object) CryptoProObjectIdentifiers.GostR3411x94WithGostR3410x2001);
    AlgorithmIdentifier hashAlgId1 = new AlgorithmIdentifier(OiwObjectIdentifiers.IdSha1, (Asn1Encodable) DerNull.Instance);
    X509Utilities.exParams.Add((object) "SHA1WITHRSAANDMGF1", (object) X509Utilities.CreatePssParams(hashAlgId1, 20));
    AlgorithmIdentifier hashAlgId2 = new AlgorithmIdentifier(NistObjectIdentifiers.IdSha224, (Asn1Encodable) DerNull.Instance);
    X509Utilities.exParams.Add((object) "SHA224WITHRSAANDMGF1", (object) X509Utilities.CreatePssParams(hashAlgId2, 28));
    AlgorithmIdentifier hashAlgId3 = new AlgorithmIdentifier(NistObjectIdentifiers.IdSha256, (Asn1Encodable) DerNull.Instance);
    X509Utilities.exParams.Add((object) "SHA256WITHRSAANDMGF1", (object) X509Utilities.CreatePssParams(hashAlgId3, 32 /*0x20*/));
    AlgorithmIdentifier hashAlgId4 = new AlgorithmIdentifier(NistObjectIdentifiers.IdSha384, (Asn1Encodable) DerNull.Instance);
    X509Utilities.exParams.Add((object) "SHA384WITHRSAANDMGF1", (object) X509Utilities.CreatePssParams(hashAlgId4, 48 /*0x30*/));
    AlgorithmIdentifier hashAlgId5 = new AlgorithmIdentifier(NistObjectIdentifiers.IdSha512, (Asn1Encodable) DerNull.Instance);
    X509Utilities.exParams.Add((object) "SHA512WITHRSAANDMGF1", (object) X509Utilities.CreatePssParams(hashAlgId5, 64 /*0x40*/));
  }

  private static string GetDigestAlgName(DerObjectIdentifier digestAlgOID)
  {
    if (PkcsObjectIdentifiers.MD5.Equals((object) digestAlgOID))
      return "MD5";
    if (OiwObjectIdentifiers.IdSha1.Equals((object) digestAlgOID))
      return "SHA1";
    if (NistObjectIdentifiers.IdSha224.Equals((object) digestAlgOID))
      return "SHA224";
    if (NistObjectIdentifiers.IdSha256.Equals((object) digestAlgOID))
      return "SHA256";
    if (NistObjectIdentifiers.IdSha384.Equals((object) digestAlgOID))
      return "SHA384";
    if (NistObjectIdentifiers.IdSha512.Equals((object) digestAlgOID))
      return "SHA512";
    if (TeleTrusTObjectIdentifiers.RipeMD128.Equals((object) digestAlgOID))
      return "RIPEMD128";
    if (TeleTrusTObjectIdentifiers.RipeMD160.Equals((object) digestAlgOID))
      return "RIPEMD160";
    if (TeleTrusTObjectIdentifiers.RipeMD256.Equals((object) digestAlgOID))
      return "RIPEMD256";
    return CryptoProObjectIdentifiers.GostR3411.Equals((object) digestAlgOID) ? "GOST3411" : digestAlgOID.Id;
  }

  internal static string GetSignatureName(AlgorithmIdentifier sigAlgId)
  {
    Asn1Encodable parameters = sigAlgId.Parameters;
    if (parameters != null && !X509Utilities.derNull.Equals((object) parameters))
    {
      if (sigAlgId.Algorithm.Equals((object) PkcsObjectIdentifiers.IdRsassaPss))
        return X509Utilities.GetDigestAlgName(RsassaPssParameters.GetInstance((object) parameters).HashAlgorithm.Algorithm) + "withRSAandMGF1";
      if (sigAlgId.Algorithm.Equals((object) X9ObjectIdentifiers.ECDsaWithSha2))
        return X509Utilities.GetDigestAlgName((DerObjectIdentifier) Asn1Sequence.GetInstance((object) parameters)[0]) + "withECDSA";
    }
    return sigAlgId.Algorithm.Id;
  }

  private static RsassaPssParameters CreatePssParams(AlgorithmIdentifier hashAlgId, int saltSize)
  {
    return new RsassaPssParameters(hashAlgId, new AlgorithmIdentifier(PkcsObjectIdentifiers.IdMgf1, (Asn1Encodable) hashAlgId), new DerInteger(saltSize), new DerInteger(1));
  }

  internal static DerObjectIdentifier GetAlgorithmOid(string algorithmName)
  {
    algorithmName = Platform.ToUpperInvariant(algorithmName);
    return X509Utilities.algorithms.Contains((object) algorithmName) ? (DerObjectIdentifier) X509Utilities.algorithms[(object) algorithmName] : new DerObjectIdentifier(algorithmName);
  }

  internal static AlgorithmIdentifier GetSigAlgID(DerObjectIdentifier sigOid, string algorithmName)
  {
    if (X509Utilities.noParams.Contains((object) sigOid))
      return new AlgorithmIdentifier(sigOid);
    algorithmName = Platform.ToUpperInvariant(algorithmName);
    return X509Utilities.exParams.Contains((object) algorithmName) ? new AlgorithmIdentifier(sigOid, (Asn1Encodable) X509Utilities.exParams[(object) algorithmName]) : new AlgorithmIdentifier(sigOid, (Asn1Encodable) DerNull.Instance);
  }

  internal static IEnumerable GetAlgNames()
  {
    return (IEnumerable) new EnumerableProxy((IEnumerable) X509Utilities.algorithms.Keys);
  }
}
