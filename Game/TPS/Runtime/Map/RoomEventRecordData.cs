// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.RoomEventRecordData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;

#nullable disable
namespace TPS.RunTime.Map;

public struct RoomEventRecordData
{
  public int UID;
  public RoomEventSht roomEventSht;
  public bool isUsed;

  public bool isValid => !this.isUsed && this.roomEventSht != null;
}
