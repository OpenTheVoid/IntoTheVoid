// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.DsaKeyGenerationParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Security;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class DsaKeyGenerationParameters : KeyGenerationParameters
{
  private readonly DsaParameters parameters;

  public DsaKeyGenerationParameters(SecureRandom random, DsaParameters parameters)
    : base(random, parameters.P.BitLength - 1)
  {
    this.parameters = parameters;
  }

  public DsaParameters Parameters => this.parameters;
}
