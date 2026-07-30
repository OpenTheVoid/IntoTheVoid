// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.SpawnerRootGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;
using UltimateSpawner.Spawning;

#nullable disable
namespace TPS.Spawner;

public class SpawnerRootGroup : SpawnerGroup, SpawnerAreaInter, FindSpawnerInter, ILinkSpawnerSht
{
  public int ID;

  public string areaName => this.name;

  public SpawnerSht spawnerSht { get; private set; }

  public UltimateSpawner.Spawning.Spawner[] allSpanwers => this.spawners;

  public override void Awake()
  {
    base.Awake();
    this.SetUID();
  }

  public UltimateSpawner.Spawning.Spawner GetTargetSpawner()
  {
    UltimateSpawner.Spawning.Spawner selectiveSpawner = this.FindNextSelectiveSpawner((SpawnableItemRef) null);
    if (selectiveSpawner is SpawnerRoomGroup spawnerRoomGroup)
      selectiveSpawner = spawnerRoomGroup.FindNextSelectiveSpawner((SpawnableItemRef) null);
    return selectiveSpawner;
  }

  public void SetSpawnerShtData(SpawnerSht spawnerSht) => this.spawnerSht = spawnerSht;

  public void ResetSpawnerWeightData()
  {
    foreach (UltimateSpawner.Spawning.Spawner spawner in this.spawners)
    {
      if (spawner is SpawnWeigthInterface spawnWeigthInterface)
        spawnWeigthInterface.ResetWeightData();
    }
  }
}
