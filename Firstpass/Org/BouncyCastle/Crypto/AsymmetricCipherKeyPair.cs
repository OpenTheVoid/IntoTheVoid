// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.AsymmetricCipherKeyPair
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Crypto;

public class AsymmetricCipherKeyPair
{
  private readonly AsymmetricKeyParameter publicParameter;
  private readonly AsymmetricKeyParameter privateParameter;

  public AsymmetricCipherKeyPair(
    AsymmetricKeyParameter publicParameter,
    AsymmetricKeyParameter privateParameter)
  {
    if (publicParameter.IsPrivate)
      throw new ArgumentException("Expected a public key", nameof (publicParameter));
    if (!privateParameter.IsPrivate)
      throw new ArgumentException("Expected a private key", nameof (privateParameter));
    this.publicParameter = publicParameter;
    this.privateParameter = privateParameter;
  }

  public AsymmetricKeyParameter Public => this.publicParameter;

  public AsymmetricKeyParameter Private => this.privateParameter;
}
