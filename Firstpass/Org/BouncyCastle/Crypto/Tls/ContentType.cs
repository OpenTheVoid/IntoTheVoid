// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.ContentType
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public abstract class ContentType
{
  public const byte change_cipher_spec = 20;
  public const byte alert = 21;
  public const byte handshake = 22;
  public const byte application_data = 23;
  public const byte heartbeat = 24;
}
