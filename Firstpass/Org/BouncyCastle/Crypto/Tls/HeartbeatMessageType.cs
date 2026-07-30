// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.HeartbeatMessageType
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public abstract class HeartbeatMessageType
{
  public const byte heartbeat_request = 1;
  public const byte heartbeat_response = 2;

  public static bool IsValid(byte heartbeatMessageType)
  {
    return heartbeatMessageType >= (byte) 1 && heartbeatMessageType <= (byte) 2;
  }
}
