// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.KeyGenerationParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Security;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto;

public class KeyGenerationParameters
{
  private SecureRandom random;
  private int strength;

  public KeyGenerationParameters(SecureRandom random, int strength)
  {
    if (random == null)
      throw new ArgumentNullException(nameof (random));
    if (strength < 1)
      throw new ArgumentException("strength must be a positive value", nameof (strength));
    this.random = random;
    this.strength = strength;
  }

  public SecureRandom Random => this.random;

  public int Strength => this.strength;
}
