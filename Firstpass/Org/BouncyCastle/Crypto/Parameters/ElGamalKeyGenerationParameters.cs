// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.ElGamalKeyGenerationParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Security;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class ElGamalKeyGenerationParameters : KeyGenerationParameters
{
  private readonly ElGamalParameters parameters;

  public ElGamalKeyGenerationParameters(SecureRandom random, ElGamalParameters parameters)
    : base(random, ElGamalKeyGenerationParameters.GetStrength(parameters))
  {
    this.parameters = parameters;
  }

  public ElGamalParameters Parameters => this.parameters;

  internal static int GetStrength(ElGamalParameters parameters)
  {
    return parameters.L == 0 ? parameters.P.BitLength : parameters.L;
  }
}
