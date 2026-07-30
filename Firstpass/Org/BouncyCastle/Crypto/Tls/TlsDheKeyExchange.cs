// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsDheKeyExchange
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities.IO;
using System.Collections;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class TlsDheKeyExchange(
  int keyExchange,
  IList supportedSignatureAlgorithms,
  DHParameters dhParameters) : TlsDHKeyExchange(keyExchange, supportedSignatureAlgorithms, dhParameters)
{
  protected TlsSignerCredentials mServerCredentials;

  public override void ProcessServerCredentials(TlsCredentials serverCredentials)
  {
    if (!(serverCredentials is TlsSignerCredentials))
      throw new TlsFatalAlert((byte) 80 /*0x50*/);
    this.ProcessServerCertificate(serverCredentials.Certificate);
    this.mServerCredentials = (TlsSignerCredentials) serverCredentials;
  }

  public override byte[] GenerateServerKeyExchange()
  {
    if (this.mDHParameters == null)
      throw new TlsFatalAlert((byte) 80 /*0x50*/);
    DigestInputBuffer output = new DigestInputBuffer();
    this.mDHAgreePrivateKey = TlsDHUtilities.GenerateEphemeralServerKeyExchange(this.mContext.SecureRandom, this.mDHParameters, (Stream) output);
    SignatureAndHashAlgorithm andHashAlgorithm = TlsUtilities.GetSignatureAndHashAlgorithm(this.mContext, this.mServerCredentials);
    IDigest hash = TlsUtilities.CreateHash(andHashAlgorithm);
    SecurityParameters securityParameters = this.mContext.SecurityParameters;
    hash.BlockUpdate(securityParameters.clientRandom, 0, securityParameters.clientRandom.Length);
    hash.BlockUpdate(securityParameters.serverRandom, 0, securityParameters.serverRandom.Length);
    output.UpdateDigest(hash);
    new DigitallySigned(andHashAlgorithm, this.mServerCredentials.GenerateCertificateSignature(DigestUtilities.DoFinal(hash))).Encode((Stream) output);
    return output.ToArray();
  }

  public override void ProcessServerKeyExchange(Stream input)
  {
    SecurityParameters securityParameters = this.mContext.SecurityParameters;
    SignerInputBuffer tee = new SignerInputBuffer();
    ServerDHParams serverDhParams = ServerDHParams.Parse((Stream) new TeeInputStream(input, (Stream) tee));
    DigitallySigned signature = this.ParseSignature(input);
    ISigner s = this.InitVerifyer(this.mTlsSigner, signature.Algorithm, securityParameters);
    tee.UpdateSigner(s);
    if (!s.VerifySignature(signature.Signature))
      throw new TlsFatalAlert((byte) 51);
    this.mDHAgreePublicKey = TlsDHUtilities.ValidateDHPublicKey(serverDhParams.PublicKey);
    this.mDHParameters = this.ValidateDHParameters(this.mDHAgreePublicKey.Parameters);
  }

  protected virtual ISigner InitVerifyer(
    TlsSigner tlsSigner,
    SignatureAndHashAlgorithm algorithm,
    SecurityParameters securityParameters)
  {
    ISigner verifyer = tlsSigner.CreateVerifyer(algorithm, this.mServerPublicKey);
    verifyer.BlockUpdate(securityParameters.clientRandom, 0, securityParameters.clientRandom.Length);
    verifyer.BlockUpdate(securityParameters.serverRandom, 0, securityParameters.serverRandom.Length);
    return verifyer;
  }
}
