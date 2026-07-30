// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.SpawnerBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Threading;
using TPS.RunTime;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace TPS.Spawner;

public abstract class SpawnerBase : ISpawner, ICounter
{
  protected readonly CancellationTokenSource source;
  protected RORSpawnerAdapter stageSpawner;

  public int UID { get; set; }

  public int HadSpawnedObjCount { get; protected set; }

  public int HadDestroyObjCount { get; protected set; }

  public float CreditEarn { get; protected set; }

  public float initialCreditEarn { get; protected set; }

  public SpawnerState spawnerState { get; set; }

  public int hadWave { get; protected set; }

  public int waveSpawnerCount { get; set; }

  public SpawnerDataBase m_spawnerData { get; private set; }

  public SpawnerBase(SpawnerDataBase spawnerData)
  {
    this.UID = Singleton<RORSpawnManager>.instance.GetSpawnerUID();
    this.m_spawnerData = spawnerData;
    this.source = new CancellationTokenSource();
    this.spawnerState = SpawnerState.Readly;
    this.waveSpawnerCount = 0;
    this.HadSpawnedObjCount = 0;
    this.HadDestroyObjCount = 0;
  }

  protected virtual void Initial()
  {
    this.InitialCreditEarn();
    this.InitialSpawnerInteractions();
    if (this.m_spawnerData.autoSpawner)
      this.StartSpawner();
    else
      this.stageSpawner.endStatus = SpawnerEntityEndStatus.WaitNextWaveCond;
  }

  protected void InitialSpawnerInteractions()
  {
    this.stageSpawner = new RORSpawnerAdapter(this, this.source, (Action<BeUnit, int, SpawnerItemData>) ((unit, itemCost, spawnerItemData) => this.SpawnerItemCallBack(unit, itemCost, spawnerItemData)), (Action<SpawnerEntityEndStatus>) (spawnerEndStatu => this.SpawnerEntityEndFun(spawnerEndStatu)));
  }

  protected void SpawnerItemCallBack(BeUnit unit, int itemCost, SpawnerItemData spawnerData)
  {
    if (unit == null)
      return;
    ++this.HadSpawnedObjCount;
    ++this.waveSpawnerCount;
    this.CostCreditEarn(itemCost);
    this.RegisterObj(unit, itemCost, spawnerData);
    Action<BeObject> spawnerCbFun = this.m_spawnerData.spawnerCBFun;
    if (spawnerCbFun == null)
      return;
    spawnerCbFun(unit.beObject);
  }

  private void SpawnerEntityEndFun(SpawnerEntityEndStatus endStatus)
  {
    if (endStatus != SpawnerEntityEndStatus.ReadyNextWave)
    {
      if (endStatus != SpawnerEntityEndStatus.End)
        return;
      Singleton<RORSpawnManager>.instance.EndSpawner(this);
    }
    else
      this.ReadlyStartNextWave();
  }

  protected bool ReadlyStartNextWave()
  {
    if (this.stageSpawner == null)
      return false;
    bool flag = this.AnalysisNextWaveCond();
    if (!flag)
    {
      RORSpawnerAdapter stageSpawner = this.stageSpawner;
      if ((stageSpawner != null ? (stageSpawner.endStatus == SpawnerEntityEndStatus.ReadyNextWave ? 1 : 0) : 0) != 0)
      {
        this.stageSpawner.endStatus = SpawnerEntityEndStatus.WaitNextWaveCond;
        return false;
      }
    }
    return flag;
  }

  private bool AnalysisNextWaveCond()
  {
    if (!this.NextWaveCondIsAgreed())
      return false;
    this.SpawnRoutineAsync().Forget();
    return true;
  }

  protected abstract void SpawnerWaveItem();

  protected abstract bool CheckSpawnerIsSecurity();

  protected abstract void InitialCreditEarn();

  protected abstract bool NextWaveCondIsAgreed();

  public abstract UltimateSpawner.Spawning.Spawner GetBoundSpawner(string areaName);

  protected abstract void RegisterObj(BeUnit unit, int itemCost, SpawnerItemData spawnerData);

  public bool IgnoreClearState
  {
    get
    {
      SpawnerDataBase mSpawnerData = this.m_spawnerData;
      if (mSpawnerData == null)
        return false;
      TPSData.SpawnerType? spawnerType1 = mSpawnerData.spawnerSht?.SpawnerType;
      TPSData.SpawnerType spawnerType2 = TPSData.SpawnerType.Bounty;
      return (spawnerType1 ?? default) == spawnerType2 & spawnerType1.HasValue;
    }
  }

  protected virtual async UniTaskVoid SpawnRoutineAsync()
  {
    if ((this.spawnerState & SpawnerState.NotSpawning) == this.spawnerState)
      return;
    this.waveSpawnerCount = 0;
    this.hadWave++;
    await UniTask.Delay(Mathf.CeilToInt(this.m_spawnerData.spawnerSht.StartDelay[Util.ClamArrayIndex(this.hadWave - 1, this.m_spawnerData.spawnerSht.StartDelay.Length)]) * 1000 + 10, cancellationToken: this.source.Token);
    this.SpawnerWaveItem();
  }

  protected virtual void CheckRoomClearState()
  {
  }

  public virtual void PauseSpawner() => this.spawnerState = SpawnerState.Pause;

  public virtual void ResumeSpawner()
  {
    if (this.spawnerState != SpawnerState.Pause)
      return;
    this.spawnerState = SpawnerState.ResumeSpawn;
    this.SpawnRoutineAsync().Forget();
  }

  public virtual void EndSpawner()
  {
    try
    {
      if (this.spawnerState == SpawnerState.End)
        return;
      this.spawnerState = SpawnerState.End;
      this.stageSpawner?.EndSpawner();
      CancellationTokenSource source = this.source;
      if (source != null)
        source.SafeCancel();
      SpawnerDataBase mSpawnerData = this.m_spawnerData;
      if (mSpawnerData != null)
      {
        Action<SpawnerBase> spawnerEndFun = mSpawnerData.spawnerEndFun;
        if (spawnerEndFun != null)
          spawnerEndFun(this);
      }
      this.CheckRoomClearState();
    }
    catch (Exception ex)
    {
      LogManager.LogError(ex.Message);
    }
    finally
    {
      this.source?.Dispose();
    }
  }

  public virtual void Dispose()
  {
    Singleton<RORSpawnManager>.instance.EndSpawner(this);
    this.m_spawnerData?.Disposoe();
    this.stageSpawner?.Dispose();
    this.stageSpawner = (RORSpawnerAdapter) null;
    this.UID = 0;
    this.HadDestroyObjCount = 0;
    this.HadSpawnedObjCount = 0;
    this.hadWave = 0;
  }

  public virtual void Update(float deltaTime)
  {
  }

  public virtual void CostCreditEarn(int cost)
  {
    if (cost <= 0)
      return;
    this.CreditEarn = Mathf.Clamp(this.CreditEarn -= (float) cost, 0.0f, float.MaxValue);
  }

  public virtual bool CostIsEnough(int needCost) => (double) this.CreditEarn >= (double) needCost;

  public virtual bool IsClearAllEntityByState()
  {
    return (this.spawnerState & SpawnerState.NotSpawning) == this.spawnerState && this.HadSpawnedObjCount > 0 && this.HadDestroyObjCount >= this.HadSpawnedObjCount;
  }

  public virtual bool CurrentEntityClear() => this.HadDestroyObjCount >= this.HadSpawnedObjCount;

  public virtual void SetCredit(float num) => this.CreditEarn = num;

  public virtual void DelSpawnerUnit(BaseUnit beUnit) => ++this.HadDestroyObjCount;

  public virtual float GetSpawnerInternal()
  {
    return this.m_spawnerData != null && this.m_spawnerData.spawnerSht != null ? this.m_spawnerData.spawnerSht.SpawnInterval[Util.ClamArrayIndex(this.hadWave - 1, this.m_spawnerData.spawnerSht.SpawnInterval.Length)] : 1f;
  }

  public void StartSpawner()
  {
    this.spawnerState = SpawnerState.Spawning;
    this.SpawnRoutineAsync().Forget();
  }
}
