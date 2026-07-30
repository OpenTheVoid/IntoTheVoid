// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Signers.RsaDigestSigner
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.TeleTrust;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Encodings;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Crypto.Signers;

public class RsaDigestSigner : ISigner
{
  private readonly IAsymmetricBlockCipher rsaEngine = (IAsymmetricBlockCipher) new Pkcs1Encoding((IAsymmetricBlockCipher) new RsaBlindedEngine());
  private readonly AlgorithmIdentifier algId;
  private readonly IDigest digest;
  private bool forSigning;
  private static readonly IDictionary oidMap = Platform.CreateHashtable();

  static RsaDigestSigner()
  {
    RsaDigestSigner.oidMap[(object) "RIPEMD128"] = (object) TeleTrusTObjectIdentifiers.RipeMD128;
    RsaDigestSigner.oidMap[(object) "RIPEMD160"] = (object) TeleTrusTObjectIdentifiers.RipeMD160;
    RsaDigestSigner.oidMap[(object) "RIPEMD256"] = (object) TeleTrusTObjectIdentifiers.RipeMD256;
    RsaDigestSigner.oidMap[(object) "SHA-1"] = (object) X509ObjectIdentifiers.IdSha1;
    RsaDigestSigner.oidMap[(object) "SHA-224"] = (object) NistObjectIdentifiers.IdSha224;
    RsaDigestSigner.oidMap[(object) "SHA-256"] = (object) NistObjectIdentifiers.IdSha256;
    RsaDigestSigner.oidMap[(object) "SHA-384"] = (object) NistObjectIdentifiers.IdSha384;
    RsaDigestSigner.oidMap[(object) "SHA-512"] = (object) NistObjectIdentifiers.IdSha512;
    RsaDigestSigner.oidMap[(object) "MD2"] = (object) PkcsObjectIdentifiers.MD2;
    RsaDigestSigner.oidMap[(object) "MD4"] = (object) PkcsObjectIdentifiers.MD4;
    RsaDigestSigner.oidMap[(object) "MD5"] = (object) PkcsObjectIdentifiers.MD5;
  }

  public RsaDigestSigner(IDigest digest)
    : this(digest, (DerObjectIdentifier) RsaDigestSigner.oidMap[(object) digest.AlgorithmName])
  {
  }

  public RsaDigestSigner(IDigest digest, DerObjectIdentifier digestOid)
    : this(digest, new AlgorithmIdentifier(digestOid, (Asn1Encodable) DerNull.Instance))
  {
  }

  public RsaDigestSigner(IDigest digest, AlgorithmIdentifier algId)
  {
    this.digest = digest;
    this.algId = algId;
  }

  public virtual string AlgorithmName => this.digest.AlgorithmName + "withRSA";

  public virtual void Init(bool forSigning, ICipherParameters parameters)
  {
    this.forSigning = forSigning;
    AsymmetricKeyParameter asymmetricKeyParameter = !(parameters is ParametersWithRandom) ? (AsymmetricKeyParameter) parameters : (AsymmetricKeyParameter) ((ParametersWithRandom) parameters).Parameters;
    if (forSigning && !asymmetricKeyParameter.IsPrivate)
      throw new InvalidKeyException("Signing requires private key.");
    if (!forSigning && asymmetricKeyParameter.IsPrivate)
      throw new InvalidKeyException("Verification requires public key.");
    this.Reset();
    this.rsaEngine.Init(forSigning, parameters);
  }

  public virtual void Update(byte input) => this.digest.Update(input);

  public virtual void BlockUpdate(byte[] input, int inOff, int length)
  {
    this.digest.BlockUpdate(input, inOff, length);
  }

  public virtual byte[] GenerateSignature()
  {
    if (!this.forSigning)
      throw new InvalidOperationException("RsaDigestSigner not initialised for signature generation.");
    byte[] numArray = new byte[this.digest.GetDigestSize()];
    this.digest.DoFinal(numArray, 0);
    byte[] inBuf = this.DerEncode(numArray);
    return this.rsaEngine.ProcessBlock(inBuf, 0, inBuf.Length);
  }

  public virtual bool VerifySignature(byte[] signature)
  {
    if (this.forSigning)
      throw new InvalidOperationException("RsaDigestSigner not initialised for verification");
    byte[] numArray = new byte[this.digest.GetDigestSize()];
    this.digest.DoFinal(numArray, 0);
    byte[] a;
    byte[] b;
    try
    {
      a = this.rsaEngine.ProcessBlock(signature, 0, signature.Length);
      b = this.DerEncode(numArray);
    }
    catch (Exception ex)
    {
      return false;
    }
    if (a.Length == b.Length)
      return Arrays.ConstantTimeAreEqual(a, b);
    if (a.Length != b.Length - 2)
      return false;
    int num1 = a.Length - numArray.Length - 2;
    int num2 = b.Length - numArray.Length - 2;
    b[1] -= (byte) 2;
    b[3] -= (byte) 2;
    int num3 = 0;
    for (int index = 0; index < numArray.Length; ++index)
      num3 |= (int) a[num1 + index] ^ (int) b[num2 + index];
    for (int index = 0; index < num1; ++index)
      num3 |= (int) a[index] ^ (int) b[index];
    return num3 == 0;
  }

  public virtual void Reset() => this.digest.Reset();

  private byte[] DerEncode(byte[] hash)
  {
    return this.algId == null ? hash : new DigestInfo(this.algId, hash).GetDerEncoded();
  }
}
