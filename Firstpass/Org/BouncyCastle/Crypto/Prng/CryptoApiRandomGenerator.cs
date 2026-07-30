// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Prng.CryptoApiRandomGenerator
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Security.Cryptography;

#nullable disable
namespace Org.BouncyCastle.Crypto.Prng;

public class CryptoApiRandomGenerator : IRandomGenerator
{
  private readonly RandomNumberGenerator rndProv;

  public CryptoApiRandomGenerator()
    : this((RandomNumberGenerator) new RNGCryptoServiceProvider())
  {
  }

  public CryptoApiRandomGenerator(RandomNumberGenerator rng) => this.rndProv = rng;

  public virtual void AddSeedMaterial(byte[] seed)
  {
  }

  public virtual void AddSeedMaterial(long seed)
  {
  }

  public virtual void NextBytes(byte[] bytes) => this.rndProv.GetBytes(bytes);

  public virtual void NextBytes(byte[] bytes, int start, int len)
  {
    if (start < 0)
      throw new ArgumentException("Start offset cannot be negative", nameof (start));
    if (bytes.Length < start + len)
      throw new ArgumentException("Byte array too small for requested offset and length");
    if (bytes.Length == len && start == 0)
    {
      this.NextBytes(bytes);
    }
    else
    {
      byte[] numArray = new byte[len];
      this.NextBytes(numArray);
      Array.Copy((Array) numArray, 0, (Array) bytes, start, len);
    }
  }
}
