// Decompiled with JetBrains decompiler
// Type: SpawnerCtrlComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPS.RunTime;
using TPS.Spawner;
using UnityEngine;

#nullable disable
public class SpawnerCtrlComponent : EntityComponentBase
{
  public SharedPInt spawnerID;
  public SharedPString areaName;
  public SpawnerTransType transType;
  public SharedPInt R_SpawnedObjCount;
  public SharedPBool R_IsSpawning;
  private CoroutineHandle _timer;

  public override void OnAwake(int uid)
  {
    this.spawnerID?.SafeSetReferenceID(uid);
    this.areaName?.SafeSetReferenceID(uid);
    this.R_SpawnedObjCount?.SafeSetReferenceID(uid);
    this.R_IsSpawning?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    SpawnerCtrlComponent spawnerCtrlComponent = ReferencePool.Acquire<SpawnerCtrlComponent>();
    spawnerCtrlComponent.spawnerID = this.spawnerID?.Copy();
    spawnerCtrlComponent.areaName = this.areaName?.Copy();
    spawnerCtrlComponent.transType = this.transType;
    spawnerCtrlComponent.R_SpawnedObjCount = this.R_SpawnedObjCount?.Copy();
    spawnerCtrlComponent.R_IsSpawning = this.R_IsSpawning?.Copy();
    return (IComponent) spawnerCtrlComponent;
  }

  public override void Clear()
  {
    SharedPInt spawnerId = this.spawnerID;
    if (spawnerId != null)
      ((IReference) spawnerId).Release();
    SharedPString areaName = this.areaName;
    if (areaName != null)
      ((IReference) areaName).Release();
    SharedPInt rSpawnedObjCount = this.R_SpawnedObjCount;
    if (rSpawnedObjCount != null)
      ((IReference) rSpawnedObjCount).Release();
    SharedPBool rIsSpawning = this.R_IsSpawning;
    if (rIsSpawning == null)
      return;
    ((IReference) rIsSpawning).Release();
  }

  public override bool OnEnter()
  {
    this.SpawnerCtrlComponentOnEnter(this);
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    Timing.KillCoroutines(this._timer);
    return base.OnExit();
  }

  private void SpawnerCtrlComponentOnEnter(SpawnerCtrlComponent com)
  {
    GameObject entity = com.m_EntityGO;
    int num = com.spawnerID.Value;
    string str = com.areaName.Value;
    SpawnerTransType transType = com.transType;
    SpawnerObj script = entity.SafeAddComponent<SpawnerObj>();
    script.spawnerID = num;
    script.areaName = str;
    script.transType = transType;
    script.room = this.m_Entity?.RoomBase;
    SpawnerBase spawner = script.CreateSpawner();
    com.R_IsSpawning.Value = true;
    com.R_SpawnedObjCount.Value = 0;
    this._timer = Timing.CallPeriodically((float) int.MaxValue, 1f, new Action(_onUpdate));

    void _onUpdate()
    {
      if ((UnityEngine.Object) script == (UnityEngine.Object) null || (UnityEngine.Object) entity == (UnityEngine.Object) null || (UnityEngine.Object) entity.gameObject == (UnityEngine.Object) null)
        return;
      com.R_IsSpawning.Value = spawner.spawnerState != SpawnerState.End;
      com.R_SpawnedObjCount.Value = spawner.HadSpawnedObjCount;
    }
  }
}
