// Decompiled with JetBrains decompiler
// Type: SpawnerObj
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.Map;
using TPS.Spawner;
using TPSData;
using UnityEngine;

#nullable disable
public class SpawnerObj : MonoBehaviour
{
  public int spawnerID;
  public string areaName;
  public RoomBase room;
  public SpawnerTransType transType = SpawnerTransType.Self;
  private SpawnerBase spawner;
  private bool m_SpawnerStarted;

  public void Start()
  {
    if (this.m_SpawnerStarted)
      return;
    this.CreateSpawner();
  }

  public SpawnerBase CreateSpawner()
  {
    this.m_SpawnerStarted = true;
    if (this.spawner != null)
      Singleton<RORSpawnManager>.instance.EndSpawner(this.spawner);
    if (this.spawnerID >= 0)
    {
      SpawnerSht spawnerSht = (SpawnerSht) Singleton<ExcelDataLoader>.GetInstance().Get(this.spawnerID, typeof (SpawnerSht));
    }
    return this.spawner;
  }

  private Transform GetTargetTrans()
  {
    if (this.transType == SpawnerTransType.Character)
      return Singleton<GameGlobalManager>.GetInstance().Character.transform;
    if (this.transType == SpawnerTransType.Self)
      return this.transform;
    LogManager.SpawnerLogError($"类型配置错误 type={this.transType}");
    return (Transform) null;
  }
}
