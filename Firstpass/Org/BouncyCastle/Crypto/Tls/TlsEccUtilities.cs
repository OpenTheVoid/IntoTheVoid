// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsEccUtilities
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto.Agreement;
using Org.BouncyCastle.Crypto.EC;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Math.Field;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public abstract class TlsEccUtilities
{
  private static readonly string[] CurveNames = new string[28]
  {
    "sect163k1",
    "sect163r1",
    "sect163r2",
    "sect193r1",
    "sect193r2",
    "sect233k1",
    "sect233r1",
    "sect239k1",
    "sect283k1",
    "sect283r1",
    "sect409k1",
    "sect409r1",
    "sect571k1",
    "sect571r1",
    "secp160k1",
    "secp160r1",
    "secp160r2",
    "secp192k1",
    "secp192r1",
    "secp224k1",
    "secp224r1",
    "secp256k1",
    "secp256r1",
    "secp384r1",
    "secp521r1",
    "brainpoolP256r1",
    "brainpoolP384r1",
    "brainpoolP512r1"
  };

  public static void AddSupportedEllipticCurvesExtension(IDictionary extensions, int[] namedCurves)
  {
    extensions[(object) 10] = (object) TlsEccUtilities.CreateSupportedEllipticCurvesExtension(namedCurves);
  }

  public static void AddSupportedPointFormatsExtension(
    IDictionary extensions,
    byte[] ecPointFormats)
  {
    extensions[(object) 11] = (object) TlsEccUtilities.CreateSupportedPointFormatsExtension(ecPointFormats);
  }

  public static int[] GetSupportedEllipticCurvesExtension(IDictionary extensions)
  {
    byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 10);
    return extensionData != null ? TlsEccUtilities.ReadSupportedEllipticCurvesExtension(extensionData) : (int[]) null;
  }

  public static byte[] GetSupportedPointFormatsExtension(IDictionary extensions)
  {
    byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 11);
    return extensionData != null ? TlsEccUtilities.ReadSupportedPointFormatsExtension(extensionData) : (byte[]) null;
  }

  public static byte[] CreateSupportedEllipticCurvesExtension(int[] namedCurves)
  {
    return namedCurves != null && namedCurves.Length >= 1 ? TlsUtilities.EncodeUint16ArrayWithUint16Length(namedCurves) : throw new TlsFatalAlert((byte) 80 /*0x50*/);
  }

  public static byte[] CreateSupportedPointFormatsExtension(byte[] ecPointFormats)
  {
    if (ecPointFormats == null || !Arrays.Contains(ecPointFormats, (byte) 0))
      ecPointFormats = Arrays.Append(ecPointFormats, (byte) 0);
    return TlsUtilities.EncodeUint8ArrayWithUint8Length(ecPointFormats);
  }

  public static int[] ReadSupportedEllipticCurvesExtension(byte[] extensionData)
  {
    MemoryStream memoryStream = extensionData != null ? new MemoryStream(extensionData, false) : throw new ArgumentNullException(nameof (extensionData));
    int num = TlsUtilities.ReadUint16((Stream) memoryStream);
    int[] numArray = num >= 2 && (num & 1) == 0 ? TlsUtilities.ReadUint16Array(num / 2, (Stream) memoryStream) : throw new TlsFatalAlert((byte) 50);
    TlsProtocol.AssertEmpty(memoryStream);
    return numArray;
  }

  public static byte[] ReadSupportedPointFormatsExtension(byte[] extensionData)
  {
    MemoryStream memoryStream = extensionData != null ? new MemoryStream(extensionData, false) : throw new ArgumentNullException(nameof (extensionData));
    int count = (int) TlsUtilities.ReadUint8((Stream) memoryStream);
    byte[] a = count >= 1 ? TlsUtilities.ReadUint8Array(count, (Stream) memoryStream) : throw new TlsFatalAlert((byte) 50);
    TlsProtocol.AssertEmpty(memoryStream);
    return Arrays.Contains(a, (byte) 0) ? a : throw new TlsFatalAlert((byte) 47);
  }

  public static string GetNameOfNamedCurve(int namedCurve)
  {
    return !TlsEccUtilities.IsSupportedNamedCurve(namedCurve) ? (string) null : TlsEccUtilities.CurveNames[namedCurve - 1];
  }

  public static ECDomainParameters GetParametersForNamedCurve(int namedCurve)
  {
    string nameOfNamedCurve = TlsEccUtilities.GetNameOfNamedCurve(namedCurve);
    if (nameOfNamedCurve == null)
      return (ECDomainParameters) null;
    X9ECParameters byName = CustomNamedCurves.GetByName(nameOfNamedCurve);
    if (byName == null)
    {
      byName = ECNamedCurveTable.GetByName(nameOfNamedCurve);
      if (byName == null)
        return (ECDomainParameters) null;
    }
    return new ECDomainParameters(byName.Curve, byName.G, byName.N, byName.H, byName.GetSeed());
  }

  public static bool HasAnySupportedNamedCurves() => TlsEccUtilities.CurveNames.Length != 0;

  public static bool ContainsEccCipherSuites(int[] cipherSuites)
  {
    for (int index = 0; index < cipherSuites.Length; ++index)
    {
      if (TlsEccUtilities.IsEccCipherSuite(cipherSuites[index]))
        return true;
    }
    return false;
  }

  public static bool IsEccCipherSuite(int cipherSuite)
  {
    if (cipherSuite <= 49307)
    {
      if (cipherSuite <= 49211)
      {
        if ((uint) (cipherSuite - 49153) > 24U && (uint) (cipherSuite - 49187) > 24U)
          goto label_8;
      }
      else if ((uint) (cipherSuite - 49266) > 7U && (uint) (cipherSuite - 49286) > 7U && (uint) (cipherSuite - 49306) > 1U)
        goto label_8;
    }
    else if (cipherSuite <= 52393)
    {
      if ((uint) (cipherSuite - 49324) > 3U && (uint) (cipherSuite - 52392) > 1U)
        goto label_8;
    }
    else if (cipherSuite != 52396 && (uint) (cipherSuite - 65282) > 3U && (uint) (cipherSuite - 65300) > 1U)
      goto label_8;
    return true;
label_8:
    return false;
  }

  public static bool AreOnSameCurve(ECDomainParameters a, ECDomainParameters b)
  {
    return a != null && a.Equals((object) b);
  }

  public static bool IsSupportedNamedCurve(int namedCurve)
  {
    return namedCurve > 0 && namedCurve <= TlsEccUtilities.CurveNames.Length;
  }

  public static bool IsCompressionPreferred(byte[] ecPointFormats, byte compressionFormat)
  {
    if (ecPointFormats == null)
      return false;
    for (int index = 0; index < ecPointFormats.Length; ++index)
    {
      byte ecPointFormat = ecPointFormats[index];
      if (ecPointFormat == (byte) 0)
        return false;
      if ((int) ecPointFormat == (int) compressionFormat)
        return true;
    }
    return false;
  }

  public static byte[] SerializeECFieldElement(int fieldSize, BigInteger x)
  {
    return BigIntegers.AsUnsignedByteArray((fieldSize + 7) / 8, x);
  }

  public static byte[] SerializeECPoint(byte[] ecPointFormats, ECPoint point)
  {
    ECCurve curve = point.Curve;
    bool compressed = false;
    if (ECAlgorithms.IsFpCurve(curve))
      compressed = TlsEccUtilities.IsCompressionPreferred(ecPointFormats, (byte) 1);
    else if (ECAlgorithms.IsF2mCurve(curve))
      compressed = TlsEccUtilities.IsCompressionPreferred(ecPointFormats, (byte) 2);
    return point.GetEncoded(compressed);
  }

  public static byte[] SerializeECPublicKey(
    byte[] ecPointFormats,
    ECPublicKeyParameters keyParameters)
  {
    return TlsEccUtilities.SerializeECPoint(ecPointFormats, keyParameters.Q);
  }

  public static BigInteger DeserializeECFieldElement(int fieldSize, byte[] encoding)
  {
    int num = (fieldSize + 7) / 8;
    if (encoding.Length != num)
      throw new TlsFatalAlert((byte) 50);
    return new BigInteger(1, encoding);
  }

  public static ECPoint DeserializeECPoint(byte[] ecPointFormats, ECCurve curve, byte[] encoding)
  {
    if (encoding == null || encoding.Length < 1)
      throw new TlsFatalAlert((byte) 47);
    byte n;
    switch (encoding[0])
    {
      case 2:
      case 3:
        if (ECAlgorithms.IsF2mCurve(curve))
        {
          n = (byte) 2;
          break;
        }
        if (!ECAlgorithms.IsFpCurve(curve))
          throw new TlsFatalAlert((byte) 47);
        n = (byte) 1;
        break;
      case 4:
        n = (byte) 0;
        break;
      default:
        throw new TlsFatalAlert((byte) 47);
    }
    if (n != (byte) 0 && (ecPointFormats == null || !Arrays.Contains(ecPointFormats, n)))
      throw new TlsFatalAlert((byte) 47);
    return curve.DecodePoint(encoding);
  }

  public static ECPublicKeyParameters DeserializeECPublicKey(
    byte[] ecPointFormats,
    ECDomainParameters curve_params,
    byte[] encoding)
  {
    try
    {
      return new ECPublicKeyParameters(TlsEccUtilities.DeserializeECPoint(ecPointFormats, curve_params.Curve, encoding), curve_params);
    }
    catch (Exception ex)
    {
      throw new TlsFatalAlert((byte) 47, ex);
    }
  }

  public static byte[] CalculateECDHBasicAgreement(
    ECPublicKeyParameters publicKey,
    ECPrivateKeyParameters privateKey)
  {
    ECDHBasicAgreement ecdhBasicAgreement = new ECDHBasicAgreement();
    ecdhBasicAgreement.Init((ICipherParameters) privateKey);
    BigInteger agreement = ecdhBasicAgreement.CalculateAgreement((ICipherParameters) publicKey);
    return BigIntegers.AsUnsignedByteArray(ecdhBasicAgreement.GetFieldSize(), agreement);
  }

  public static AsymmetricCipherKeyPair GenerateECKeyPair(
    SecureRandom random,
    ECDomainParameters ecParams)
  {
    ECKeyPairGenerator keyPairGenerator = new ECKeyPairGenerator();
    keyPairGenerator.Init((KeyGenerationParameters) new ECKeyGenerationParameters(ecParams, random));
    return keyPairGenerator.GenerateKeyPair();
  }

  public static ECPrivateKeyParameters GenerateEphemeralClientKeyExchange(
    SecureRandom random,
    byte[] ecPointFormats,
    ECDomainParameters ecParams,
    Stream output)
  {
    AsymmetricCipherKeyPair ecKeyPair = TlsEccUtilities.GenerateECKeyPair(random, ecParams);
    ECPublicKeyParameters publicKeyParameters = (ECPublicKeyParameters) ecKeyPair.Public;
    TlsEccUtilities.WriteECPoint(ecPointFormats, publicKeyParameters.Q, output);
    return (ECPrivateKeyParameters) ecKeyPair.Private;
  }

  internal static ECPrivateKeyParameters GenerateEphemeralServerKeyExchange(
    SecureRandom random,
    int[] namedCurves,
    byte[] ecPointFormats,
    Stream output)
  {
    int namedCurve1 = -1;
    if (namedCurves == null)
    {
      namedCurve1 = 23;
    }
    else
    {
      for (int index = 0; index < namedCurves.Length; ++index)
      {
        int namedCurve2 = namedCurves[index];
        if (NamedCurve.IsValid(namedCurve2) && TlsEccUtilities.IsSupportedNamedCurve(namedCurve2))
        {
          namedCurve1 = namedCurve2;
          break;
        }
      }
    }
    ECDomainParameters domainParameters = (ECDomainParameters) null;
    if (namedCurve1 >= 0)
      domainParameters = TlsEccUtilities.GetParametersForNamedCurve(namedCurve1);
    else if (Arrays.Contains(namedCurves, 65281))
      domainParameters = TlsEccUtilities.GetParametersForNamedCurve(23);
    else if (Arrays.Contains(namedCurves, 65282))
      domainParameters = TlsEccUtilities.GetParametersForNamedCurve(10);
    if (domainParameters == null)
      throw new TlsFatalAlert((byte) 80 /*0x50*/);
    if (namedCurve1 < 0)
      TlsEccUtilities.WriteExplicitECParameters(ecPointFormats, domainParameters, output);
    else
      TlsEccUtilities.WriteNamedECParameters(namedCurve1, output);
    return TlsEccUtilities.GenerateEphemeralClientKeyExchange(random, ecPointFormats, domainParameters, output);
  }

  public static ECPublicKeyParameters ValidateECPublicKey(ECPublicKeyParameters key) => key;

  public static int ReadECExponent(int fieldSize, Stream input)
  {
    BigInteger bigInteger = TlsEccUtilities.ReadECParameter(input);
    if (bigInteger.BitLength < 32 /*0x20*/)
    {
      int intValue = bigInteger.IntValue;
      if (intValue > 0 && intValue < fieldSize)
        return intValue;
    }
    throw new TlsFatalAlert((byte) 47);
  }

  public static BigInteger ReadECFieldElement(int fieldSize, Stream input)
  {
    return TlsEccUtilities.DeserializeECFieldElement(fieldSize, TlsUtilities.ReadOpaque8(input));
  }

  public static BigInteger ReadECParameter(Stream input)
  {
    return new BigInteger(1, TlsUtilities.ReadOpaque8(input));
  }

  public static ECDomainParameters ReadECParameters(
    int[] namedCurves,
    byte[] ecPointFormats,
    Stream input)
  {
    try
    {
      switch (TlsUtilities.ReadUint8(input))
      {
        case 1:
          TlsEccUtilities.CheckNamedCurve(namedCurves, 65281);
          BigInteger q = TlsEccUtilities.ReadECParameter(input);
          BigInteger a1 = TlsEccUtilities.ReadECFieldElement(q.BitLength, input);
          BigInteger b1 = TlsEccUtilities.ReadECFieldElement(q.BitLength, input);
          byte[] encoding1 = TlsUtilities.ReadOpaque8(input);
          BigInteger bigInteger1 = TlsEccUtilities.ReadECParameter(input);
          BigInteger bigInteger2 = TlsEccUtilities.ReadECParameter(input);
          ECCurve curve1 = (ECCurve) new FpCurve(q, a1, b1, bigInteger1, bigInteger2);
          ECPoint g1 = TlsEccUtilities.DeserializeECPoint(ecPointFormats, curve1, encoding1);
          return new ECDomainParameters(curve1, g1, bigInteger1, bigInteger2);
        case 2:
          TlsEccUtilities.CheckNamedCurve(namedCurves, 65282);
          int num1 = TlsUtilities.ReadUint16(input);
          int ecBasisType = (int) TlsUtilities.ReadUint8(input);
          if (!ECBasisType.IsValid((byte) ecBasisType))
            throw new TlsFatalAlert((byte) 47);
          int num2 = TlsEccUtilities.ReadECExponent(num1, input);
          int k2 = -1;
          int k3 = -1;
          if (ecBasisType == 2)
          {
            k2 = TlsEccUtilities.ReadECExponent(num1, input);
            k3 = TlsEccUtilities.ReadECExponent(num1, input);
          }
          BigInteger a2 = TlsEccUtilities.ReadECFieldElement(num1, input);
          BigInteger b2 = TlsEccUtilities.ReadECFieldElement(num1, input);
          byte[] encoding2 = TlsUtilities.ReadOpaque8(input);
          BigInteger bigInteger3 = TlsEccUtilities.ReadECParameter(input);
          BigInteger bigInteger4 = TlsEccUtilities.ReadECParameter(input);
          ECCurve curve2 = ecBasisType == 2 ? (ECCurve) new F2mCurve(num1, num2, k2, k3, a2, b2, bigInteger3, bigInteger4) : (ECCurve) new F2mCurve(num1, num2, a2, b2, bigInteger3, bigInteger4);
          ECPoint g2 = TlsEccUtilities.DeserializeECPoint(ecPointFormats, curve2, encoding2);
          return new ECDomainParameters(curve2, g2, bigInteger3, bigInteger4);
        case 3:
          int namedCurve = TlsUtilities.ReadUint16(input);
          if (!NamedCurve.RefersToASpecificNamedCurve(namedCurve))
            throw new TlsFatalAlert((byte) 47);
          TlsEccUtilities.CheckNamedCurve(namedCurves, namedCurve);
          return TlsEccUtilities.GetParametersForNamedCurve(namedCurve);
        default:
          throw new TlsFatalAlert((byte) 47);
      }
    }
    catch (Exception ex)
    {
      throw new TlsFatalAlert((byte) 47, ex);
    }
  }

  private static void CheckNamedCurve(int[] namedCurves, int namedCurve)
  {
    if (namedCurves != null && !Arrays.Contains(namedCurves, namedCurve))
      throw new TlsFatalAlert((byte) 47);
  }

  public static void WriteECExponent(int k, Stream output)
  {
    TlsEccUtilities.WriteECParameter(BigInteger.ValueOf((long) k), output);
  }

  public static void WriteECFieldElement(ECFieldElement x, Stream output)
  {
    TlsUtilities.WriteOpaque8(x.GetEncoded(), output);
  }

  public static void WriteECFieldElement(int fieldSize, BigInteger x, Stream output)
  {
    TlsUtilities.WriteOpaque8(TlsEccUtilities.SerializeECFieldElement(fieldSize, x), output);
  }

  public static void WriteECParameter(BigInteger x, Stream output)
  {
    TlsUtilities.WriteOpaque8(BigIntegers.AsUnsignedByteArray(x), output);
  }

  public static void WriteExplicitECParameters(
    byte[] ecPointFormats,
    ECDomainParameters ecParameters,
    Stream output)
  {
    ECCurve curve = ecParameters.Curve;
    if (ECAlgorithms.IsFpCurve(curve))
    {
      TlsUtilities.WriteUint8((byte) 1, output);
      TlsEccUtilities.WriteECParameter(curve.Field.Characteristic, output);
    }
    else
    {
      if (!ECAlgorithms.IsF2mCurve(curve))
        throw new ArgumentException("'ecParameters' not a known curve type");
      int[] exponentsPresent = ((IPolynomialExtensionField) curve.Field).MinimalPolynomial.GetExponentsPresent();
      TlsUtilities.WriteUint8((byte) 2, output);
      int i = exponentsPresent[exponentsPresent.Length - 1];
      TlsUtilities.CheckUint16(i);
      TlsUtilities.WriteUint16(i, output);
      if (exponentsPresent.Length == 3)
      {
        TlsUtilities.WriteUint8((byte) 1, output);
        TlsEccUtilities.WriteECExponent(exponentsPresent[1], output);
      }
      else
      {
        if (exponentsPresent.Length != 5)
          throw new ArgumentException("Only trinomial and pentomial curves are supported");
        TlsUtilities.WriteUint8((byte) 2, output);
        TlsEccUtilities.WriteECExponent(exponentsPresent[1], output);
        TlsEccUtilities.WriteECExponent(exponentsPresent[2], output);
        TlsEccUtilities.WriteECExponent(exponentsPresent[3], output);
      }
    }
    TlsEccUtilities.WriteECFieldElement(curve.A, output);
    TlsEccUtilities.WriteECFieldElement(curve.B, output);
    TlsUtilities.WriteOpaque8(TlsEccUtilities.SerializeECPoint(ecPointFormats, ecParameters.G), output);
    TlsEccUtilities.WriteECParameter(ecParameters.N, output);
    TlsEccUtilities.WriteECParameter(ecParameters.H, output);
  }

  public static void WriteECPoint(byte[] ecPointFormats, ECPoint point, Stream output)
  {
    TlsUtilities.WriteOpaque8(TlsEccUtilities.SerializeECPoint(ecPointFormats, point), output);
  }

  public static void WriteNamedECParameters(int namedCurve, Stream output)
  {
    if (!NamedCurve.RefersToASpecificNamedCurve(namedCurve))
      throw new TlsFatalAlert((byte) 80 /*0x50*/);
    TlsUtilities.WriteUint8((byte) 3, output);
    TlsUtilities.CheckUint16(namedCurve);
    TlsUtilities.WriteUint16(namedCurve, output);
  }
}
