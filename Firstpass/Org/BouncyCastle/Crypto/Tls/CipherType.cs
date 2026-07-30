// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.CipherType
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public abstract class CipherType
{
  public const int stream = 0;
  public const int block = 1;
  public const int aead = 2;
}
