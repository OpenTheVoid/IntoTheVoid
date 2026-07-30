// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Generators.ElGamalKeyPairGenerator
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;

#nullable disable
namespace Org.BouncyCastle.Crypto.Generators;

public class ElGamalKeyPairGenerator : IAsymmetricCipherKeyPairGenerator
{
  private ElGamalKeyGenerationParameters param;

  public void Init(KeyGenerationParameters parameters)
  {
    this.param = (ElGamalKeyGenerationParameters) parameters;
  }

  public AsymmetricCipherKeyPair GenerateKeyPair()
  {
    DHKeyGeneratorHelper instance = DHKeyGeneratorHelper.Instance;
    ElGamalParameters parameters = this.param.Parameters;
    DHParameters dhParams = new DHParameters(parameters.P, parameters.G, (BigInteger) null, 0, parameters.L);
    BigInteger x = instance.CalculatePrivate(dhParams, this.param.Random);
    return new AsymmetricCipherKeyPair((AsymmetricKeyParameter) new ElGamalPublicKeyParameters(instance.CalculatePublic(dhParams, x), parameters), (AsymmetricKeyParameter) new ElGamalPrivateKeyParameters(x, parameters));
  }
}
