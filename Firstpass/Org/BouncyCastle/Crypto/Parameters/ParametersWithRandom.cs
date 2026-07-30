// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.ParametersWithRandom
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Security;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class ParametersWithRandom : ICipherParameters
{
  private readonly ICipherParameters parameters;
  private readonly SecureRandom random;

  public ParametersWithRandom(ICipherParameters parameters, SecureRandom random)
  {
    if (parameters == null)
      throw new ArgumentNullException(nameof (parameters));
    if (random == null)
      throw new ArgumentNullException(nameof (random));
    this.parameters = parameters;
    this.random = random;
  }

  public ParametersWithRandom(ICipherParameters parameters)
    : this(parameters, new SecureRandom())
  {
  }

  [Obsolete("Use Random property instead")]
  public SecureRandom GetRandom() => this.Random;

  public SecureRandom Random => this.random;

  public ICipherParameters Parameters => this.parameters;
}
