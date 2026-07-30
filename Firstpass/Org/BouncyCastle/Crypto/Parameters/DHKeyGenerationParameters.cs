// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.DHKeyGenerationParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Security;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class DHKeyGenerationParameters : KeyGenerationParameters
{
  private readonly DHParameters parameters;

  public DHKeyGenerationParameters(SecureRandom random, DHParameters parameters)
    : base(random, DHKeyGenerationParameters.GetStrength(parameters))
  {
    this.parameters = parameters;
  }

  public DHParameters Parameters => this.parameters;

  internal static int GetStrength(DHParameters parameters)
  {
    return parameters.L == 0 ? parameters.P.BitLength : parameters.L;
  }
}
