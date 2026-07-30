// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsRsaUtilities
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Encodings;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;
using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public abstract class TlsRsaUtilities
{
  public static byte[] GenerateEncryptedPreMasterSecret(
    TlsContext context,
    RsaKeyParameters rsaServerPublicKey,
    Stream output)
  {
    byte[] encryptedPreMasterSecret = new byte[48 /*0x30*/];
    context.SecureRandom.NextBytes(encryptedPreMasterSecret);
    TlsUtilities.WriteVersion(context.ClientVersion, encryptedPreMasterSecret, 0);
    Pkcs1Encoding pkcs1Encoding = new Pkcs1Encoding((IAsymmetricBlockCipher) new RsaBlindedEngine());
    pkcs1Encoding.Init(true, (ICipherParameters) new ParametersWithRandom((ICipherParameters) rsaServerPublicKey, context.SecureRandom));
    try
    {
      byte[] numArray = pkcs1Encoding.ProcessBlock(encryptedPreMasterSecret, 0, encryptedPreMasterSecret.Length);
      if (TlsUtilities.IsSsl(context))
        output.Write(numArray, 0, numArray.Length);
      else
        TlsUtilities.WriteOpaque16(numArray, output);
    }
    catch (InvalidCipherTextException ex)
    {
      throw new TlsFatalAlert((byte) 80 /*0x50*/, (Exception) ex);
    }
    return encryptedPreMasterSecret;
  }

  public static byte[] SafeDecryptPreMasterSecret(
    TlsContext context,
    RsaKeyParameters rsaServerPrivateKey,
    byte[] encryptedPreMasterSecret)
  {
    ProtocolVersion clientVersion = context.ClientVersion;
    bool flag = false;
    byte[] numArray1 = new byte[48 /*0x30*/];
    context.SecureRandom.NextBytes(numArray1);
    byte[] numArray2 = Arrays.Clone(numArray1);
    try
    {
      Pkcs1Encoding pkcs1Encoding = new Pkcs1Encoding((IAsymmetricBlockCipher) new RsaBlindedEngine(), numArray1);
      pkcs1Encoding.Init(false, (ICipherParameters) new ParametersWithRandom((ICipherParameters) rsaServerPrivateKey, context.SecureRandom));
      numArray2 = pkcs1Encoding.ProcessBlock(encryptedPreMasterSecret, 0, encryptedPreMasterSecret.Length);
    }
    catch (Exception ex)
    {
    }
    if (!flag || !clientVersion.IsEqualOrEarlierVersionOf(ProtocolVersion.TLSv10))
    {
      int num1 = clientVersion.MajorVersion ^ (int) numArray2[0] & (int) byte.MaxValue | clientVersion.MinorVersion ^ (int) numArray2[1] & (int) byte.MaxValue;
      int num2 = num1 | num1 >> 1;
      int num3 = num2 | num2 >> 2;
      int num4 = ~(((num3 | num3 >> 4) & 1) - 1);
      for (int index = 0; index < 48 /*0x30*/; ++index)
        numArray2[index] = (byte) ((int) numArray2[index] & ~num4 | (int) numArray1[index] & num4);
    }
    return numArray2;
  }
}
