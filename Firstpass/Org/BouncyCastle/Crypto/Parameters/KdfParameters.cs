// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.KdfParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class KdfParameters : IDerivationParameters
{
  private byte[] iv;
  private byte[] shared;

  public KdfParameters(byte[] shared, byte[] iv)
  {
    this.shared = shared;
    this.iv = iv;
  }

  public byte[] GetSharedSecret() => this.shared;

  public byte[] GetIV() => this.iv;
}
