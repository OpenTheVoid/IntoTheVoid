// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.AeadParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class AeadParameters : ICipherParameters
{
  private readonly byte[] associatedText;
  private readonly byte[] nonce;
  private readonly KeyParameter key;
  private readonly int macSize;

  public AeadParameters(KeyParameter key, int macSize, byte[] nonce)
    : this(key, macSize, nonce, (byte[]) null)
  {
  }

  public AeadParameters(KeyParameter key, int macSize, byte[] nonce, byte[] associatedText)
  {
    this.key = key;
    this.nonce = nonce;
    this.macSize = macSize;
    this.associatedText = associatedText;
  }

  public virtual KeyParameter Key => this.key;

  public virtual int MacSize => this.macSize;

  public virtual byte[] GetAssociatedText() => this.associatedText;

  public virtual byte[] GetNonce() => this.nonce;
}
