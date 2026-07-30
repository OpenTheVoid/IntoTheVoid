// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Operators.Asn1VerifierFactoryProvider
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1.X509;
using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Crypto.Operators;

public class Asn1VerifierFactoryProvider : IVerifierFactoryProvider
{
  private readonly AsymmetricKeyParameter publicKey;

  public Asn1VerifierFactoryProvider(AsymmetricKeyParameter publicKey)
  {
    this.publicKey = publicKey;
  }

  public IVerifierFactory CreateVerifierFactory(object algorithmDetails)
  {
    return (IVerifierFactory) new Asn1VerifierFactory((AlgorithmIdentifier) algorithmDetails, this.publicKey);
  }

  public IEnumerable SignatureAlgNames => X509Utilities.GetAlgNames();
}
