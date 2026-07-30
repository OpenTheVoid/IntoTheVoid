// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Security.DigestUtilities
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.CryptoPro;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Oiw;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.TeleTrust;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Security;

public sealed class DigestUtilities
{
  private static readonly IDictionary algorithms = Platform.CreateHashtable();
  private static readonly IDictionary oids = Platform.CreateHashtable();

  private DigestUtilities()
  {
  }

  static DigestUtilities()
  {
    ((DigestUtilities.DigestAlgorithm) Enums.GetArbitraryValue(typeof (DigestUtilities.DigestAlgorithm))).ToString();
    DigestUtilities.algorithms[(object) PkcsObjectIdentifiers.MD2.Id] = (object) "MD2";
    DigestUtilities.algorithms[(object) PkcsObjectIdentifiers.MD4.Id] = (object) "MD4";
    DigestUtilities.algorithms[(object) PkcsObjectIdentifiers.MD5.Id] = (object) "MD5";
    DigestUtilities.algorithms[(object) "SHA1"] = (object) "SHA-1";
    DigestUtilities.algorithms[(object) OiwObjectIdentifiers.IdSha1.Id] = (object) "SHA-1";
    DigestUtilities.algorithms[(object) "SHA224"] = (object) "SHA-224";
    DigestUtilities.algorithms[(object) NistObjectIdentifiers.IdSha224.Id] = (object) "SHA-224";
    DigestUtilities.algorithms[(object) "SHA256"] = (object) "SHA-256";
    DigestUtilities.algorithms[(object) NistObjectIdentifiers.IdSha256.Id] = (object) "SHA-256";
    DigestUtilities.algorithms[(object) "SHA384"] = (object) "SHA-384";
    DigestUtilities.algorithms[(object) NistObjectIdentifiers.IdSha384.Id] = (object) "SHA-384";
    DigestUtilities.algorithms[(object) "SHA512"] = (object) "SHA-512";
    DigestUtilities.algorithms[(object) NistObjectIdentifiers.IdSha512.Id] = (object) "SHA-512";
    DigestUtilities.algorithms[(object) "SHA512/224"] = (object) "SHA-512/224";
    DigestUtilities.algorithms[(object) NistObjectIdentifiers.IdSha512_224.Id] = (object) "SHA-512/224";
    DigestUtilities.algorithms[(object) "SHA512/256"] = (object) "SHA-512/256";
    DigestUtilities.algorithms[(object) NistObjectIdentifiers.IdSha512_256.Id] = (object) "SHA-512/256";
    DigestUtilities.algorithms[(object) "RIPEMD-128"] = (object) "RIPEMD128";
    DigestUtilities.algorithms[(object) TeleTrusTObjectIdentifiers.RipeMD128.Id] = (object) "RIPEMD128";
    DigestUtilities.algorithms[(object) "RIPEMD-160"] = (object) "RIPEMD160";
    DigestUtilities.algorithms[(object) TeleTrusTObjectIdentifiers.RipeMD160.Id] = (object) "RIPEMD160";
    DigestUtilities.algorithms[(object) "RIPEMD-256"] = (object) "RIPEMD256";
    DigestUtilities.algorithms[(object) TeleTrusTObjectIdentifiers.RipeMD256.Id] = (object) "RIPEMD256";
    DigestUtilities.algorithms[(object) "RIPEMD-320"] = (object) "RIPEMD320";
    DigestUtilities.algorithms[(object) CryptoProObjectIdentifiers.GostR3411.Id] = (object) "GOST3411";
    DigestUtilities.algorithms[(object) NistObjectIdentifiers.IdSha3_224.Id] = (object) "SHA3-224";
    DigestUtilities.algorithms[(object) NistObjectIdentifiers.IdSha3_256.Id] = (object) "SHA3-256";
    DigestUtilities.algorithms[(object) NistObjectIdentifiers.IdSha3_384.Id] = (object) "SHA3-384";
    DigestUtilities.algorithms[(object) NistObjectIdentifiers.IdSha3_512.Id] = (object) "SHA3-512";
    DigestUtilities.algorithms[(object) NistObjectIdentifiers.IdShake128.Id] = (object) "SHAKE128";
    DigestUtilities.algorithms[(object) NistObjectIdentifiers.IdShake256.Id] = (object) "SHAKE256";
    DigestUtilities.oids[(object) "MD2"] = (object) PkcsObjectIdentifiers.MD2;
    DigestUtilities.oids[(object) "MD4"] = (object) PkcsObjectIdentifiers.MD4;
    DigestUtilities.oids[(object) "MD5"] = (object) PkcsObjectIdentifiers.MD5;
    DigestUtilities.oids[(object) "SHA-1"] = (object) OiwObjectIdentifiers.IdSha1;
    DigestUtilities.oids[(object) "SHA-224"] = (object) NistObjectIdentifiers.IdSha224;
    DigestUtilities.oids[(object) "SHA-256"] = (object) NistObjectIdentifiers.IdSha256;
    DigestUtilities.oids[(object) "SHA-384"] = (object) NistObjectIdentifiers.IdSha384;
    DigestUtilities.oids[(object) "SHA-512"] = (object) NistObjectIdentifiers.IdSha512;
    DigestUtilities.oids[(object) "SHA-512/224"] = (object) NistObjectIdentifiers.IdSha512_224;
    DigestUtilities.oids[(object) "SHA-512/256"] = (object) NistObjectIdentifiers.IdSha512_256;
    DigestUtilities.oids[(object) "SHA3-224"] = (object) NistObjectIdentifiers.IdSha3_224;
    DigestUtilities.oids[(object) "SHA3-256"] = (object) NistObjectIdentifiers.IdSha3_256;
    DigestUtilities.oids[(object) "SHA3-384"] = (object) NistObjectIdentifiers.IdSha3_384;
    DigestUtilities.oids[(object) "SHA3-512"] = (object) NistObjectIdentifiers.IdSha3_512;
    DigestUtilities.oids[(object) "SHAKE128"] = (object) NistObjectIdentifiers.IdShake128;
    DigestUtilities.oids[(object) "SHAKE256"] = (object) NistObjectIdentifiers.IdShake256;
    DigestUtilities.oids[(object) "RIPEMD128"] = (object) TeleTrusTObjectIdentifiers.RipeMD128;
    DigestUtilities.oids[(object) "RIPEMD160"] = (object) TeleTrusTObjectIdentifiers.RipeMD160;
    DigestUtilities.oids[(object) "RIPEMD256"] = (object) TeleTrusTObjectIdentifiers.RipeMD256;
    DigestUtilities.oids[(object) "GOST3411"] = (object) CryptoProObjectIdentifiers.GostR3411;
  }

  public static DerObjectIdentifier GetObjectIdentifier(string mechanism)
  {
    mechanism = mechanism != null ? Platform.ToUpperInvariant(mechanism) : throw new ArgumentNullException(nameof (mechanism));
    string algorithm = (string) DigestUtilities.algorithms[(object) mechanism];
    if (algorithm != null)
      mechanism = algorithm;
    return (DerObjectIdentifier) DigestUtilities.oids[(object) mechanism];
  }

  public static ICollection Algorithms => DigestUtilities.oids.Keys;

  public static IDigest GetDigest(DerObjectIdentifier id) => DigestUtilities.GetDigest(id.Id);

  public static IDigest GetDigest(string algorithm)
  {
    string upperInvariant = Platform.ToUpperInvariant(algorithm);
    string s = (string) DigestUtilities.algorithms[(object) upperInvariant] ?? upperInvariant;
    try
    {
      switch ((DigestUtilities.DigestAlgorithm) Enums.GetEnumValue(typeof (DigestUtilities.DigestAlgorithm), s))
      {
        case DigestUtilities.DigestAlgorithm.GOST3411:
          return (IDigest) new Gost3411Digest();
        case DigestUtilities.DigestAlgorithm.KECCAK_224:
          return (IDigest) new KeccakDigest(224 /*0xE0*/);
        case DigestUtilities.DigestAlgorithm.KECCAK_256:
          return (IDigest) new KeccakDigest(256 /*0x0100*/);
        case DigestUtilities.DigestAlgorithm.KECCAK_288:
          return (IDigest) new KeccakDigest(288);
        case DigestUtilities.DigestAlgorithm.KECCAK_384:
          return (IDigest) new KeccakDigest(384);
        case DigestUtilities.DigestAlgorithm.KECCAK_512:
          return (IDigest) new KeccakDigest(512 /*0x0200*/);
        case DigestUtilities.DigestAlgorithm.MD2:
          return (IDigest) new MD2Digest();
        case DigestUtilities.DigestAlgorithm.MD4:
          return (IDigest) new MD4Digest();
        case DigestUtilities.DigestAlgorithm.MD5:
          return (IDigest) new MD5Digest();
        case DigestUtilities.DigestAlgorithm.RIPEMD128:
          return (IDigest) new RipeMD128Digest();
        case DigestUtilities.DigestAlgorithm.RIPEMD160:
          return (IDigest) new RipeMD160Digest();
        case DigestUtilities.DigestAlgorithm.RIPEMD256:
          return (IDigest) new RipeMD256Digest();
        case DigestUtilities.DigestAlgorithm.RIPEMD320:
          return (IDigest) new RipeMD320Digest();
        case DigestUtilities.DigestAlgorithm.SHA_1:
          return (IDigest) new Sha1Digest();
        case DigestUtilities.DigestAlgorithm.SHA_224:
          return (IDigest) new Sha224Digest();
        case DigestUtilities.DigestAlgorithm.SHA_256:
          return (IDigest) new Sha256Digest();
        case DigestUtilities.DigestAlgorithm.SHA_384:
          return (IDigest) new Sha384Digest();
        case DigestUtilities.DigestAlgorithm.SHA_512:
          return (IDigest) new Sha512Digest();
        case DigestUtilities.DigestAlgorithm.SHA_512_224:
          return (IDigest) new Sha512tDigest(224 /*0xE0*/);
        case DigestUtilities.DigestAlgorithm.SHA_512_256:
          return (IDigest) new Sha512tDigest(256 /*0x0100*/);
        case DigestUtilities.DigestAlgorithm.SHA3_224:
          return (IDigest) new Sha3Digest(224 /*0xE0*/);
        case DigestUtilities.DigestAlgorithm.SHA3_256:
          return (IDigest) new Sha3Digest(256 /*0x0100*/);
        case DigestUtilities.DigestAlgorithm.SHA3_384:
          return (IDigest) new Sha3Digest(384);
        case DigestUtilities.DigestAlgorithm.SHA3_512:
          return (IDigest) new Sha3Digest(512 /*0x0200*/);
        case DigestUtilities.DigestAlgorithm.SHAKE128:
          return (IDigest) new ShakeDigest(128 /*0x80*/);
        case DigestUtilities.DigestAlgorithm.SHAKE256:
          return (IDigest) new ShakeDigest(256 /*0x0100*/);
        case DigestUtilities.DigestAlgorithm.TIGER:
          return (IDigest) new TigerDigest();
        case DigestUtilities.DigestAlgorithm.WHIRLPOOL:
          return (IDigest) new WhirlpoolDigest();
      }
    }
    catch (ArgumentException ex)
    {
    }
    throw new SecurityUtilityException($"Digest {s} not recognised.");
  }

  public static string GetAlgorithmName(DerObjectIdentifier oid)
  {
    return (string) DigestUtilities.algorithms[(object) oid.Id];
  }

  public static byte[] CalculateDigest(string algorithm, byte[] input)
  {
    IDigest digest = DigestUtilities.GetDigest(algorithm);
    digest.BlockUpdate(input, 0, input.Length);
    return DigestUtilities.DoFinal(digest);
  }

  public static byte[] DoFinal(IDigest digest)
  {
    byte[] output = new byte[digest.GetDigestSize()];
    digest.DoFinal(output, 0);
    return output;
  }

  public static byte[] DoFinal(IDigest digest, byte[] input)
  {
    digest.BlockUpdate(input, 0, input.Length);
    return DigestUtilities.DoFinal(digest);
  }

  private enum DigestAlgorithm
  {
    GOST3411,
    KECCAK_224,
    KECCAK_256,
    KECCAK_288,
    KECCAK_384,
    KECCAK_512,
    MD2,
    MD4,
    MD5,
    RIPEMD128,
    RIPEMD160,
    RIPEMD256,
    RIPEMD320,
    SHA_1,
    SHA_224,
    SHA_256,
    SHA_384,
    SHA_512,
    SHA_512_224,
    SHA_512_256,
    SHA3_224,
    SHA3_256,
    SHA3_384,
    SHA3_512,
    SHAKE128,
    SHAKE256,
    TIGER,
    WHIRLPOOL,
  }
}
