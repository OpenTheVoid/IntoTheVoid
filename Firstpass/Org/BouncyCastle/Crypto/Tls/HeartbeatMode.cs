// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.HeartbeatMode
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public abstract class HeartbeatMode
{
  public const byte peer_allowed_to_send = 1;
  public const byte peer_not_allowed_to_send = 2;

  public static bool IsValid(byte heartbeatMode)
  {
    return heartbeatMode >= (byte) 1 && heartbeatMode <= (byte) 2;
  }
}
