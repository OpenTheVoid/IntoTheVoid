// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Operators.Asn1VerifierFactory
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Security;

#nullable disable
namespace Org.BouncyCastle.Crypto.Operators;

public class Asn1VerifierFactory : IVerifierFactory
{
  private readonly AlgorithmIdentifier algID;
  private readonly AsymmetricKeyParameter publicKey;

  public Asn1VerifierFactory(string algorithm, AsymmetricKeyParameter publicKey)
  {
    DerObjectIdentifier algorithmOid = X509Utilities.GetAlgorithmOid(algorithm);
    this.publicKey = publicKey;
    this.algID = X509Utilities.GetSigAlgID(algorithmOid, algorithm);
  }

  public Asn1VerifierFactory(AlgorithmIdentifier algorithm, AsymmetricKeyParameter publicKey)
  {
    this.publicKey = publicKey;
    this.algID = algorithm;
  }

  public object AlgorithmDetails => (object) this.algID;

  public IStreamCalculator CreateCalculator()
  {
    ISigner signer = SignerUtilities.GetSigner(X509Utilities.GetSignatureName(this.algID));
    signer.Init(false, (ICipherParameters) this.publicKey);
    return (IStreamCalculator) new VerifierCalculator(signer);
  }
}
