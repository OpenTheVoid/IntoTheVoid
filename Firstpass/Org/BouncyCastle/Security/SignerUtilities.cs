// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Security.SignerUtilities
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.CryptoPro;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.TeleTrust;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Signers;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Security;

public sealed class SignerUtilities
{
  internal static readonly IDictionary algorithms = Platform.CreateHashtable();
  internal static readonly IDictionary oids = Platform.CreateHashtable();

  private SignerUtilities()
  {
  }

  static SignerUtilities()
  {
    SignerUtilities.algorithms[(object) "MD2WITHRSA"] = (object) "MD2withRSA";
    SignerUtilities.algorithms[(object) "MD2WITHRSAENCRYPTION"] = (object) "MD2withRSA";
    SignerUtilities.algorithms[(object) PkcsObjectIdentifiers.MD2WithRsaEncryption.Id] = (object) "MD2withRSA";
    SignerUtilities.algorithms[(object) "MD4WITHRSA"] = (object) "MD4withRSA";
    SignerUtilities.algorithms[(object) "MD4WITHRSAENCRYPTION"] = (object) "MD4withRSA";
    SignerUtilities.algorithms[(object) PkcsObjectIdentifiers.MD4WithRsaEncryption.Id] = (object) "MD4withRSA";
    SignerUtilities.algorithms[(object) "MD5WITHRSA"] = (object) "MD5withRSA";
    SignerUtilities.algorithms[(object) "MD5WITHRSAENCRYPTION"] = (object) "MD5withRSA";
    SignerUtilities.algorithms[(object) PkcsObjectIdentifiers.MD5WithRsaEncryption.Id] = (object) "MD5withRSA";
    SignerUtilities.algorithms[(object) "SHA1WITHRSA"] = (object) "SHA-1withRSA";
    SignerUtilities.algorithms[(object) "SHA1WITHRSAENCRYPTION"] = (object) "SHA-1withRSA";
    SignerUtilities.algorithms[(object) PkcsObjectIdentifiers.Sha1WithRsaEncryption.Id] = (object) "SHA-1withRSA";
    SignerUtilities.algorithms[(object) "SHA-1WITHRSA"] = (object) "SHA-1withRSA";
    SignerUtilities.algorithms[(object) "SHA224WITHRSA"] = (object) "SHA-224withRSA";
    SignerUtilities.algorithms[(object) "SHA224WITHRSAENCRYPTION"] = (object) "SHA-224withRSA";
    SignerUtilities.algorithms[(object) PkcsObjectIdentifiers.Sha224WithRsaEncryption.Id] = (object) "SHA-224withRSA";
    SignerUtilities.algorithms[(object) "SHA-224WITHRSA"] = (object) "SHA-224withRSA";
    SignerUtilities.algorithms[(object) "SHA256WITHRSA"] = (object) "SHA-256withRSA";
    SignerUtilities.algorithms[(object) "SHA256WITHRSAENCRYPTION"] = (object) "SHA-256withRSA";
    SignerUtilities.algorithms[(object) PkcsObjectIdentifiers.Sha256WithRsaEncryption.Id] = (object) "SHA-256withRSA";
    SignerUtilities.algorithms[(object) "SHA-256WITHRSA"] = (object) "SHA-256withRSA";
    SignerUtilities.algorithms[(object) "SHA384WITHRSA"] = (object) "SHA-384withRSA";
    SignerUtilities.algorithms[(object) "SHA384WITHRSAENCRYPTION"] = (object) "SHA-384withRSA";
    SignerUtilities.algorithms[(object) PkcsObjectIdentifiers.Sha384WithRsaEncryption.Id] = (object) "SHA-384withRSA";
    SignerUtilities.algorithms[(object) "SHA-384WITHRSA"] = (object) "SHA-384withRSA";
    SignerUtilities.algorithms[(object) "SHA512WITHRSA"] = (object) "SHA-512withRSA";
    SignerUtilities.algorithms[(object) "SHA512WITHRSAENCRYPTION"] = (object) "SHA-512withRSA";
    SignerUtilities.algorithms[(object) PkcsObjectIdentifiers.Sha512WithRsaEncryption.Id] = (object) "SHA-512withRSA";
    SignerUtilities.algorithms[(object) "SHA-512WITHRSA"] = (object) "SHA-512withRSA";
    SignerUtilities.algorithms[(object) "PSSWITHRSA"] = (object) "PSSwithRSA";
    SignerUtilities.algorithms[(object) "RSASSA-PSS"] = (object) "PSSwithRSA";
    SignerUtilities.algorithms[(object) PkcsObjectIdentifiers.IdRsassaPss.Id] = (object) "PSSwithRSA";
    SignerUtilities.algorithms[(object) "RSAPSS"] = (object) "PSSwithRSA";
    SignerUtilities.algorithms[(object) "SHA1WITHRSAANDMGF1"] = (object) "SHA-1withRSAandMGF1";
    SignerUtilities.algorithms[(object) "SHA-1WITHRSAANDMGF1"] = (object) "SHA-1withRSAandMGF1";
    SignerUtilities.algorithms[(object) "SHA1WITHRSA/PSS"] = (object) "SHA-1withRSAandMGF1";
    SignerUtilities.algorithms[(object) "SHA-1WITHRSA/PSS"] = (object) "SHA-1withRSAandMGF1";
    SignerUtilities.algorithms[(object) "SHA224WITHRSAANDMGF1"] = (object) "SHA-224withRSAandMGF1";
    SignerUtilities.algorithms[(object) "SHA-224WITHRSAANDMGF1"] = (object) "SHA-224withRSAandMGF1";
    SignerUtilities.algorithms[(object) "SHA224WITHRSA/PSS"] = (object) "SHA-224withRSAandMGF1";
    SignerUtilities.algorithms[(object) "SHA-224WITHRSA/PSS"] = (object) "SHA-224withRSAandMGF1";
    SignerUtilities.algorithms[(object) "SHA256WITHRSAANDMGF1"] = (object) "SHA-256withRSAandMGF1";
    SignerUtilities.algorithms[(object) "SHA-256WITHRSAANDMGF1"] = (object) "SHA-256withRSAandMGF1";
    SignerUtilities.algorithms[(object) "SHA256WITHRSA/PSS"] = (object) "SHA-256withRSAandMGF1";
    SignerUtilities.algorithms[(object) "SHA-256WITHRSA/PSS"] = (object) "SHA-256withRSAandMGF1";
    SignerUtilities.algorithms[(object) "SHA384WITHRSAANDMGF1"] = (object) "SHA-384withRSAandMGF1";
    SignerUtilities.algorithms[(object) "SHA-384WITHRSAANDMGF1"] = (object) "SHA-384withRSAandMGF1";
    SignerUtilities.algorithms[(object) "SHA384WITHRSA/PSS"] = (object) "SHA-384withRSAandMGF1";
    SignerUtilities.algorithms[(object) "SHA-384WITHRSA/PSS"] = (object) "SHA-384withRSAandMGF1";
    SignerUtilities.algorithms[(object) "SHA512WITHRSAANDMGF1"] = (object) "SHA-512withRSAandMGF1";
    SignerUtilities.algorithms[(object) "SHA-512WITHRSAANDMGF1"] = (object) "SHA-512withRSAandMGF1";
    SignerUtilities.algorithms[(object) "SHA512WITHRSA/PSS"] = (object) "SHA-512withRSAandMGF1";
    SignerUtilities.algorithms[(object) "SHA-512WITHRSA/PSS"] = (object) "SHA-512withRSAandMGF1";
    SignerUtilities.algorithms[(object) "RIPEMD128WITHRSA"] = (object) "RIPEMD128withRSA";
    SignerUtilities.algorithms[(object) "RIPEMD128WITHRSAENCRYPTION"] = (object) "RIPEMD128withRSA";
    SignerUtilities.algorithms[(object) TeleTrusTObjectIdentifiers.RsaSignatureWithRipeMD128.Id] = (object) "RIPEMD128withRSA";
    SignerUtilities.algorithms[(object) "RIPEMD160WITHRSA"] = (object) "RIPEMD160withRSA";
    SignerUtilities.algorithms[(object) "RIPEMD160WITHRSAENCRYPTION"] = (object) "RIPEMD160withRSA";
    SignerUtilities.algorithms[(object) TeleTrusTObjectIdentifiers.RsaSignatureWithRipeMD160.Id] = (object) "RIPEMD160withRSA";
    SignerUtilities.algorithms[(object) "RIPEMD256WITHRSA"] = (object) "RIPEMD256withRSA";
    SignerUtilities.algorithms[(object) "RIPEMD256WITHRSAENCRYPTION"] = (object) "RIPEMD256withRSA";
    SignerUtilities.algorithms[(object) TeleTrusTObjectIdentifiers.RsaSignatureWithRipeMD256.Id] = (object) "RIPEMD256withRSA";
    SignerUtilities.algorithms[(object) "NONEWITHRSA"] = (object) "RSA";
    SignerUtilities.algorithms[(object) "RSAWITHNONE"] = (object) "RSA";
    SignerUtilities.algorithms[(object) "RAWRSA"] = (object) "RSA";
    SignerUtilities.algorithms[(object) "RAWRSAPSS"] = (object) "RAWRSASSA-PSS";
    SignerUtilities.algorithms[(object) "NONEWITHRSAPSS"] = (object) "RAWRSASSA-PSS";
    SignerUtilities.algorithms[(object) "NONEWITHRSASSA-PSS"] = (object) "RAWRSASSA-PSS";
    SignerUtilities.algorithms[(object) "NONEWITHDSA"] = (object) "NONEwithDSA";
    SignerUtilities.algorithms[(object) "DSAWITHNONE"] = (object) "NONEwithDSA";
    SignerUtilities.algorithms[(object) "RAWDSA"] = (object) "NONEwithDSA";
    SignerUtilities.algorithms[(object) "DSA"] = (object) "SHA-1withDSA";
    SignerUtilities.algorithms[(object) "DSAWITHSHA1"] = (object) "SHA-1withDSA";
    SignerUtilities.algorithms[(object) "DSAWITHSHA-1"] = (object) "SHA-1withDSA";
    SignerUtilities.algorithms[(object) "SHA/DSA"] = (object) "SHA-1withDSA";
    SignerUtilities.algorithms[(object) "SHA1/DSA"] = (object) "SHA-1withDSA";
    SignerUtilities.algorithms[(object) "SHA-1/DSA"] = (object) "SHA-1withDSA";
    SignerUtilities.algorithms[(object) "SHA1WITHDSA"] = (object) "SHA-1withDSA";
    SignerUtilities.algorithms[(object) "SHA-1WITHDSA"] = (object) "SHA-1withDSA";
    SignerUtilities.algorithms[(object) X9ObjectIdentifiers.IdDsaWithSha1.Id] = (object) "SHA-1withDSA";
    SignerUtilities.algorithms[(object) "DSAWITHSHA224"] = (object) "SHA-224withDSA";
    SignerUtilities.algorithms[(object) "DSAWITHSHA-224"] = (object) "SHA-224withDSA";
    SignerUtilities.algorithms[(object) "SHA224/DSA"] = (object) "SHA-224withDSA";
    SignerUtilities.algorithms[(object) "SHA-224/DSA"] = (object) "SHA-224withDSA";
    SignerUtilities.algorithms[(object) "SHA224WITHDSA"] = (object) "SHA-224withDSA";
    SignerUtilities.algorithms[(object) "SHA-224WITHDSA"] = (object) "SHA-224withDSA";
    SignerUtilities.algorithms[(object) NistObjectIdentifiers.DsaWithSha224.Id] = (object) "SHA-224withDSA";
    SignerUtilities.algorithms[(object) "DSAWITHSHA256"] = (object) "SHA-256withDSA";
    SignerUtilities.algorithms[(object) "DSAWITHSHA-256"] = (object) "SHA-256withDSA";
    SignerUtilities.algorithms[(object) "SHA256/DSA"] = (object) "SHA-256withDSA";
    SignerUtilities.algorithms[(object) "SHA-256/DSA"] = (object) "SHA-256withDSA";
    SignerUtilities.algorithms[(object) "SHA256WITHDSA"] = (object) "SHA-256withDSA";
    SignerUtilities.algorithms[(object) "SHA-256WITHDSA"] = (object) "SHA-256withDSA";
    SignerUtilities.algorithms[(object) NistObjectIdentifiers.DsaWithSha256.Id] = (object) "SHA-256withDSA";
    SignerUtilities.algorithms[(object) "DSAWITHSHA384"] = (object) "SHA-384withDSA";
    SignerUtilities.algorithms[(object) "DSAWITHSHA-384"] = (object) "SHA-384withDSA";
    SignerUtilities.algorithms[(object) "SHA384/DSA"] = (object) "SHA-384withDSA";
    SignerUtilities.algorithms[(object) "SHA-384/DSA"] = (object) "SHA-384withDSA";
    SignerUtilities.algorithms[(object) "SHA384WITHDSA"] = (object) "SHA-384withDSA";
    SignerUtilities.algorithms[(object) "SHA-384WITHDSA"] = (object) "SHA-384withDSA";
    SignerUtilities.algorithms[(object) NistObjectIdentifiers.DsaWithSha384.Id] = (object) "SHA-384withDSA";
    SignerUtilities.algorithms[(object) "DSAWITHSHA512"] = (object) "SHA-512withDSA";
    SignerUtilities.algorithms[(object) "DSAWITHSHA-512"] = (object) "SHA-512withDSA";
    SignerUtilities.algorithms[(object) "SHA512/DSA"] = (object) "SHA-512withDSA";
    SignerUtilities.algorithms[(object) "SHA-512/DSA"] = (object) "SHA-512withDSA";
    SignerUtilities.algorithms[(object) "SHA512WITHDSA"] = (object) "SHA-512withDSA";
    SignerUtilities.algorithms[(object) "SHA-512WITHDSA"] = (object) "SHA-512withDSA";
    SignerUtilities.algorithms[(object) NistObjectIdentifiers.DsaWithSha512.Id] = (object) "SHA-512withDSA";
    SignerUtilities.algorithms[(object) "NONEWITHECDSA"] = (object) "NONEwithECDSA";
    SignerUtilities.algorithms[(object) "ECDSAWITHNONE"] = (object) "NONEwithECDSA";
    SignerUtilities.algorithms[(object) "ECDSA"] = (object) "SHA-1withECDSA";
    SignerUtilities.algorithms[(object) "SHA1/ECDSA"] = (object) "SHA-1withECDSA";
    SignerUtilities.algorithms[(object) "SHA-1/ECDSA"] = (object) "SHA-1withECDSA";
    SignerUtilities.algorithms[(object) "ECDSAWITHSHA1"] = (object) "SHA-1withECDSA";
    SignerUtilities.algorithms[(object) "ECDSAWITHSHA-1"] = (object) "SHA-1withECDSA";
    SignerUtilities.algorithms[(object) "SHA1WITHECDSA"] = (object) "SHA-1withECDSA";
    SignerUtilities.algorithms[(object) "SHA-1WITHECDSA"] = (object) "SHA-1withECDSA";
    SignerUtilities.algorithms[(object) X9ObjectIdentifiers.ECDsaWithSha1.Id] = (object) "SHA-1withECDSA";
    SignerUtilities.algorithms[(object) TeleTrusTObjectIdentifiers.ECSignWithSha1.Id] = (object) "SHA-1withECDSA";
    SignerUtilities.algorithms[(object) "SHA224/ECDSA"] = (object) "SHA-224withECDSA";
    SignerUtilities.algorithms[(object) "SHA-224/ECDSA"] = (object) "SHA-224withECDSA";
    SignerUtilities.algorithms[(object) "ECDSAWITHSHA224"] = (object) "SHA-224withECDSA";
    SignerUtilities.algorithms[(object) "ECDSAWITHSHA-224"] = (object) "SHA-224withECDSA";
    SignerUtilities.algorithms[(object) "SHA224WITHECDSA"] = (object) "SHA-224withECDSA";
    SignerUtilities.algorithms[(object) "SHA-224WITHECDSA"] = (object) "SHA-224withECDSA";
    SignerUtilities.algorithms[(object) X9ObjectIdentifiers.ECDsaWithSha224.Id] = (object) "SHA-224withECDSA";
    SignerUtilities.algorithms[(object) "SHA256/ECDSA"] = (object) "SHA-256withECDSA";
    SignerUtilities.algorithms[(object) "SHA-256/ECDSA"] = (object) "SHA-256withECDSA";
    SignerUtilities.algorithms[(object) "ECDSAWITHSHA256"] = (object) "SHA-256withECDSA";
    SignerUtilities.algorithms[(object) "ECDSAWITHSHA-256"] = (object) "SHA-256withECDSA";
    SignerUtilities.algorithms[(object) "SHA256WITHECDSA"] = (object) "SHA-256withECDSA";
    SignerUtilities.algorithms[(object) "SHA-256WITHECDSA"] = (object) "SHA-256withECDSA";
    SignerUtilities.algorithms[(object) X9ObjectIdentifiers.ECDsaWithSha256.Id] = (object) "SHA-256withECDSA";
    SignerUtilities.algorithms[(object) "SHA384/ECDSA"] = (object) "SHA-384withECDSA";
    SignerUtilities.algorithms[(object) "SHA-384/ECDSA"] = (object) "SHA-384withECDSA";
    SignerUtilities.algorithms[(object) "ECDSAWITHSHA384"] = (object) "SHA-384withECDSA";
    SignerUtilities.algorithms[(object) "ECDSAWITHSHA-384"] = (object) "SHA-384withECDSA";
    SignerUtilities.algorithms[(object) "SHA384WITHECDSA"] = (object) "SHA-384withECDSA";
    SignerUtilities.algorithms[(object) "SHA-384WITHECDSA"] = (object) "SHA-384withECDSA";
    SignerUtilities.algorithms[(object) X9ObjectIdentifiers.ECDsaWithSha384.Id] = (object) "SHA-384withECDSA";
    SignerUtilities.algorithms[(object) "SHA512/ECDSA"] = (object) "SHA-512withECDSA";
    SignerUtilities.algorithms[(object) "SHA-512/ECDSA"] = (object) "SHA-512withECDSA";
    SignerUtilities.algorithms[(object) "ECDSAWITHSHA512"] = (object) "SHA-512withECDSA";
    SignerUtilities.algorithms[(object) "ECDSAWITHSHA-512"] = (object) "SHA-512withECDSA";
    SignerUtilities.algorithms[(object) "SHA512WITHECDSA"] = (object) "SHA-512withECDSA";
    SignerUtilities.algorithms[(object) "SHA-512WITHECDSA"] = (object) "SHA-512withECDSA";
    SignerUtilities.algorithms[(object) X9ObjectIdentifiers.ECDsaWithSha512.Id] = (object) "SHA-512withECDSA";
    SignerUtilities.algorithms[(object) "RIPEMD160/ECDSA"] = (object) "RIPEMD160withECDSA";
    SignerUtilities.algorithms[(object) "ECDSAWITHRIPEMD160"] = (object) "RIPEMD160withECDSA";
    SignerUtilities.algorithms[(object) "RIPEMD160WITHECDSA"] = (object) "RIPEMD160withECDSA";
    SignerUtilities.algorithms[(object) TeleTrusTObjectIdentifiers.ECSignWithRipeMD160.Id] = (object) "RIPEMD160withECDSA";
    SignerUtilities.algorithms[(object) "GOST-3410"] = (object) "GOST3410";
    SignerUtilities.algorithms[(object) "GOST-3410-94"] = (object) "GOST3410";
    SignerUtilities.algorithms[(object) "GOST3411WITHGOST3410"] = (object) "GOST3410";
    SignerUtilities.algorithms[(object) CryptoProObjectIdentifiers.GostR3411x94WithGostR3410x94.Id] = (object) "GOST3410";
    SignerUtilities.algorithms[(object) "ECGOST-3410"] = (object) "ECGOST3410";
    SignerUtilities.algorithms[(object) "ECGOST-3410-2001"] = (object) "ECGOST3410";
    SignerUtilities.algorithms[(object) "GOST3411WITHECGOST3410"] = (object) "ECGOST3410";
    SignerUtilities.algorithms[(object) CryptoProObjectIdentifiers.GostR3411x94WithGostR3410x2001.Id] = (object) "ECGOST3410";
    SignerUtilities.oids[(object) "MD2withRSA"] = (object) PkcsObjectIdentifiers.MD2WithRsaEncryption;
    SignerUtilities.oids[(object) "MD4withRSA"] = (object) PkcsObjectIdentifiers.MD4WithRsaEncryption;
    SignerUtilities.oids[(object) "MD5withRSA"] = (object) PkcsObjectIdentifiers.MD5WithRsaEncryption;
    SignerUtilities.oids[(object) "SHA-1withRSA"] = (object) PkcsObjectIdentifiers.Sha1WithRsaEncryption;
    SignerUtilities.oids[(object) "SHA-224withRSA"] = (object) PkcsObjectIdentifiers.Sha224WithRsaEncryption;
    SignerUtilities.oids[(object) "SHA-256withRSA"] = (object) PkcsObjectIdentifiers.Sha256WithRsaEncryption;
    SignerUtilities.oids[(object) "SHA-384withRSA"] = (object) PkcsObjectIdentifiers.Sha384WithRsaEncryption;
    SignerUtilities.oids[(object) "SHA-512withRSA"] = (object) PkcsObjectIdentifiers.Sha512WithRsaEncryption;
    SignerUtilities.oids[(object) "PSSwithRSA"] = (object) PkcsObjectIdentifiers.IdRsassaPss;
    SignerUtilities.oids[(object) "SHA-1withRSAandMGF1"] = (object) PkcsObjectIdentifiers.IdRsassaPss;
    SignerUtilities.oids[(object) "SHA-224withRSAandMGF1"] = (object) PkcsObjectIdentifiers.IdRsassaPss;
    SignerUtilities.oids[(object) "SHA-256withRSAandMGF1"] = (object) PkcsObjectIdentifiers.IdRsassaPss;
    SignerUtilities.oids[(object) "SHA-384withRSAandMGF1"] = (object) PkcsObjectIdentifiers.IdRsassaPss;
    SignerUtilities.oids[(object) "SHA-512withRSAandMGF1"] = (object) PkcsObjectIdentifiers.IdRsassaPss;
    SignerUtilities.oids[(object) "RIPEMD128withRSA"] = (object) TeleTrusTObjectIdentifiers.RsaSignatureWithRipeMD128;
    SignerUtilities.oids[(object) "RIPEMD160withRSA"] = (object) TeleTrusTObjectIdentifiers.RsaSignatureWithRipeMD160;
    SignerUtilities.oids[(object) "RIPEMD256withRSA"] = (object) TeleTrusTObjectIdentifiers.RsaSignatureWithRipeMD256;
    SignerUtilities.oids[(object) "SHA-1withDSA"] = (object) X9ObjectIdentifiers.IdDsaWithSha1;
    SignerUtilities.oids[(object) "SHA-1withECDSA"] = (object) X9ObjectIdentifiers.ECDsaWithSha1;
    SignerUtilities.oids[(object) "SHA-224withECDSA"] = (object) X9ObjectIdentifiers.ECDsaWithSha224;
    SignerUtilities.oids[(object) "SHA-256withECDSA"] = (object) X9ObjectIdentifiers.ECDsaWithSha256;
    SignerUtilities.oids[(object) "SHA-384withECDSA"] = (object) X9ObjectIdentifiers.ECDsaWithSha384;
    SignerUtilities.oids[(object) "SHA-512withECDSA"] = (object) X9ObjectIdentifiers.ECDsaWithSha512;
    SignerUtilities.oids[(object) "GOST3410"] = (object) CryptoProObjectIdentifiers.GostR3411x94WithGostR3410x94;
    SignerUtilities.oids[(object) "ECGOST3410"] = (object) CryptoProObjectIdentifiers.GostR3411x94WithGostR3410x2001;
  }

  public static DerObjectIdentifier GetObjectIdentifier(string mechanism)
  {
    mechanism = mechanism != null ? Platform.ToUpperInvariant(mechanism) : throw new ArgumentNullException(nameof (mechanism));
    string algorithm = (string) SignerUtilities.algorithms[(object) mechanism];
    if (algorithm != null)
      mechanism = algorithm;
    return (DerObjectIdentifier) SignerUtilities.oids[(object) mechanism];
  }

  public static ICollection Algorithms => SignerUtilities.oids.Keys;

  public static Asn1Encodable GetDefaultX509Parameters(DerObjectIdentifier id)
  {
    return SignerUtilities.GetDefaultX509Parameters(id.Id);
  }

  public static Asn1Encodable GetDefaultX509Parameters(string algorithm)
  {
    algorithm = algorithm != null ? Platform.ToUpperInvariant(algorithm) : throw new ArgumentNullException(nameof (algorithm));
    string source = (string) SignerUtilities.algorithms[(object) algorithm] ?? algorithm;
    if (source == "PSSwithRSA")
      return SignerUtilities.GetPssX509Parameters("SHA-1");
    return Platform.EndsWith(source, "withRSAandMGF1") ? SignerUtilities.GetPssX509Parameters(source.Substring(0, source.Length - "withRSAandMGF1".Length)) : (Asn1Encodable) DerNull.Instance;
  }

  private static Asn1Encodable GetPssX509Parameters(string digestName)
  {
    AlgorithmIdentifier algorithmIdentifier = new AlgorithmIdentifier(DigestUtilities.GetObjectIdentifier(digestName), (Asn1Encodable) DerNull.Instance);
    AlgorithmIdentifier maskGenAlgorithm = new AlgorithmIdentifier(PkcsObjectIdentifiers.IdMgf1, (Asn1Encodable) algorithmIdentifier);
    int digestSize = DigestUtilities.GetDigest(digestName).GetDigestSize();
    return (Asn1Encodable) new RsassaPssParameters(algorithmIdentifier, maskGenAlgorithm, new DerInteger(digestSize), new DerInteger(1));
  }

  public static ISigner GetSigner(DerObjectIdentifier id) => SignerUtilities.GetSigner(id.Id);

  public static ISigner GetSigner(string algorithm)
  {
    algorithm = algorithm != null ? Platform.ToUpperInvariant(algorithm) : throw new ArgumentNullException(nameof (algorithm));
    string source1 = (string) SignerUtilities.algorithms[(object) algorithm] ?? algorithm;
    switch (source1)
    {
      case "RSA":
        return (ISigner) new RsaDigestSigner((IDigest) new NullDigest(), (AlgorithmIdentifier) null);
      case "MD2withRSA":
        return (ISigner) new RsaDigestSigner((IDigest) new MD2Digest());
      case "MD4withRSA":
        return (ISigner) new RsaDigestSigner((IDigest) new MD4Digest());
      case "MD5withRSA":
        return (ISigner) new RsaDigestSigner((IDigest) new MD5Digest());
      case "SHA-1withRSA":
        return (ISigner) new RsaDigestSigner((IDigest) new Sha1Digest());
      case "SHA-224withRSA":
        return (ISigner) new RsaDigestSigner((IDigest) new Sha224Digest());
      case "SHA-256withRSA":
        return (ISigner) new RsaDigestSigner((IDigest) new Sha256Digest());
      case "SHA-384withRSA":
        return (ISigner) new RsaDigestSigner((IDigest) new Sha384Digest());
      case "SHA-512withRSA":
        return (ISigner) new RsaDigestSigner((IDigest) new Sha512Digest());
      case "RIPEMD128withRSA":
        return (ISigner) new RsaDigestSigner((IDigest) new RipeMD128Digest());
      case "RIPEMD160withRSA":
        return (ISigner) new RsaDigestSigner((IDigest) new RipeMD160Digest());
      case "RIPEMD256withRSA":
        return (ISigner) new RsaDigestSigner((IDigest) new RipeMD256Digest());
      case "RAWRSASSA-PSS":
        return (ISigner) PssSigner.CreateRawSigner((IAsymmetricBlockCipher) new RsaBlindedEngine(), (IDigest) new Sha1Digest());
      case "PSSwithRSA":
        return (ISigner) new PssSigner((IAsymmetricBlockCipher) new RsaBlindedEngine(), (IDigest) new Sha1Digest());
      case "SHA-1withRSAandMGF1":
        return (ISigner) new PssSigner((IAsymmetricBlockCipher) new RsaBlindedEngine(), (IDigest) new Sha1Digest());
      case "SHA-224withRSAandMGF1":
        return (ISigner) new PssSigner((IAsymmetricBlockCipher) new RsaBlindedEngine(), (IDigest) new Sha224Digest());
      case "SHA-256withRSAandMGF1":
        return (ISigner) new PssSigner((IAsymmetricBlockCipher) new RsaBlindedEngine(), (IDigest) new Sha256Digest());
      case "SHA-384withRSAandMGF1":
        return (ISigner) new PssSigner((IAsymmetricBlockCipher) new RsaBlindedEngine(), (IDigest) new Sha384Digest());
      case "SHA-512withRSAandMGF1":
        return (ISigner) new PssSigner((IAsymmetricBlockCipher) new RsaBlindedEngine(), (IDigest) new Sha512Digest());
      case "NONEwithDSA":
        return (ISigner) new DsaDigestSigner((IDsa) new DsaSigner(), (IDigest) new NullDigest());
      case "SHA-1withDSA":
        return (ISigner) new DsaDigestSigner((IDsa) new DsaSigner(), (IDigest) new Sha1Digest());
      case "SHA-224withDSA":
        return (ISigner) new DsaDigestSigner((IDsa) new DsaSigner(), (IDigest) new Sha224Digest());
      case "SHA-256withDSA":
        return (ISigner) new DsaDigestSigner((IDsa) new DsaSigner(), (IDigest) new Sha256Digest());
      case "SHA-384withDSA":
        return (ISigner) new DsaDigestSigner((IDsa) new DsaSigner(), (IDigest) new Sha384Digest());
      case "SHA-512withDSA":
        return (ISigner) new DsaDigestSigner((IDsa) new DsaSigner(), (IDigest) new Sha512Digest());
      case "NONEwithECDSA":
        return (ISigner) new DsaDigestSigner((IDsa) new ECDsaSigner(), (IDigest) new NullDigest());
      case "SHA-1withECDSA":
        return (ISigner) new DsaDigestSigner((IDsa) new ECDsaSigner(), (IDigest) new Sha1Digest());
      case "SHA-224withECDSA":
        return (ISigner) new DsaDigestSigner((IDsa) new ECDsaSigner(), (IDigest) new Sha224Digest());
      case "SHA-256withECDSA":
        return (ISigner) new DsaDigestSigner((IDsa) new ECDsaSigner(), (IDigest) new Sha256Digest());
      case "SHA-384withECDSA":
        return (ISigner) new DsaDigestSigner((IDsa) new ECDsaSigner(), (IDigest) new Sha384Digest());
      case "SHA-512withECDSA":
        return (ISigner) new DsaDigestSigner((IDsa) new ECDsaSigner(), (IDigest) new Sha512Digest());
      case "RIPEMD160withECDSA":
        return (ISigner) new DsaDigestSigner((IDsa) new ECDsaSigner(), (IDigest) new RipeMD160Digest());
      case "SHA1WITHECNR":
        return (ISigner) new DsaDigestSigner((IDsa) new ECNRSigner(), (IDigest) new Sha1Digest());
      case "SHA224WITHECNR":
        return (ISigner) new DsaDigestSigner((IDsa) new ECNRSigner(), (IDigest) new Sha224Digest());
      case "SHA256WITHECNR":
        return (ISigner) new DsaDigestSigner((IDsa) new ECNRSigner(), (IDigest) new Sha256Digest());
      case "SHA384WITHECNR":
        return (ISigner) new DsaDigestSigner((IDsa) new ECNRSigner(), (IDigest) new Sha384Digest());
      case "SHA512WITHECNR":
        return (ISigner) new DsaDigestSigner((IDsa) new ECNRSigner(), (IDigest) new Sha512Digest());
      case "GOST3410":
        return (ISigner) new Gost3410DigestSigner((IDsa) new Gost3410Signer(), (IDigest) new Gost3411Digest());
      case "ECGOST3410":
        return (ISigner) new Gost3410DigestSigner((IDsa) new ECGost3410Signer(), (IDigest) new Gost3411Digest());
      case "SHA1WITHRSA/ISO9796-2":
        return (ISigner) new Iso9796d2Signer((IAsymmetricBlockCipher) new RsaBlindedEngine(), (IDigest) new Sha1Digest(), true);
      case "MD5WITHRSA/ISO9796-2":
        return (ISigner) new Iso9796d2Signer((IAsymmetricBlockCipher) new RsaBlindedEngine(), (IDigest) new MD5Digest(), true);
      case "RIPEMD160WITHRSA/ISO9796-2":
        return (ISigner) new Iso9796d2Signer((IAsymmetricBlockCipher) new RsaBlindedEngine(), (IDigest) new RipeMD160Digest(), true);
      default:
        if (Platform.EndsWith(source1, "/X9.31"))
        {
          string source2 = source1.Substring(0, source1.Length - "/X9.31".Length);
          int length = Platform.IndexOf(source2, "WITH");
          if (length > 0)
          {
            int startIndex = length + "WITH".Length;
            IDigest digest = DigestUtilities.GetDigest(source2.Substring(0, length));
            if (source2.Substring(startIndex, source2.Length - startIndex).Equals("RSA"))
              return (ISigner) new X931Signer((IAsymmetricBlockCipher) new RsaBlindedEngine(), digest);
          }
        }
        throw new SecurityUtilityException($"Signer {algorithm} not recognised.");
    }
  }

  public static string GetEncodingName(DerObjectIdentifier oid)
  {
    return (string) SignerUtilities.algorithms[(object) oid.Id];
  }
}
