// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.X509.X509SignatureUtilities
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
using Org.BouncyCastle.Crypto;

#nullable disable
namespace Org.BouncyCastle.X509;

internal class X509SignatureUtilities
{
  private static readonly Asn1Null derNull = (Asn1Null) DerNull.Instance;

  internal static void SetSignatureParameters(ISigner signature, Asn1Encodable parameters)
  {
    if (parameters == null)
      return;
    X509SignatureUtilities.derNull.Equals((object) parameters);
  }

  internal static string GetSignatureName(AlgorithmIdentifier sigAlgId)
  {
    Asn1Encodable parameters = sigAlgId.Parameters;
    if (parameters != null && !X509SignatureUtilities.derNull.Equals((object) parameters))
    {
      if (sigAlgId.Algorithm.Equals((object) PkcsObjectIdentifiers.IdRsassaPss))
        return X509SignatureUtilities.GetDigestAlgName(RsassaPssParameters.GetInstance((object) parameters).HashAlgorithm.Algorithm) + "withRSAandMGF1";
      if (sigAlgId.Algorithm.Equals((object) X9ObjectIdentifiers.ECDsaWithSha2))
        return X509SignatureUtilities.GetDigestAlgName((DerObjectIdentifier) Asn1Sequence.GetInstance((object) parameters)[0]) + "withECDSA";
    }
    return sigAlgId.Algorithm.Id;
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
}
