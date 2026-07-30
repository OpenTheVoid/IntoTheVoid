// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.ROREnemySpawner
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

using TPS.RunTime;
using TPS.RunTime.Map;
using TPS.RunTime.Quest;
using TPSData;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace TPS.Spawner;

public class ROREnemySpawner : SpawnerBase, ISpawnerEnemy, IEnemySpawner
{
  private int maxWave;
  protected EmySpawnerData emySpawnerData;
  private List<LoopItemData> loopItems;
  private CoroutineHandle timerHandle;
  private bool eventStartWave;
  private static readonly object LockObj = new object();

  public EnemyCalculateData enemyCalculateData { get; private set; }

  public Dictionary<int, WaveEmyData> emyWaveDict { get; private set; }

  public ROREnemySpawner(SpawnerDataBase spawnerData)
    : base(spawnerData)
  {
    this.emyWaveDict = new Dictionary<int, WaveEmyData>();
    this.loopItems = new List<LoopItemData>();
    this.emySpawnerData = spawnerData as EmySpawnerData;
    if (!this.CheckSpawnerIsSecurity())
      return;
    this.enemyCalculateData = new EnemyCalculateData();
    this.eventStartWave = false;
    this.maxWave = 30;
    Opsive.Shared.Events.EventHandler.RegisterEvent<SpawnerIncident>("SpawnerStartNextWave", new Action<SpawnerIncident>(this.StartWaveEventFun));
    Opsive.Shared.Events.EventHandler.RegisterEvent<EnemyUnit>("OnEnemyDieEvent", new Action<EnemyUnit>(this.EnemyDeadEvent));
    this.InitWaveData();
    this.Initial();
  }

  public int GetEnmSpawnerCount(EnmType enmType)
  {
    if (this.enemyCalculateData == null)
      return 0;
    int enmSpawnerCount;
    this.enemyCalculateData.emySpawnerDict.TryGetValue(enmType, out enmSpawnerCount);
    return enmSpawnerCount;
  }

  public int GetEnmDelCount(EnmType enmType)
  {
    if (this.enemyCalculateData == null)
      return 0;
    int enmDelCount;
    this.enemyCalculateData.emyDelDict.TryGetValue(enmType, out enmDelCount);
    return enmDelCount;
  }

  public int GetCurrentEnmCount(EnmType enmType)
  {
    return this.enemyCalculateData == null ? 0 : this.enemyCalculateData.GetCurrentEmyCount(enmType);
  }

  public bool EnemyIsClean(EnmType enmType)
  {
    return this.enemyCalculateData != null && this.enemyCalculateData.EnmIsClear(enmType);
  }

  protected override bool CheckSpawnerIsSecurity()
  {
    if (this.emySpawnerData.spawnerSht == null)
      return false;
    if (this.emySpawnerData.emySetSht != null)
      return true;
    LogManager.SpawnerLogError($"策划 没有发现 emySetSht ID={this.emySpawnerData.spawnerSht.ID}");
    return false;
  }

  protected override void InitialCreditEarn()
  {
    this.initialCreditEarn = (float) this.emySpawnerData.m_credit;
    this.CreditEarn = (float) this.emySpawnerData.m_credit;
  }

  protected override async UniTaskVoid SpawnRoutineAsync()
  {
    ROREnemySpawner spawner = this;
    // ISSUE: explicit non-virtual call
    bool flag = spawner.emyWaveDict.TryGetValue((spawner.hadWave) + 1, out WaveEmyData _);
    // ISSUE: explicit non-virtual call
    if ((spawner.hadWave) >= spawner.maxWave || !flag)
    {
      LogManager.SpawnerLogError("已经达到最大怪物生成波次");
      spawner.source.SafeCancel();
      Singleton<RORSpawnManager>.instance.EndSpawner((SpawnerBase) spawner);
    }
    else
    {
      spawner.emySpawnerData.roomData.SetRoomState(RoomState.Fighting);
      spawner.stageSpawner.endStatus = SpawnerEntityEndStatus.ReadlyStartNewWave;
      int num = await UniTask.DelayFrame(1);
      // ISSUE: reference to a compiler-generated method
      spawner.\u003C\u003En__0().Forget();
    }
  }

  [CompilerGenerated]
  [DebuggerHidden]
  private UniTaskVoid \u003C\u003En__0()
  {
    return base.SpawnRoutineAsync();
  }

  protected override void SpawnerWaveItem()
  {
    this.eventStartWave = false;
    EnemySetSht emySetSht = this.emySpawnerData.emySetSht;
    WaveEmyData waveEmyData;
    if (!this.emyWaveDict.TryGetValue(this.hadWave, out waveEmyData))
    {
      this.maxWave = 0;
      this.source.SafeCancel();
      Singleton<RORSpawnManager>.instance.EndSpawner((SpawnerBase) this);
    }
    else
    {
      List<LoopItemData> loopItemDataList = LoopItemData.WrapPoolData(emySetSht.ID, waveEmyData.waves, waveEmyData.emyLvs, waveEmyData.areaNames, waveEmyData.counts);
      if (loopItemDataList == null || loopItemDataList.Count <= 0)
      {
        int hadWave = this.hadWave;
        this.maxWave = 0;
        this.source.SafeCancel();
        Singleton<RORSpawnManager>.instance.EndSpawner((SpawnerBase) this);
      }
      else
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, WaveEvent>((object) this.m_spawnerData.roomData, "SpawnerEmyWaveChange", this.emySpawnerData.spawnerSht.ID, this.hadWave, WaveEvent.WaveStart);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>("StartNextWaveSpawner", this.emySpawnerData.spawnerSht.ID, this.hadWave);
        this.loopItems?.AddRange((IEnumerable<LoopItemData>) loopItemDataList);
        this.stageSpawner.SpawnerItems(loopItemDataList).Forget();
        this.m_spawnerData.roomData?.SetRoomState(RoomState.Fighting);
        this.StartCalTimer();
      }
    }
  }

  private void InitWaveData()
  {
    EnemySetSht emySetSht = this.emySpawnerData.emySetSht;
    PropertyInfo[] properties = emySetSht.GetType().GetProperties();
    Dictionary<string, object> dictionary1 = new Dictionary<string, object>();
    if (properties.Length != 0)
    {
      for (int index = 0; index < properties.Length; ++index)
      {
        string name = properties[index].Name;
        object obj = properties[index].GetValue((object) emySetSht);
        dictionary1[name] = obj;
      }
    }
    if (this.emyWaveDict == null)
    {
      Dictionary<int, WaveEmyData> dictionary2;
      this.emyWaveDict = dictionary2 = new Dictionary<int, WaveEmyData>();
    }
    for (int key1 = 1; key1 <= 30; ++key1)
    {
      string key2 = $"Wave{key1}";
      string key3 = $"Count{key1}";
      string key4 = $"AreaName{key1}";
      string key5 = $"Level{key1}";
      object obj;
      object _counts;
      object _areaNames;
      object _emyLvs;
      if (!(dictionary1.TryGetValue(key2, out obj) & dictionary1.TryGetValue(key3, out _counts) & dictionary1.TryGetValue(key4, out _areaNames) & dictionary1.TryGetValue(key5, out _emyLvs) & ((int[]) obj).IntArrayIsEmpty()))
        this.emyWaveDict[key1] = new WaveEmyData((int[]) obj, (int[]) _counts, (EnemyArea[]) _areaNames, (int[]) _emyLvs);
    }
    if (this.emySpawnerData.fixedEmyLv > 0)
    {
      foreach (KeyValuePair<int, WaveEmyData> keyValuePair in this.emyWaveDict)
      {
        int[] lvs = new int[keyValuePair.Value.emyLvs.Length];
        Array.Fill<int>(lvs, this.emySpawnerData.fixedEmyLv);
        keyValuePair.Value.ResetEmyLvs(lvs);
      }
    }
    dictionary1.Clear();
  }

  protected override void RegisterObj(BeUnit unit, int itemCost, SpawnerItemData spawnerData)
  {
    int itemCost1 = itemCost;
    this.RegisterEnemyObject(unit, itemCost1, spawnerData);
  }

  public override void DelSpawnerUnit(BaseUnit beUnit)
  {
    lock (ROREnemySpawner.LockObj)
    {
      if (!(beUnit is EnemyUnit enemyUnit) || !enemyUnit.IsDead || enemyUnit.isDestroyed)
        return;
      base.DelSpawnerUnit(beUnit);
      this.enemyCalculateData.AddDelEmy(enemyUnit);
      if ((this.spawnerState & SpawnerState.NotSpawning) == this.spawnerState)
      {
        if (!this.enemyCalculateData.EnmIsClear(enemyUnit.EnemyLevelSht.EnmType))
          return;
        string clearEnemyEventName = this.GetClearEnemyEventName(enemyUnit.EnemyLevelSht.EnmType);
        if (!string.IsNullOrEmpty(clearEnemyEventName))
          Opsive.Shared.Events.EventHandler.ExecuteEvent<ROREnemySpawner>(clearEnemyEventName, this);
        if (enemyUnit.EnemyLevelSht.EnmType == EnmType.Epic)
          Singleton<RORSpawnManager>.instance.SetBossClear(true);
        this.CheckRoomClearState();
      }
      else
      {
        int hadWave = this.hadWave;
        this.CheckStageStatusCanWave();
        if (this.CurrentEntityClear())
        {
          RORSpawnerAdapter stageSpawner = this.stageSpawner;
          if ((stageSpawner != null ? (stageSpawner.endStatus == SpawnerEntityEndStatus.WaitNextWaveCond ? 1 : 0) : 0) != 0)
            goto label_12;
        }
        RORSpawnerAdapter stageSpawner1 = this.stageSpawner;
        if ((stageSpawner1 != null ? (stageSpawner1.endStatus == SpawnerEntityEndStatus.ReadlyStartNewWave ? 1 : 0) : 0) == 0)
          return;
label_12:
        this.CheckRoomClearState();
        QuestEvent.ClearWave(this.emySpawnerData.index);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, WaveEvent>((object) this.m_spawnerData.roomData, "SpawnerEmyWaveChange", this.emySpawnerData.spawnerSht.ID, hadWave, WaveEvent.WaveEnd);
      }
    }
  }

  protected override bool NextWaveCondIsAgreed()
  {
    return this.eventStartWave || this.CountInterIsEnough();
  }

  public override bool IsClearAllEntityByState()
  {
    return (this.spawnerState & SpawnerState.NotSpawning) == this.spawnerState && this.enemyCalculateData.AllEmyIsClear();
  }

  public override bool CurrentEntityClear() => this.enemyCalculateData.AllEmyIsClear();

  protected override void CheckRoomClearState()
  {
    base.CheckRoomClearState();
    bool flag = (this.spawnerState & SpawnerState.NotSpawning) != 0;
    if (this.m_spawnerData.roomData == null)
      LogManager.LogError("m_spawnerData.roomData==null");
    else if (flag)
    {
      if (!this.m_spawnerData.roomData.SpawnersIsClear())
        return;
      this.m_spawnerData.roomData.SetRoomState(RoomState.FightEnd);
    }
    else
    {
      if (this.m_spawnerData.roomData == null || !this.m_spawnerData.roomData.SpawnersIsWavePause())
        return;
      this.m_spawnerData.roomData.SetRoomState(RoomState.FightingPause);
    }
  }

  public override void EndSpawner()
  {
    if (this.spawnerState == SpawnerState.End)
      return;
    if (this.timerHandle.IsValid)
      Timing.KillCoroutines(this.timerHandle);
    Opsive.Shared.Events.EventHandler.UnregisterEvent<SpawnerIncident>("SpawnerStartNextWave", new Action<SpawnerIncident>(this.StartWaveEventFun));
    base.EndSpawner();
  }

  public bool EmyClearWithWaveWait()
  {
    if (!this.CurrentEntityClear())
      return false;
    RORSpawnerAdapter stageSpawner = this.stageSpawner;
    return stageSpawner != null && stageSpawner.endStatus == SpawnerEntityEndStatus.WaitNextWaveCond;
  }

  public override void Dispose()
  {
    base.Dispose();
    this.enemyCalculateData.Dispose();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<EnemyUnit>("OnEnemyDieEvent", new Action<EnemyUnit>(this.EnemyDeadEvent));
  }

  public override UltimateSpawner.Spawning.Spawner GetBoundSpawner(string areaName)
  {
    SpawnerAreaInter spawnerGroupByName = this.m_spawnerData.areaCtrl?.GetSpawnerGroupByName(areaName);
    if (spawnerGroupByName is ILinkSpawnerSht linkSpawnerSht)
    {
      SpawnerSht spawnerSht = this.m_spawnerData?.spawnerSht;
      linkSpawnerSht.SetSpawnerShtData(spawnerSht);
    }
    return spawnerGroupByName?.GetTargetSpawner();
  }

  private string GetClearEnemyEventName(EnmType enmType)
  {
    if (enmType == EnmType.Epic)
      return "SpawnerBossClear";
    return enmType != EnmType.Ordinary ? "" : "SpawnerCreepClear";
  }

  public void GetEnemyLv(int emyLevelID, ref int lv)
  {
    if (this.emySpawnerData.fixedEmyLv > 0)
      return;
    EnemyLevelSht enemyLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<EnemyLevelSht>(emyLevelID);
    if (enemyLevelSht == null)
    {
      LogManager.LogError($"[EnemyLevelSht] 找不到id : {emyLevelID}");
    }
    else
    {
      int[] enemyLevel = Singleton<MapManager>.instance.activeRoom.roomSht.EnemyLevel;
      if (enemyLevel.IntArrayIsEmpty())
        return;
      int index = Util.ClamArrayIndex((int) (enemyLevelSht.EnmType - 1), enemyLevel.Length);
      lv = enemyLevel[index];
    }
  }

  private void RegisterEnemyObject(BeUnit unit, int itemCost, SpawnerItemData spawnerData)
  {
    if (unit == null)
      LogManager.SpawnerLogError("EnemyUnit is null ");
    else if (unit is EnemyUnit enemyUnit)
    {
      if (enemyUnit.IsDead)
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, EnmType>("SpawnerEmyEvent", this.HadSpawnedObjCount, enemyUnit.EnemyLevelSht.EnmType);
      this.enemyCalculateData?.AddSpawnerEmy(enemyUnit);
      spawnerData.GetPatrolData(out Vector3 _, out Vector3 _);
    }
    else
      LogManager.SpawnerLogError("SpanwerEnemy 类型不匹配");
  }

  private void EnemyDeadEvent(EnemyUnit emyUnit)
  {
    if (emyUnit == null || emyUnit.SpawnerObjCounter == null || this.m_spawnerData.roomData != Singleton<MapManager>.instance.activeRoom)
      return;
    if (emyUnit.SpawnerObjCounter.Equals((object) this))
      this.DelSpawnerUnit((BaseUnit) emyUnit);
    else
      this.CheckStageStatusCanWave();
  }

  private void StartWaveEventFun(SpawnerIncident eventType)
  {
    if (this.m_spawnerData.roomData != Singleton<MapManager>.instance.activeRoom)
      return;
    SpawnerSht spawnerSht = this.m_spawnerData.spawnerSht;
    if ((spawnerSht != null ? (((IEnumerable<SpawnerIncident>) spawnerSht.IncidentJudge).Contains<SpawnerIncident>(eventType) ? 1 : 0) : 0) == 0)
      return;
    this.SetWaveStartEvent();
  }

  public void ReceiveCacheWaveEvent(List<SpawnerIncident> spawnerIncident)
  {
    if (spawnerIncident == null)
      return;
    foreach (SpawnerIncident eventType in spawnerIncident)
      this.StartWaveEventFun(eventType);
  }

  private void SetWaveStartEvent()
  {
    this.eventStartWave = true;
    this.CheckStageStatusCanWave();
    this.eventStartWave = false;
  }

  private void StartCalTimer()
  {
    if (this.timerHandle.IsValid)
      Timing.KillCoroutines(this.timerHandle);
    float[] timeInterval = this.m_spawnerData.spawnerSht.TimeInterval;
    float delay = this.hadWave > timeInterval.Length ? timeInterval[timeInterval.Length - 1] : timeInterval[this.hadWave - 1];
    if ((double) delay <= 0.0)
      return;
    this.timerHandle = Timing.CallDelayed(delay, new Action(this.SetWaveStartEvent));
    Timing.ResumeCoroutines(this.timerHandle);
  }

  private bool CheckStageStatusCanWave()
  {
    return this.stageSpawner != null && this.stageSpawner.endStatus == SpawnerEntityEndStatus.WaitNextWaveCond && this.ReadlyStartNextWave();
  }

  private bool CountInterIsEnough()
  {
    if (this.hadWave <= 0)
      return false;
    float[] countInterval = this.m_spawnerData.spawnerSht.CountInterval;
    float num = this.hadWave > countInterval.Length ? countInterval[countInterval.Length - 1] : countInterval[this.hadWave - 1];
    return (double) num >= 0.0 && (double) (this.HadSpawnedObjCount - this.HadDestroyObjCount) / (double) this.waveSpawnerCount <= (double) num;
  }
}
