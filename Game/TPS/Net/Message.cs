// Decompiled with JetBrains decompiler
// Type: TPS.Net.Message
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.Net;

public struct Message(int connectionId, EventType eventType, int packetType, byte[] data)
{
  public readonly int connectionId = connectionId;
  public readonly EventType eventType = eventType;
  public readonly int packetType = packetType;
  public readonly byte[] data = data;
}
