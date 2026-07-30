// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Generators.DHBasicKeyPairGenerator
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;

#nullable disable
namespace Org.BouncyCastle.Crypto.Generators;

public class DHBasicKeyPairGenerator : IAsymmetricCipherKeyPairGenerator
{
  private DHKeyGenerationParameters param;

  public virtual void Init(KeyGenerationParameters parameters)
  {
    this.param = (DHKeyGenerationParameters) parameters;
  }

  public virtual AsymmetricCipherKeyPair GenerateKeyPair()
  {
    DHKeyGeneratorHelper instance = DHKeyGeneratorHelper.Instance;
    DHParameters parameters = this.param.Parameters;
    BigInteger x = instance.CalculatePrivate(parameters, this.param.Random);
    return new AsymmetricCipherKeyPair((AsymmetricKeyParameter) new DHPublicKeyParameters(instance.CalculatePublic(parameters, x), parameters), (AsymmetricKeyParameter) new DHPrivateKeyParameters(x, parameters));
  }
}
