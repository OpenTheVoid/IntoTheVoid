// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.SpawnIgnoreBounds
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.Map;
using UltimateSpawner.Spawning;
using UltimateSpawner.Util;
using UnityEngine;

#nullable disable
namespace TPS.Spawner;

public class SpawnIgnoreBounds : SpawnBounds, SpawnWeigthInterface, ISpawnerPatrol
{
  [SerializeField]
  private int UID;
  private SpawnerGroup m_rootGroup;
  [SerializeField]
  private SpawnWeightBounds _weightBounds;
  [SerializeField]
  private SpawnWeightBounds _globalWeightBounds;
  [Tooltip("是否设置固定巡逻点")]
  public bool setFixedPatrol;
  [Tooltip("巡逻点1")]
  public Vector3 patrol1;
  [Tooltip("巡逻点2")]
  public Vector3 patrol2;

  public SpawnerGroup rootGroup
  {
    get
    {
      return this.m_rootGroup ?? (this.m_rootGroup = this.transform.GetComponentInParent<SpawnerGroup>());
    }
  }

  public SpawnWeightBounds weightBounds
  {
    get => this._weightBounds;
    set => this._weightBounds = value;
  }

  public SpawnWeightBounds globalWeightBounds
  {
    get => this._globalWeightBounds;
    set => this._globalWeightBounds = value;
  }

  public RoomBase roomBase { get; set; }

  public override void Awake()
  {
    base.Awake();
    this._weightBounds.spawner = (UltimateSpawner.Spawning.Spawner) this;
    this._globalWeightBounds.spawner = (UltimateSpawner.Spawning.Spawner) this;
    if (Singleton<RORSpawnManager>.instance != null)
      this.UID = Singleton<RORSpawnManager>.instance.GetSpawnerWeightID();
    this.gameObject.name = nameof (SpawnIgnoreBounds) + this.UID.ToString();
  }

  public override SpawnLocation GetLocation()
  {
    IgnoreBounds igBounds = (IgnoreBounds) null;
    if (this.rootGroup is SpawnerRoomGroup rootGroup)
      igBounds = rootGroup.GetIngoreBonud(this);
    Vector3 zero = Vector3.zero;
    return new SpawnLocation((UltimateSpawner.Spawning.Spawner) this, this.transform.TransformPoint(!((Object) igBounds != (Object) null) ? SpawnRandomizer.GetRandomPosition(this.spawnBounds) : SpawnRandomizer.GetRandomPosWithoutIgnoreBounds(this, igBounds)), SpawnerUtility.GetRotationForSpawnable(this.transform, this.applyRotation, this.applyRandomRotation));
  }

  public void SetRoomBase(RoomBase roomBase) => this.roomBase = roomBase;

  public void ResetWeightData()
  {
    if (this.weightBounds != null)
    {
      this.weightBounds.hadSpawnerCount = 0;
      this.weightBounds.spawnerCount = 0;
    }
    if (this.globalWeightBounds == null)
      return;
    this.globalWeightBounds.hadSpawnerCount = 0;
    this.globalWeightBounds.spawnerCount = 0;
  }

  public bool GetPatrolPos(out Vector3 v1, out Vector3 v2)
  {
    v1 = v2 = Vector3.zero;
    if (!this.setFixedPatrol)
      return false;
    v1 = this.patrol1;
    v2 = this.patrol2;
    return true;
  }
}
