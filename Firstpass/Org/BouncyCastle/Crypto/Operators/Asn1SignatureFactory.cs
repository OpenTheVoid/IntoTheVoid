// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Operators.Asn1SignatureFactory
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Crypto.Operators;

public class Asn1SignatureFactory : ISignatureFactory
{
  private readonly AlgorithmIdentifier algID;
  private readonly string algorithm;
  private readonly AsymmetricKeyParameter privateKey;
  private readonly SecureRandom random;

  public Asn1SignatureFactory(string algorithm, AsymmetricKeyParameter privateKey)
    : this(algorithm, privateKey, (SecureRandom) null)
  {
  }

  public Asn1SignatureFactory(
    string algorithm,
    AsymmetricKeyParameter privateKey,
    SecureRandom random)
  {
    DerObjectIdentifier algorithmOid = X509Utilities.GetAlgorithmOid(algorithm);
    this.algorithm = algorithm;
    this.privateKey = privateKey;
    this.random = random;
    this.algID = X509Utilities.GetSigAlgID(algorithmOid, algorithm);
  }

  public object AlgorithmDetails => (object) this.algID;

  public IStreamCalculator CreateCalculator()
  {
    ISigner signer = SignerUtilities.GetSigner(this.algorithm);
    if (this.random != null)
      signer.Init(true, (ICipherParameters) new ParametersWithRandom((ICipherParameters) this.privateKey, this.random));
    else
      signer.Init(true, (ICipherParameters) this.privateKey);
    return (IStreamCalculator) new SigCalculator(signer);
  }

  public static IEnumerable SignatureAlgNames => X509Utilities.GetAlgNames();
}
