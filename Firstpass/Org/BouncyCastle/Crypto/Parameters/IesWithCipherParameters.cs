// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.IesWithCipherParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class IesWithCipherParameters : IesParameters
{
  private int cipherKeySize;

  public IesWithCipherParameters(
    byte[] derivation,
    byte[] encoding,
    int macKeySize,
    int cipherKeySize)
    : base(derivation, encoding, macKeySize)
  {
    this.cipherKeySize = cipherKeySize;
  }

  public int CipherKeySize => this.cipherKeySize;
}
