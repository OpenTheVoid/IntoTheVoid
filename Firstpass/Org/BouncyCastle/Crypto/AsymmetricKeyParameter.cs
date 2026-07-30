// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.AsymmetricKeyParameter
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto;

public abstract class AsymmetricKeyParameter : ICipherParameters
{
  private readonly bool privateKey;

  protected AsymmetricKeyParameter(bool privateKey) => this.privateKey = privateKey;

  public bool IsPrivate => this.privateKey;

  public override bool Equals(object obj)
  {
    return obj is AsymmetricKeyParameter other && this.Equals(other);
  }

  protected bool Equals(AsymmetricKeyParameter other) => this.privateKey == other.privateKey;

  public override int GetHashCode() => this.privateKey.GetHashCode();
}
