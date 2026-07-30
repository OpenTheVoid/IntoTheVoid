// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.CipherKeyGenerator
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Security;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto;

public class CipherKeyGenerator
{
  protected internal SecureRandom random;
  protected internal int strength;
  private bool uninitialised = true;
  private int defaultStrength;

  public CipherKeyGenerator()
  {
  }

  internal CipherKeyGenerator(int defaultStrength)
  {
    this.defaultStrength = defaultStrength >= 1 ? defaultStrength : throw new ArgumentException("strength must be a positive value", nameof (defaultStrength));
  }

  public int DefaultStrength => this.defaultStrength;

  public void Init(KeyGenerationParameters parameters)
  {
    if (parameters == null)
      throw new ArgumentNullException(nameof (parameters));
    this.uninitialised = false;
    this.engineInit(parameters);
  }

  protected virtual void engineInit(KeyGenerationParameters parameters)
  {
    this.random = parameters.Random;
    this.strength = (parameters.Strength + 7) / 8;
  }

  public byte[] GenerateKey()
  {
    if (this.uninitialised)
    {
      if (this.defaultStrength < 1)
        throw new InvalidOperationException("Generator has not been initialised");
      this.uninitialised = false;
      this.engineInit(new KeyGenerationParameters(new SecureRandom(), this.defaultStrength));
    }
    return this.engineGenerateKey();
  }

  protected virtual byte[] engineGenerateKey()
  {
    return SecureRandom.GetNextBytes(this.random, this.strength);
  }
}
