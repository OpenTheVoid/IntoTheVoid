// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.ECKeyGenerationParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Security;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class ECKeyGenerationParameters : KeyGenerationParameters
{
  private readonly ECDomainParameters domainParams;
  private readonly DerObjectIdentifier publicKeyParamSet;

  public ECKeyGenerationParameters(ECDomainParameters domainParameters, SecureRandom random)
    : base(random, domainParameters.N.BitLength)
  {
    this.domainParams = domainParameters;
  }

  public ECKeyGenerationParameters(DerObjectIdentifier publicKeyParamSet, SecureRandom random)
    : this(ECKeyParameters.LookupParameters(publicKeyParamSet), random)
  {
    this.publicKeyParamSet = publicKeyParamSet;
  }

  public ECDomainParameters DomainParameters => this.domainParams;

  public DerObjectIdentifier PublicKeyParamSet => this.publicKeyParamSet;
}
