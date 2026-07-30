// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.InteractionSpawnerData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Map;
using TPSData;

#nullable disable
namespace TPS.Spawner;

public class InteractionSpawnerData : SpawnerDataBase
{
  public int m_poolID;

  public InteractionSpawnerData(
    SpawnerSht sht,
    AreaCtrlInter area,
    RoomBase room,
    int poolID,
    LevelType levelType)
    : base(sht, area, room, levelType)
  {
    if (poolID <= 0)
      return;
    this.m_poolID = poolID;
    this.spawnerType = SpawnerType.InterSpawner;
  }
}
