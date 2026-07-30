// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.EnemyGroupAssetSpawnerData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.Map;
using TPSData;

#nullable disable
namespace TPS.Spawner;

public class EnemyGroupAssetSpawnerData : SpawnerDataBase
{
  public readonly int fixedEmyLv;

  public int emyGroupAssetID { get; private set; }

  public EnemyGroupAsset enemyGroupAsset { get; set; }

  public int groupIndex { get; private set; }

  public EnemyGroupAssetSpawnerData(
    SpawnerSht sht,
    AreaCtrlInter area,
    RoomBase room,
    int assetID,
    LevelType level,
    int fixedLv = -1,
    int index = -1)
    : base(sht, area, room, level)
  {
    this.spawnerType = SpawnerType.EnemySpawner;
    this.posType = SpawnerPosType.Vector;
    this.fixedEmyLv = fixedLv;
    this.emyGroupAssetID = assetID;
    this.groupIndex = index;
  }

  public override void Disposoe()
  {
    base.Disposoe();
    this.enemyGroupAsset = (EnemyGroupAsset) null;
  }
}
