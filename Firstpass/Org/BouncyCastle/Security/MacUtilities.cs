// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Security.MacUtilities
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Iana;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Paddings;
using Org.BouncyCastle.Utilities;
using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Security;

public sealed class MacUtilities
{
  private static readonly IDictionary algorithms = Platform.CreateHashtable();

  private MacUtilities()
  {
  }

  static MacUtilities()
  {
    MacUtilities.algorithms[(object) IanaObjectIdentifiers.HmacMD5.Id] = (object) "HMAC-MD5";
    MacUtilities.algorithms[(object) IanaObjectIdentifiers.HmacRipeMD160.Id] = (object) "HMAC-RIPEMD160";
    MacUtilities.algorithms[(object) IanaObjectIdentifiers.HmacSha1.Id] = (object) "HMAC-SHA1";
    MacUtilities.algorithms[(object) IanaObjectIdentifiers.HmacTiger.Id] = (object) "HMAC-TIGER";
    MacUtilities.algorithms[(object) PkcsObjectIdentifiers.IdHmacWithSha1.Id] = (object) "HMAC-SHA1";
    MacUtilities.algorithms[(object) PkcsObjectIdentifiers.IdHmacWithSha224.Id] = (object) "HMAC-SHA224";
    MacUtilities.algorithms[(object) PkcsObjectIdentifiers.IdHmacWithSha256.Id] = (object) "HMAC-SHA256";
    MacUtilities.algorithms[(object) PkcsObjectIdentifiers.IdHmacWithSha384.Id] = (object) "HMAC-SHA384";
    MacUtilities.algorithms[(object) PkcsObjectIdentifiers.IdHmacWithSha512.Id] = (object) "HMAC-SHA512";
    MacUtilities.algorithms[(object) "DES"] = (object) "DESMAC";
    MacUtilities.algorithms[(object) "DES/CFB8"] = (object) "DESMAC/CFB8";
    MacUtilities.algorithms[(object) "DES64"] = (object) "DESMAC64";
    MacUtilities.algorithms[(object) "DESEDE"] = (object) "DESEDEMAC";
    MacUtilities.algorithms[(object) PkcsObjectIdentifiers.DesEde3Cbc.Id] = (object) "DESEDEMAC";
    MacUtilities.algorithms[(object) "DESEDE/CFB8"] = (object) "DESEDEMAC/CFB8";
    MacUtilities.algorithms[(object) "DESISO9797MAC"] = (object) "DESWITHISO9797";
    MacUtilities.algorithms[(object) "DESEDE64"] = (object) "DESEDEMAC64";
    MacUtilities.algorithms[(object) "DESEDE64WITHISO7816-4PADDING"] = (object) "DESEDEMAC64WITHISO7816-4PADDING";
    MacUtilities.algorithms[(object) "DESEDEISO9797ALG1MACWITHISO7816-4PADDING"] = (object) "DESEDEMAC64WITHISO7816-4PADDING";
    MacUtilities.algorithms[(object) "DESEDEISO9797ALG1WITHISO7816-4PADDING"] = (object) "DESEDEMAC64WITHISO7816-4PADDING";
    MacUtilities.algorithms[(object) "ISO9797ALG3"] = (object) "ISO9797ALG3MAC";
    MacUtilities.algorithms[(object) "ISO9797ALG3MACWITHISO7816-4PADDING"] = (object) "ISO9797ALG3WITHISO7816-4PADDING";
    MacUtilities.algorithms[(object) "SKIPJACK"] = (object) "SKIPJACKMAC";
    MacUtilities.algorithms[(object) "SKIPJACK/CFB8"] = (object) "SKIPJACKMAC/CFB8";
    MacUtilities.algorithms[(object) "IDEA"] = (object) "IDEAMAC";
    MacUtilities.algorithms[(object) "IDEA/CFB8"] = (object) "IDEAMAC/CFB8";
    MacUtilities.algorithms[(object) "RC2"] = (object) "RC2MAC";
    MacUtilities.algorithms[(object) "RC2/CFB8"] = (object) "RC2MAC/CFB8";
    MacUtilities.algorithms[(object) "RC5"] = (object) "RC5MAC";
    MacUtilities.algorithms[(object) "RC5/CFB8"] = (object) "RC5MAC/CFB8";
    MacUtilities.algorithms[(object) "GOST28147"] = (object) "GOST28147MAC";
    MacUtilities.algorithms[(object) "VMPC"] = (object) "VMPCMAC";
    MacUtilities.algorithms[(object) "VMPC-MAC"] = (object) "VMPCMAC";
    MacUtilities.algorithms[(object) "SIPHASH"] = (object) "SIPHASH-2-4";
    MacUtilities.algorithms[(object) "PBEWITHHMACSHA"] = (object) "PBEWITHHMACSHA1";
    MacUtilities.algorithms[(object) "1.3.14.3.2.26"] = (object) "PBEWITHHMACSHA1";
  }

  public static IMac GetMac(DerObjectIdentifier id) => MacUtilities.GetMac(id.Id);

  public static IMac GetMac(string algorithm)
  {
    string upperInvariant = Platform.ToUpperInvariant(algorithm);
    string source = (string) MacUtilities.algorithms[(object) upperInvariant] ?? upperInvariant;
    if (Platform.StartsWith(source, "PBEWITH"))
      source = source.Substring("PBEWITH".Length);
    if (Platform.StartsWith(source, "HMAC"))
      return (IMac) new HMac(DigestUtilities.GetDigest(Platform.StartsWith(source, "HMAC-") || Platform.StartsWith(source, "HMAC/") ? source.Substring(5) : source.Substring(4)));
    switch (source)
    {
      case "AESCMAC":
        return (IMac) new CMac((IBlockCipher) new AesFastEngine());
      case "DESMAC":
        return (IMac) new CbcBlockCipherMac((IBlockCipher) new DesEngine());
      case "DESMAC/CFB8":
        return (IMac) new CfbBlockCipherMac((IBlockCipher) new DesEngine());
      case "DESMAC64":
        return (IMac) new CbcBlockCipherMac((IBlockCipher) new DesEngine(), 64 /*0x40*/);
      case "DESEDECMAC":
        return (IMac) new CMac((IBlockCipher) new DesEdeEngine());
      case "DESEDEMAC":
        return (IMac) new CbcBlockCipherMac((IBlockCipher) new DesEdeEngine());
      case "DESEDEMAC/CFB8":
        return (IMac) new CfbBlockCipherMac((IBlockCipher) new DesEdeEngine());
      case "DESEDEMAC64":
        return (IMac) new CbcBlockCipherMac((IBlockCipher) new DesEdeEngine(), 64 /*0x40*/);
      case "DESEDEMAC64WITHISO7816-4PADDING":
        return (IMac) new CbcBlockCipherMac((IBlockCipher) new DesEdeEngine(), 64 /*0x40*/, (IBlockCipherPadding) new ISO7816d4Padding());
      case "DESWITHISO9797":
      case "ISO9797ALG3MAC":
        return (IMac) new ISO9797Alg3Mac((IBlockCipher) new DesEngine());
      case "ISO9797ALG3WITHISO7816-4PADDING":
        return (IMac) new ISO9797Alg3Mac((IBlockCipher) new DesEngine(), (IBlockCipherPadding) new ISO7816d4Padding());
      case "SKIPJACKMAC":
        return (IMac) new CbcBlockCipherMac((IBlockCipher) new SkipjackEngine());
      case "SKIPJACKMAC/CFB8":
        return (IMac) new CfbBlockCipherMac((IBlockCipher) new SkipjackEngine());
      case "IDEAMAC":
        return (IMac) new CbcBlockCipherMac((IBlockCipher) new IdeaEngine());
      case "IDEAMAC/CFB8":
        return (IMac) new CfbBlockCipherMac((IBlockCipher) new IdeaEngine());
      case "RC2MAC":
        return (IMac) new CbcBlockCipherMac((IBlockCipher) new RC2Engine());
      case "RC2MAC/CFB8":
        return (IMac) new CfbBlockCipherMac((IBlockCipher) new RC2Engine());
      case "RC5MAC":
        return (IMac) new CbcBlockCipherMac((IBlockCipher) new RC532Engine());
      case "RC5MAC/CFB8":
        return (IMac) new CfbBlockCipherMac((IBlockCipher) new RC532Engine());
      case "GOST28147MAC":
        return (IMac) new Gost28147Mac();
      case "VMPCMAC":
        return (IMac) new VmpcMac();
      case "SIPHASH-2-4":
        return (IMac) new SipHash();
      default:
        throw new SecurityUtilityException($"Mac {source} not recognised.");
    }
  }

  public static string GetAlgorithmName(DerObjectIdentifier oid)
  {
    return (string) MacUtilities.algorithms[(object) oid.Id];
  }

  public static byte[] CalculateMac(string algorithm, ICipherParameters cp, byte[] input)
  {
    IMac mac = MacUtilities.GetMac(algorithm);
    mac.Init(cp);
    mac.BlockUpdate(input, 0, input.Length);
    return MacUtilities.DoFinal(mac);
  }

  public static byte[] DoFinal(IMac mac)
  {
    byte[] output = new byte[mac.GetMacSize()];
    mac.DoFinal(output, 0);
    return output;
  }

  public static byte[] DoFinal(IMac mac, byte[] input)
  {
    mac.BlockUpdate(input, 0, input.Length);
    return MacUtilities.DoFinal(mac);
  }
}
