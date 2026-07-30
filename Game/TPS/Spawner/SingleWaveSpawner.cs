// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.SingleWaveSpawner
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPSData;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace TPS.Spawner;

public class SingleWaveSpawner
{
  private RORWaveSpawner _spawner;
  private WaveSpawnerAsset waveAsset;
  private CoroutineHandle timerHandle;
  private int UID;
  private bool _isResumePausedWave;

  private bool isAppearWave { get; set; }

  public bool spawnerEnd { get; private set; }

  public bool hadStartSpawner { get; private set; }

  public RORSpawnerAdapter stageSpawner { get; private set; }

  public SingleWaveSpawner(int uid, RORWaveSpawner gSpawner, WaveSpawnerAsset asset)
  {
    this.UID = uid;
    this._spawner = gSpawner;
    this.waveAsset = asset;
    this.spawnerEnd = false;
    this.isAppearWave = asset.ExistAppear;
  }

  public void StartSpawner()
  {
    if (this.waveAsset.IncidentJudge != null && this.waveAsset.IncidentJudge.Length != 0)
      return;
    this.SpawnerAsync().Forget();
    this._isResumePausedWave = false;
  }

  public void ReceiveSpawnerEvent(SpawnerIncident spawnerEvent)
  {
    if (this.hadStartSpawner || !((IEnumerable<SpawnerIncident>) this.waveAsset.IncidentJudge).Contains<SpawnerIncident>(spawnerEvent))
      return;
    this._isResumePausedWave = false;
    this.SpawnerAsync().Forget();
  }

  public void UpdateWaveAsset(WaveSpawnerAsset newAsset)
  {
    if (newAsset.EnemySpawnAssets == null)
      return;
    this.waveAsset = newAsset;
  }

  public void ResumePausedWaveSpawner(WaveSpawnerAsset newAsset)
  {
    if (newAsset.EnemySpawnAssets != null)
      this.UpdateWaveAsset(newAsset);
    this._isResumePausedWave = true;
    this.SpawnerAsync().Forget();
  }

  private async UniTaskVoid SpawnerAsync()
  {
    try
    {
      if ((this._spawner.currentSpawnerState & SpawnerState.NotSpawning) != (SpawnerState) 0)
        return;
      this.hadStartSpawner = true;
      CancellationToken token = this._spawner.source.Token;
      if (token.IsCancellationRequested)
        return;
      await UniTask.Delay(Mathf.CeilToInt(this.waveAsset.StartDelay * 1000f) + 100, cancellationToken: this._spawner.source.Token);
      token = this._spawner.source.Token;
      if (token.IsCancellationRequested)
        return;
      this.SpawnerWaveItem();
    }
    catch (OperationCanceledException ex)
    {
    }
    catch (ObjectDisposedException ex)
    {
    }
    catch (Exception ex)
    {
      LogManager.SpawnerLogError("Spawner async operation failed: " + ex.Message);
    }
  }

  private void SpawnerWaveItem()
  {
    if (this._spawner?.source == null || this._spawner.source.Token.IsCancellationRequested)
      return;
    this.stageSpawner = new RORSpawnerAdapter((SpawnerBase) this._spawner.spawner, this._spawner.source, new Action<BeUnit, int, SpawnerItemData>(this.SpawnerEmyCallBackFun), new Action<SpawnerEntityEndStatus>(this.SpawnerEndCallBackFun), !this.isAppearWave);
    List<LoopItemData> itemDataList = LoopItemData.WrapPoolData(this.waveAsset, this._spawner.emyLvs);
    if (itemDataList == null || itemDataList.Count <= 0)
      return;
    this.stageSpawner.SpawnerItems(itemDataList).Forget();
    this._spawner.roomBase?.SetRoomState(RoomState.Fighting);
    this.StartCalTimer();
  }

  private void StartCalTimer()
  {
    if (this.timerHandle.IsValid)
      Timing.KillCoroutines(this.timerHandle);
    float timeInverval = this.waveAsset.TimeInverval;
    if ((double) timeInverval < 0.0)
      return;
    this.timerHandle = Timing.CallDelayed(timeInverval, new Action(this.CalTimerEnd));
    Timing.ResumeCoroutines(this.timerHandle);
  }

  private void SpawnerEmyCallBackFun(BeUnit unit, int itemCost, SpawnerItemData spawnerData)
  {
    if (unit is EnemyUnit enemyUnit)
    {
      int uid = spawnerData.loopData.UID;
      if (spawnerData.loopData != null && uid < this.waveAsset.EnemySpawnAssets.Length)
      {
        EnemySpawnAsset enemySpawnAsset = this.waveAsset.EnemySpawnAssets[uid];
        Quaternion rotation;
        int num = enemySpawnAsset.GetEmySpawnerRot(out rotation) ? 1 : 0;
        Vector3[] vec3group;
        enemySpawnAsset.GetPatrolPosGroup(out vec3group);
        float PatrolRange;
        enemySpawnAsset.GetRandomPatrolRange(out PatrolRange);
        Vector3 spawnerPosition;
        enemySpawnAsset.GetEmySpawnerPosition(out spawnerPosition);
        PatrolType patrolType;
        enemySpawnAsset.GetPatrolType(out patrolType);
        if (num != 0)
          enemyUnit.beObject.CachedTransform.rotation = rotation;
        enemyUnit.beObject.patrolPointGroup = vec3group;
        enemyUnit.beObject.randomPatrolRange = PatrolRange;
        enemyUnit.beObject.spawnerPosition = spawnerPosition;
        enemyUnit.beObject.partolType = patrolType;
        WaveSpawnerAsset waveAsset = this.waveAsset;
        if (waveAsset.WaveEmyType == WaveEmyType.TdEmy && waveAsset.tdSeekRootGroupUID > 0)
          enemyUnit.AddComp((IEnemyComponent) new TDEmyComp(this.waveAsset.tdSeekRootGroupUID));
      }
    }
    this._spawner?.SpawnerUnitCallBack(this.UID, unit, itemCost, spawnerData, this.isAppearWave, this._isResumePausedWave);
  }

  private void SpawnerEndCallBackFun(SpawnerEntityEndStatus state)
  {
    this.spawnerEnd = true;
    this._spawner?.SingleWaveSpawnerEnd(this.UID);
  }

  private void CalTimerEnd() => this._spawner?.StartNextStageSpawner(false);

  public void PauseSpawner()
  {
    if (this.stageSpawner == null)
      return;
    this.stageSpawner?.Dispose();
    Timing.KillCoroutines(this.timerHandle);
    this.stageSpawner = (RORSpawnerAdapter) null;
  }

  public void EndSpawner()
  {
    this.stageSpawner?.EndSpawner();
    Timing.KillCoroutines(this.timerHandle);
    this.spawnerEnd = true;
  }

  public void Dispose()
  {
    this.stageSpawner?.Dispose();
    Timing.KillCoroutines(this.timerHandle);
    this.spawnerEnd = true;
    this._spawner = (RORWaveSpawner) null;
    this.stageSpawner = (RORSpawnerAdapter) null;
  }
}
