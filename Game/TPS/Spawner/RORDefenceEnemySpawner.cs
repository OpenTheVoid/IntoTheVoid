// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.RORDefenceEnemySpawner
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPS.RunTime.Quest;

#nullable disable
namespace TPS.Spawner;

public class RORDefenceEnemySpawner(SpawnerDataBase spawnerData) : ROREnemySpawner(spawnerData)
{
  public override void DelSpawnerUnit(BaseUnit beUnit)
  {
    int hadWave = this.hadWave;
    base.DelSpawnerUnit(beUnit);
    if (Singleton<MapManager>.instance.activeRoom.SpawnersEmyIsClear())
    {
      RORSpawnerAdapter stageSpawner = this.stageSpawner;
      if ((stageSpawner != null ? (stageSpawner.endStatus == SpawnerEntityEndStatus.WaitNextWaveCond ? 1 : 0) : 0) != 0)
        goto label_3;
    }
    RORSpawnerAdapter stageSpawner1 = this.stageSpawner;
    if ((stageSpawner1 != null ? (stageSpawner1.endStatus == SpawnerEntityEndStatus.ReadlyStartNewWave ? 1 : 0) : 0) == 0)
      return;
label_3:
    QuestEvent.ClearWave(this.emySpawnerData.index);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) this.m_spawnerData.roomData, "SpawnerEmyWaveChange", hadWave);
  }
}
