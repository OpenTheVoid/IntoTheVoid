// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.RORWaveSpawner
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Map;
using TPS.RunTime.Quest;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.Spawner;

public class RORWaveSpawner : ISpawnerAppear
{
  public int RecycleEnemyCount;
  private readonly object _cacheLock = new object();
  private Dictionary<int, List<int>> _cacheSpawnEnemyUidDic = new Dictionary<int, List<int>>();
  private Dictionary<int, List<int>> _allKilledEnemyLevelIdDic = new Dictionary<int, List<int>>();
  private HashSet<int> spawnerEmys;
  private HashSet<int> killEmys;
  private Dictionary<int, Dictionary<string, int>> waveAppearEmyDict;
  private bool emyIsClear;
  private int[] intervalTriggeredArray;
  private int[] waveEndTriggeredArray;
  private IWaveSpawnerNode m_waveSpawnerNode;
  private WaveSpawnerAsset[] allWaveAsset;
  private SingleWaveSpawner[] waveSpawners;
  private Action<BeUnit, int, SpawnerItemData> spawnerUnitCBFun;
  private int _hadSpawnerUnitCount;
  private int _currentWaveAllEnemyCout;

  private void InitializeWaveCaches() => this.RecycleEnemyCount = 0;

  public void RecycleAllEnemiesWithoutDeathEvent()
  {
    this.PauseCurrentWaveSpawner();
    List<EnemyUnit> list = this.GetAliveEnemies().ToList<EnemyUnit>();
    this.RecycleEnemyCount = list.Count;
    foreach (EnemyUnit enemy in list.Where<EnemyUnit>((Func<EnemyUnit, bool>) (enemy => enemy != null && !enemy.Invalid() && !enemy.IsDead)))
      this.RecycleSingleEnemyWithoutDeathEvent(enemy);
  }

  private void PauseCurrentWaveSpawner()
  {
    SingleWaveSpawner[] waveSpawners = this.waveSpawners;
    if ((waveSpawners != null ? (waveSpawners.Length != 0 ? 1 : 0) : 0) != 0)
    {
      foreach (SingleWaveSpawner waveSpawner in this.waveSpawners)
        waveSpawner?.PauseSpawner();
    }
    this.waveAppearEmyDict?.Clear();
  }

  private void RecycleSingleEnemyWithoutDeathEvent(EnemyUnit enemy)
  {
    if (enemy == null || enemy.Invalid())
      return;
    int uid = enemy.UID;
    int enemyLevelId = enemy.EnemyLevelID;
    lock (this._cacheLock)
    {
      foreach (KeyValuePair<int, List<int>> keyValuePair in this._cacheSpawnEnemyUidDic.ToList<KeyValuePair<int, List<int>>>())
      {
        int key = keyValuePair.Key;
        List<int> intList = keyValuePair.Value;
        if (intList.Contains(uid))
          intList.Remove(uid);
      }
      if (this.spawnerEmys.Contains(uid))
        this.spawnerEmys.Remove(uid);
      if (this.killEmys.Contains(uid))
        this.killEmys.Remove(uid);
    }
    enemy.NoTriggerDying();
  }

  private int FindEnemyWaveUid(int enemyUID)
  {
    using (IEnumerator<KeyValuePair<int, List<int>>> enumerator = this._cacheSpawnEnemyUidDic.Where<KeyValuePair<int, List<int>>>((Func<KeyValuePair<int, List<int>>, bool>) (wavePair => wavePair.Value.Contains(enemyUID))).GetEnumerator())
    {
      if (enumerator.MoveNext())
        return enumerator.Current.Key;
    }
    return -1;
  }

  private IEnumerable<EnemyUnit> GetAliveEnemies()
  {
    List<EnemyUnit> aliveEnemies = new List<EnemyUnit>();
    foreach (int spawnerEmy in this.spawnerEmys)
    {
      if (!this.killEmys.Contains(spawnerEmy))
      {
        EnemyUnit unit = Singleton<EnemyManager>.instance.GetUnit(spawnerEmy);
        if (unit != null && !unit.Invalid() && !unit.IsDead)
          aliveEnemies.Add(unit);
      }
    }
    return (IEnumerable<EnemyUnit>) aliveEnemies;
  }

  private int GetAliveEnemyCount() => this.spawnerEmys.Count - this.killEmys.Count;

  public void ResumePausedWaveSpawner()
  {
    if (this._hadSpawnerUnitCount <= 0)
      return;
    this.RecycleEnemyCount = 0;
    this.SafeReinitializeWaveData();
    if (this.waveSpawners != null)
    {
      for (int waveIndex = 0; waveIndex < this.waveSpawners.Length; ++waveIndex)
      {
        SingleWaveSpawner waveSpawner = this.waveSpawners[waveIndex];
        if (waveSpawner != null)
        {
          WaveSpawnerAsset filteredAssetForWave = this.GetFilteredAssetForWave(waveIndex);
          if (filteredAssetForWave.EnemySpawnAssets != null && waveSpawner.hadStartSpawner)
            waveSpawner.ResumePausedWaveSpawner(filteredAssetForWave);
        }
      }
    }
    this.ResetWaveStateForResume();
  }

  private void SafeReinitializeWaveData()
  {
    if (this.allWaveAsset != null && this.m_waveSpawnerNode != null)
    {
      int index = 0;
      if (this.waveSpawners == null)
        this.waveSpawners = new SingleWaveSpawner[this.allWaveAsset.Length];
      this.m_waveSpawnerNode.Walk((Action<WaveSpawnerAsset>) (asset =>
      {
        if (index >= this.allWaveAsset.Length)
          return;
        int multiWaveUid = index;
        WaveSpawnerAsset waveSpawnerAsset = this.FilterRecycledEnemies(new List<WaveSpawnerAsset>()
        {
          asset
        }, multiWaveUid).FirstOrDefault<WaveSpawnerAsset>();
        if (this.HasValidEnemyData(waveSpawnerAsset))
        {
          if (this.waveSpawners[index] != null)
            this.waveSpawners[index].UpdateWaveAsset(waveSpawnerAsset);
          else
            this.waveSpawners[index] = new SingleWaveSpawner(index, this, waveSpawnerAsset);
        }
        ++index;
      }));
    }
    else
      LogManager.SpawnerLogError("[SafeReinitializeWaveData] 无法重新初始化：allWaveAsset或m_waveSpawnerNode为空");
  }

  private WaveSpawnerAsset GetFilteredAssetForWave(int waveIndex)
  {
    if (this.allWaveAsset == null)
    {
      LogManager.SpawnerLogError($"[GetFilteredAssetForWave] allWaveAsset为空，波次索引: {waveIndex}");
      return new WaveSpawnerAsset();
    }
    if (waveIndex >= 0 && waveIndex < this.allWaveAsset.Length)
      return this.CreateFilteredWaveSpawnerAsset(this.allWaveAsset[waveIndex], waveIndex);
    LogManager.SpawnerLogError($"[GetFilteredAssetForWave] 波次索引{waveIndex}越界，有效范围: 0-{this.allWaveAsset.Length - 1}");
    return new WaveSpawnerAsset();
  }

  private bool HasValidEnemyData(WaveSpawnerAsset asset)
  {
    return asset.EnemySpawnAssets != null && asset.EnemySpawnAssets.Length != 0;
  }

  private int GetValidEnemyCount(WaveSpawnerAsset asset)
  {
    EnemySpawnAsset[] enemySpawnAssets = asset.EnemySpawnAssets;
    return enemySpawnAssets == null ? 0 : enemySpawnAssets.Length;
  }

  private List<WaveSpawnerAsset> FilterRecycledEnemies(
    List<WaveSpawnerAsset> originalAssets,
    int multiWaveUid)
  {
    if (originalAssets == null || originalAssets.Count == 0)
      return new List<WaveSpawnerAsset>();
    List<WaveSpawnerAsset> waveSpawnerAssetList = new List<WaveSpawnerAsset>();
    foreach (WaveSpawnerAsset waveSpawnerAsset in originalAssets.Select<WaveSpawnerAsset, WaveSpawnerAsset>((Func<WaveSpawnerAsset, WaveSpawnerAsset>) (asset => this.CreateFilteredWaveSpawnerAsset(asset, multiWaveUid))))
    {
      EnemySpawnAsset[] enemySpawnAssets = waveSpawnerAsset.EnemySpawnAssets;
      if (enemySpawnAssets != null && enemySpawnAssets.Length > 0)
        waveSpawnerAssetList.Add(waveSpawnerAsset);
    }
    return waveSpawnerAssetList;
  }

  private WaveSpawnerAsset CreateFilteredWaveSpawnerAsset(
    WaveSpawnerAsset originalAsset,
    int multiWaveUid)
  {
    if (originalAsset.EnemySpawnAssets == null)
      return originalAsset;
    WaveSpawnerAsset waveSpawnerAsset = originalAsset;
    List<EnemySpawnAsset> enemySpawnAssetList = new List<EnemySpawnAsset>();
    List<int> enemyLevelIdsForWave = this.GetKilledEnemyLevelIdsForWave(multiWaveUid);
    if (enemyLevelIdsForWave.Count >= 0)
    {
      foreach (EnemySpawnAsset enemySpawnAsset in originalAsset.EnemySpawnAssets)
      {
        int enemyLevelId = enemySpawnAsset.EnemyLevelId;
        if (enemyLevelIdsForWave.Contains(enemyLevelId))
          enemyLevelIdsForWave.Remove(enemyLevelId);
        else
          enemySpawnAssetList.Add(enemySpawnAsset);
      }
    }
    waveSpawnerAsset.EnemySpawnAssets = enemySpawnAssetList.ToArray();
    return waveSpawnerAsset;
  }

  private List<int> GetKilledEnemyLevelIdsForWave(int multiWaveUid)
  {
    List<int> enemyLevelIdsForWave = new List<int>();
    lock (this._cacheLock)
    {
      List<int> collection;
      if (this._allKilledEnemyLevelIdDic.TryGetValue(multiWaveUid, out collection))
        enemyLevelIdsForWave = new List<int>((IEnumerable<int>) collection);
    }
    return enemyLevelIdsForWave;
  }

  private void ResetWaveStateForResume()
  {
    this.allWaveSpawnerEnd = false;
    this.emyIsClear = false;
    this._hadSpawnerUnitCount = 0;
    this.spawnerEmys.Clear();
    this.killEmys.Clear();
  }

  public CancellationTokenSource source { get; private set; }

  public ROREnemyGroupSpawner spawner { get; private set; }

  public SpawnerState currentSpawnerState => this.spawner.spawnerState;

  public RoomBase roomBase => this.spawner.m_spawnerData.roomData;

  public bool allWaveSpawnerEnd { get; private set; }

  public int AllSpawnedUnitCounts
  {
    get
    {
      return this.spawnerEmys.Count - this.killEmys.Count + this._allKilledEnemyLevelIdDic.Values.Sum<List<int>>((Func<List<int>, int>) (list => list.Count));
    }
  }

  public float countInterval => this.allWaveAsset[0].CountInterval;

  public float SpawnerInterval => this.allWaveAsset[0].SpawnerInternal;

  public int waveIndex => this.m_waveSpawnerNode.waveIndex;

  public int[] emyLvs => this.spawner.emyLvArray;

  public int UID { get; private set; }

  public RORWaveSpawner(
    int uid,
    ROREnemyGroupSpawner spawner,
    IWaveSpawnerNode waveSpawnerNode,
    CancellationTokenSource source,
    Action<BeUnit, int, SpawnerItemData> spawnerItemCBFun)
  {
    RORWaveSpawner gSpawner = this;
    this.UID = uid;
    this.emyIsClear = false;
    this.spawner = spawner;
    this.allWaveSpawnerEnd = false;
    this.m_waveSpawnerNode = waveSpawnerNode;
    this.allWaveAsset = new WaveSpawnerAsset[waveSpawnerNode.waveCount];
    this.waveSpawners = new SingleWaveSpawner[waveSpawnerNode.waveCount];
    this.spawnerEmys = new HashSet<int>(8);
    this.killEmys = new HashSet<int>(8);
    this.spawnerUnitCBFun = spawnerItemCBFun;
    this._hadSpawnerUnitCount = 0;
    this.source = source;
    int index = 0;
    if (this.CheckDataSecurity())
      waveSpawnerNode.Walk((Action<WaveSpawnerAsset>) (asset =>
      {
        gSpawner.allWaveAsset[index] = asset;
        gSpawner.waveSpawners[index] = new SingleWaveSpawner(index, gSpawner, asset);
        gSpawner._currentWaveAllEnemyCout += asset.EnemySpawnAssets.Length;
        ++index;
      }));
    WaveContIntervalEvent[] countIntervalEvents = this.allWaveAsset[0].WaveCountIntervalEvents;
    this.intervalTriggeredArray = new int[countIntervalEvents != null ? countIntervalEvents.Length : 0];
    WaveContIntervalEvent[] waveEndEvents = this.allWaveAsset[0].WaveEndEvents;
    this.waveEndTriggeredArray = new int[waveEndEvents != null ? waveEndEvents.Length : 0];
    this.InitializeWaveCaches();
  }

  public bool ContainIncidentEvent(SpawnerIncident spawnerEvent)
  {
    for (int index = 0; index < this.allWaveAsset.Length; ++index)
    {
      if (((IEnumerable<SpawnerIncident>) this.allWaveAsset[index].IncidentJudge).Contains<SpawnerIncident>(spawnerEvent))
        return true;
    }
    return false;
  }

  public void StartSpawner()
  {
    if (!this.CheckDataSecurity())
    {
      LogManager.LogError($"@策划 EnemyGroupAsset 配置有问题，wave={this.m_waveSpawnerNode.waveIndex}");
      this.StartNextStageSpawner(false);
    }
    SingleWaveSpawner[] waveSpawners = this.waveSpawners;
    if ((waveSpawners != null ? (waveSpawners.Length != 0 ? 1 : 0) : 0) == 0)
      return;
    foreach (SingleWaveSpawner waveSpawner in this.waveSpawners)
      waveSpawner.StartSpawner();
  }

  public void ReceiveSpawnerEvent(SpawnerIncident spawnerEvent)
  {
    foreach (SingleWaveSpawner waveSpawner in this.waveSpawners)
    {
      if (!waveSpawner.hadStartSpawner)
        waveSpawner.ReceiveSpawnerEvent(spawnerEvent);
    }
  }

  public void CheckEventCountInterval(float alivePer)
  {
    this.CheckAndDispatchConfigEvent(this.intervalTriggeredArray, this.allWaveAsset[0].WaveCountIntervalEvents, true, alivePer);
  }

  private void DispatchWaveEndEvent()
  {
    this.CheckAndDispatchConfigEvent(this.waveEndTriggeredArray, this.allWaveAsset[0].WaveEndEvents);
  }

  private void CheckAndDispatchConfigEvent(
    int[] triggeredArray,
    WaveContIntervalEvent[] events,
    bool needCheckAlive = false,
    float alivePer = 0.0f)
  {
    if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) triggeredArray) || LinqExtensions.IsNullOrEmpty<WaveContIntervalEvent>((IList<WaveContIntervalEvent>) events) || triggeredArray.Length != events.Length)
      return;
    for (int index = 0; index < events.Length; ++index)
    {
      WaveContIntervalEvent eventData = events[index];
      if ((double) eventData.CountInterval > 0.0 && eventData.SpawnerEvent != SpawnerEvent.Null && eventData.SpawnerEvent != SpawnerEvent.MaxCount && triggeredArray[index] <= 0)
      {
        if (needCheckAlive)
        {
          if ((double) alivePer <= (double) eventData.CountInterval)
          {
            this.intervalTriggeredArray[index] = 1;
            this.DispatchWaveEvent(eventData);
          }
        }
        else
        {
          triggeredArray[index] = 1;
          this.DispatchWaveEvent(eventData);
        }
      }
    }
  }

  private void DispatchWaveEvent(WaveContIntervalEvent eventData)
  {
    string str = eventData.SpawnerEvent.ToString();
    if (this.IsEntityUniversalEvent(eventData.SpawnerEvent))
    {
      List<EntityUnit> unitListByExcelId = Singleton<EntityManager>.instance.GetUnitListByExcelID(eventData.Val1);
      if (LinqExtensions.IsNullOrEmpty<EntityUnit>((IList<EntityUnit>) unitListByExcelId))
      {
        LogManager.SpawnerLogError($"游戏中不存在ExcelID={eventData.Val1}的实体");
      }
      else
      {
        foreach (EntityUnit entityUnit in unitListByExcelId)
        {
          if (!entityUnit.Invalid())
            Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>((object) entityUnit, str, eventData.Val2, eventData.Val3, eventData.Val4, eventData.Val5, eventData.Val6);
        }
      }
    }
    else
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(str, eventData.Val1, eventData.Val2, eventData.Val3, eventData.Val4, eventData.Val5);
  }

  private bool IsEntityUniversalEvent(SpawnerEvent spawnerEvent)
  {
    return spawnerEvent == SpawnerEvent.EntitySpawnerEvent1 || spawnerEvent == SpawnerEvent.EntitySpawnerEvent2 || spawnerEvent == SpawnerEvent.EntitySpawnerEvent3 || spawnerEvent == SpawnerEvent.EntitySpawnerEvent4 || spawnerEvent == SpawnerEvent.EntitySpawnerEvent5 || spawnerEvent == SpawnerEvent.EntitySpawnerEvent6;
  }

  private bool CheckDataSecurity()
  {
    IWaveSpawnerNode waveSpawnerNode = this.m_waveSpawnerNode;
    return waveSpawnerNode != null && waveSpawnerNode.waveCount > 0;
  }

  public void SpawnerUnitCallBack(
    int waveUid,
    BeUnit unit,
    int itemCost,
    SpawnerItemData spawnerData,
    bool isAppearEmy,
    bool isResumePausedWave)
  {
    if (unit == null || unit.Invalid())
      return;
    lock (this._cacheLock)
    {
      ++this._hadSpawnerUnitCount;
      this.spawnerEmys.Add(unit.UID);
      this.CacheEnemyByWave(waveUid, unit);
      if (isResumePausedWave)
        return;
      if (isAppearEmy && unit is BeAIUnit unit1)
        this.AddAppearEmyData(waveUid, unit1, spawnerData);
      Action<BeUnit, int, SpawnerItemData> spawnerUnitCbFun = this.spawnerUnitCBFun;
      if (spawnerUnitCbFun == null)
        return;
      spawnerUnitCbFun(unit, itemCost, spawnerData);
    }
  }

  private void AddAppearEmyData(int waveID, BeAIUnit unit, SpawnerItemData spawnerData)
  {
    if (this.waveAppearEmyDict == null)
      this.waveAppearEmyDict = new Dictionary<int, Dictionary<string, int>>();
    Dictionary<string, int> dictionary;
    if (!this.waveAppearEmyDict.TryGetValue(waveID, out dictionary))
    {
      dictionary = new Dictionary<string, int>();
      this.waveAppearEmyDict[waveID] = dictionary;
    }
    dictionary[spawnerData.loopData.strUID] = unit.UID;
    unit.beObject.EnterAppearState();
  }

  public void AddKillEmy(EnemyUnit emyUnit)
  {
    if (!this.spawnerEmys.Contains(emyUnit.UID))
      return;
    if (!this.killEmys.Add(emyUnit.UID))
    {
      this.CheckStageWaveClear();
    }
    else
    {
      this.CacheKillEnemyByWave(emyUnit);
      this.CheckStageWaveClear();
      this.CheckGroupSpawnerNeedEnd();
    }
  }

  private void CacheEnemyByWave(int waveUID, BeUnit unit)
  {
    if (!this._cacheSpawnEnemyUidDic.ContainsKey(waveUID))
      this._cacheSpawnEnemyUidDic[waveUID] = new List<int>();
    if (this._cacheSpawnEnemyUidDic[waveUID].Contains(unit.UID))
      return;
    this._cacheSpawnEnemyUidDic[waveUID].Add(unit.UID);
  }

  private void CacheKillEnemyByWave(EnemyUnit emyUnit)
  {
    int enemyWaveUid = this.FindEnemyWaveUid(emyUnit.UID);
    if (enemyWaveUid == -1)
      return;
    if (!this._allKilledEnemyLevelIdDic.ContainsKey(enemyWaveUid))
      this._allKilledEnemyLevelIdDic[enemyWaveUid] = new List<int>();
    if (this._allKilledEnemyLevelIdDic[enemyWaveUid].Contains(emyUnit.UID))
      return;
    this._allKilledEnemyLevelIdDic[enemyWaveUid].Add(emyUnit.EnemyLevelID);
  }

  private void CheckStageWaveClear()
  {
    if (this.emyIsClear || !this.allWaveSpawnerEnd)
      return;
    this.emyIsClear = this.killEmys.Count >= this.spawnerEmys.Count;
    if (!this.emyIsClear)
      return;
    QuestEvent.ClearWave(this.waveIndex - 1);
  }

  private void CheckGroupSpawnerNeedEnd()
  {
    if (!this.allWaveSpawnerEnd || !this.spawner.IsEndStageWave(this.UID) || !this.spawner.CheckNeedOpenSpawnBox() || !this.spawner.CheckNeedOpenDestroyBox() || this._allKilledEnemyLevelIdDic.Values.Sum<List<int>>((Func<List<int>, int>) (list => list.Count)) < this._currentWaveAllEnemyCout)
      return;
    Singleton<RORSpawnManager>.instance.EndSpawner((SpawnerBase) this.spawner);
  }

  public void SingleWaveSpawnerEnd(int waveID)
  {
    this.DispatchAppearEvent(waveID);
    bool flag = ((IEnumerable<SingleWaveSpawner>) this.waveSpawners).All<SingleWaveSpawner>((Func<SingleWaveSpawner, bool>) (t => t.spawnerEnd));
    this.allWaveSpawnerEnd = flag;
    if (flag)
    {
      this.DispatchWaveEndEvent();
      this.CheckStageWaveClear();
      if (this.spawner.IsEndStageWave(this.UID))
      {
        if (this.spawner.CheckNeedOpenSpawnBox() && this.spawner.CheckNeedOpenDestroyBox())
          return;
        Singleton<RORSpawnManager>.instance.EndSpawner((SpawnerBase) this.spawner);
        return;
      }
    }
    this.StartNextStageSpawner(true);
  }

  private void DispatchAppearEvent(int waveID)
  {
    if (!this.allWaveAsset[waveID].ExistAppear)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, ISpawnerAppear>("EnemyAppearEvent", this.UID, waveID, (ISpawnerAppear) this);
  }

  public int GetAppearTimeLineIndex(int waveID)
  {
    return waveID >= 0 && waveID < this.allWaveAsset.Length ? this.allWaveAsset[waveID].AppearTimeLineIndex : -1;
  }

  public Vector3 GetAppearTimeLineObjectTargetPos(int waveID)
  {
    return waveID >= 0 && waveID < this.allWaveAsset.Length ? this.allWaveAsset[waveID].AppearTargetPos : new Vector3();
  }

  public Quaternion GetTimeLineLinkEntityRot(int waveID)
  {
    if (waveID >= 0 && waveID < this.allWaveAsset.Length)
    {
      EnemySpawnAsset[] enemySpawnAssets = this.allWaveAsset[waveID].EnemySpawnAssets;
      if ((enemySpawnAssets != null ? (enemySpawnAssets.Length != 0 ? 1 : 0) : 0) != 0)
      {
        Quaternion rotation;
        this.allWaveAsset[waveID].EnemySpawnAssets[0].GetEmySpawnerRot(out rotation);
        return rotation;
      }
    }
    return Quaternion.identity;
  }

  public BeObject GetAppearObject(int waveID, string configID)
  {
    if (this.waveAppearEmyDict == null)
      return (BeObject) null;
    Dictionary<string, int> dictionary;
    this.waveAppearEmyDict.TryGetValue(waveID, out dictionary);
    if (dictionary == null || dictionary.Count <= 0)
      return (BeObject) null;
    int uid;
    if (!dictionary.TryGetValue(configID, out uid))
      return (BeObject) null;
    EnemyUnit unit = Singleton<EnemyManager>.instance.GetUnit(uid);
    return unit == null ? (BeObject) null : (BeObject) unit.beObject;
  }

  public void ShowAppearObject(int waveID, string configID)
  {
    if (this.waveAppearEmyDict == null)
      return;
    Dictionary<string, int> dictionary;
    this.waveAppearEmyDict.TryGetValue(waveID, out dictionary);
    int uid;
    if (dictionary == null || dictionary.Count <= 0 || !dictionary.TryGetValue(configID, out uid))
      return;
    EnemyUnit unit = Singleton<EnemyManager>.instance.GetUnit(uid);
    if (unit == null || unit.Invalid())
      LogManager.SpawnerLogError($"演示阶段 获取生成怪物失败 objUid={uid},uid={this.UID}, waveID={waveID} ,configID={configID}");
    else
      unit.beObject.ExitAppearState();
  }

  public void StartNextStageSpawner(bool checkCountInter)
  {
    this.spawner.ReadyStartNextWave(this.UID, checkCountInter);
  }

  public void EndSpawner()
  {
    SingleWaveSpawner[] waveSpawners = this.waveSpawners;
    if ((waveSpawners != null ? (waveSpawners.Length != 0 ? 1 : 0) : 0) != 0)
    {
      foreach (SingleWaveSpawner waveSpawner in this.waveSpawners)
        waveSpawner.EndSpawner();
    }
    this.allWaveSpawnerEnd = true;
  }

  public bool ContainStageSpawner(RORSpawnerAdapter spawnerAdapter)
  {
    if (spawnerAdapter == null)
      return false;
    SingleWaveSpawner[] waveSpawners = this.waveSpawners;
    return (waveSpawners != null ? (waveSpawners.Length != 0 ? 1 : 0) : 0) != 0 && ((IEnumerable<SingleWaveSpawner>) this.waveSpawners).Any<SingleWaveSpawner>((Func<SingleWaveSpawner, bool>) (t => spawnerAdapter.Equals((object) t.stageSpawner)));
  }

  public void Dispose()
  {
    SingleWaveSpawner[] waveSpawners = this.waveSpawners;
    if ((waveSpawners != null ? (waveSpawners.Length != 0 ? 1 : 0) : 0) != 0)
    {
      for (int index = 0; index < this.waveSpawners.Length; ++index)
        this.waveSpawners[index].Dispose();
    }
    this.allWaveAsset = (WaveSpawnerAsset[]) null;
    this.waveSpawners = (SingleWaveSpawner[]) null;
    this.spawnerUnitCBFun = (Action<BeUnit, int, SpawnerItemData>) null;
    this.waveAppearEmyDict?.Clear();
    this.intervalTriggeredArray = (int[]) null;
    this.waveEndTriggeredArray = (int[]) null;
  }
}
