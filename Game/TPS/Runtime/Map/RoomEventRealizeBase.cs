// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.RoomEventRealizeBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;

#nullable disable
namespace TPS.RunTime.Map;

public abstract class RoomEventRealizeBase
{
  protected RoomEventSht roomEventSht;
  protected RoomBase roomBase;

  public RoomEventRealizeBase(RoomEventSht sht, RoomBase room)
  {
    if (sht == null || room == null)
    {
      LogManager.SpawnerLogError("数据传递不合法 直接return");
    }
    else
    {
      this.roomEventSht = sht;
      this.roomBase = room;
    }
  }

  public abstract void StartEventLogic();

  public abstract void CancleEventLogic();
}
