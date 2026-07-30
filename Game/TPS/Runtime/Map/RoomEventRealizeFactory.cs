// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.RoomEventRealizeFactory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;

#nullable disable
namespace TPS.RunTime.Map;

public class RoomEventRealizeFactory
{
  public static RoomEventRealizeBase GetRoomEvent(RoomEventSht sht, RoomBase room)
  {
    if (sht == null || room == null)
    {
      LogManager.SpawnerLogError("数据传递不合法 直接return");
      return (RoomEventRealizeBase) null;
    }
    RoomEventRealizeBase roomEvent = (RoomEventRealizeBase) null;
    switch (sht.LevelEventType)
    {
      case LevelEventType.TrapEvent:
      case LevelEventType.TimeEvent:
      case LevelEventType.HiddenRoomEvent:
      case LevelEventType.MaxCount:
        if (roomEvent == null)
          LogManager.SpawnerLogError($"@没有对应的LevelEventType数据 type={sht.LevelEventType} ");
        return roomEvent;
      case LevelEventType.EnemyEvent:
        roomEvent = (RoomEventRealizeBase) new EnemyRoomEvent(sht, room);
        goto case LevelEventType.TrapEvent;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }
}
