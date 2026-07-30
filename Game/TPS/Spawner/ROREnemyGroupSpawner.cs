// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.ROREnemyGroupSpawner
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.Spawner;

public class ROREnemyGroupSpawner : 
  SpawnerBase,
  ISpawnerEnemy,
  IEnemyGroup,
  IEnemySpawner,
  IThreatFilterSpawner
{
  private float _timerInterval = 0.5f;
  private CoroutineHandle _timerHandle;
  private HashSet<int> _pauseWaveIndexList = new HashSet<int>();
  private Dictionary<int, List<SpawnerIncident>> _pausedWaveEvents = new Dictionary<int, List<SpawnerIncident>>();
  private bool _lastSpawnBoxState;
  private bool _lastDestroyBoxState;
  private bool _hasDestroyedEnemies;
  private bool _isRecycleTriggered;
  private bool _isResumeTriggered;
  private int maxWave;
  private int readyWave;
  private int currentWave;
  private const float EPSILON = 0.001f;
  private const string LOG_TAG = "@tdk ROREnemyGroupSpawner";
  private Dictionary<int, Vector3> farWaveOriPosDict;
  private EnemyGroupAssetSpawnerData emySpawnerData;
  private static readonly object LockObj = new object();

  public bool IsPositionInBox(Vector3 position)
  {
    EnemyGroupAsset enemyGroupAsset = this.emySpawnerData?.enemyGroupAsset;
    return (UnityEngine.Object) enemyGroupAsset == (UnityEngine.Object) null || !enemyGroupAsset.EnableBoxSettings || this.IsPositionInArea(position, enemyGroupAsset);
  }

  private bool IsPositionInArea(Vector3 position, EnemyGroupAsset groupAsset)
  {
    bool flag;
    switch (groupAsset.areaShape)
    {
      case AreaShape.box:
        flag = this.IsPositionWithinBoundingBox(position, groupAsset.BoxRotation, groupAsset.BoxCenter, groupAsset.BoxSize);
        break;
      case AreaShape.sphere:
        flag = this.IsPositionInSphere(position, groupAsset.SphereCenter, groupAsset.SphereRadius);
        break;
      default:
        flag = true;
        break;
    }
    return flag;
  }

  private bool IsPositionInSphere(Vector3 position, Vector3 center, float radius)
  {
    return (double) (position - center).sqrMagnitude <= (double) radius * (double) radius;
  }

  private bool IsPositionWithinBoundingBox(
    Vector3 position,
    Vector3 rotate,
    Vector3 boxCenter,
    Vector3 boxSize)
  {
    Vector3 vector3_1 = Quaternion.Inverse(Quaternion.Euler(rotate)) * (position - boxCenter);
    Vector3 vector3_2 = boxSize * 0.5f;
    return (double) vector3_1.x >= -(double) vector3_2.x && (double) vector3_1.x <= (double) vector3_2.x && (double) vector3_1.y >= -(double) vector3_2.y && (double) vector3_1.y <= (double) vector3_2.y && (double) vector3_1.z >= -(double) vector3_2.z && (double) vector3_1.z <= (double) vector3_2.z;
  }

  private void StartTimer()
  {
    if (!this.CheckNeedOpenSpawnBox() && (!this.CheckNeedOpenSpawnBox() || !this.CheckNeedOpenDestroyBox()))
      return;
    Timing.KillCoroutines(this._timerHandle);
    this._timerHandle = Timing.CallPeriodically(float.MaxValue, this._timerInterval, new Action(this.OnTimerTick));
  }

  private void OnTimerTick()
  {
    bool currentInSpawnBox = this.CheckNeedOpenSpawnBox() && this.CheckPlayerInSpawnBox();
    bool currentInDestroyBox = this.CheckNeedOpenDestroyBox() && this.CheckPlayerInDestroyBox();
    this.CheckStateTransitions(currentInSpawnBox, currentInDestroyBox);
    this._lastSpawnBoxState = currentInSpawnBox;
    this._lastDestroyBoxState = currentInDestroyBox;
  }

  private void StopTimer()
  {
    if (!this._timerHandle.IsValid)
      return;
    Timing.KillCoroutines(this._timerHandle);
  }

  public bool CheckNeedOpenSpawnBox()
  {
    EnemyGroupAsset enemyGroupAsset = this.emySpawnerData.enemyGroupAsset;
    return (UnityEngine.Object) enemyGroupAsset != (UnityEngine.Object) null && enemyGroupAsset.EnableEnemySpawnBox;
  }

  public bool CheckNeedOpenDestroyBox()
  {
    EnemyGroupAsset enemyGroupAsset = this.emySpawnerData.enemyGroupAsset;
    return (UnityEngine.Object) enemyGroupAsset != (UnityEngine.Object) null && enemyGroupAsset.EnableEnemyDestroyBox;
  }

  private bool CheckPlayerInSpawnBox()
  {
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    if (character == null || character.Invalid())
      return false;
    Vector3 position = character.beObject.transform.position;
    EnemyGroupAsset enemyGroupAsset = this.emySpawnerData.enemyGroupAsset;
    return this.IsPositionWithinBoundingBox(position, enemyGroupAsset.EnemySpawnBoxRotation, enemyGroupAsset.EnemySpawnBoxCenter, enemyGroupAsset.EnemySpawnBoxSize);
  }

  private bool CheckPlayerInDestroyBox()
  {
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    if (character == null || character.Invalid())
      return false;
    Vector3 position = character.beObject.transform.position;
    EnemyGroupAsset enemyGroupAsset = this.emySpawnerData.enemyGroupAsset;
    return this.IsPositionWithinBoundingBox(position, enemyGroupAsset.EnemyDestroyBoxRotation, enemyGroupAsset.EnemyDestroyBoxCenter, enemyGroupAsset.EnemyDestroyBoxSize);
  }

  private void ReleasePausedWaves()
  {
    if (this._pauseWaveIndexList.Count == 0)
      return;
    foreach (int index in this._pauseWaveIndexList.OrderBy<int, int>((Func<int, int>) (x => x)).ToList<int>().Where<int>((Func<int, bool>) (waveIndex => this.IsValidWaveIndex(waveIndex))))
      this.StartWaveSpawnerDirectly(index);
    this._pauseWaveIndexList.Clear();
  }

  private void StartWaveSpawner(int index)
  {
    if (!this.IsValidWaveIndex(index))
      LogManager.SpawnerLogError($"[StartWaveSpawner] 无效的波次索引: {index}");
    else if (this.ShouldPauseWave(index))
      this.CachePausedWaveIndex(index);
    else
      this.StartWaveSpawnerDirectly(index);
  }

  private void StartWaveSpawnerDirectly(int index)
  {
    if (!this.IsValidWaveIndex(index))
    {
      LogManager.SpawnerLogError($"[StartWaveSpawnerDirectly] 无效的波次索引: {index}");
    }
    else
    {
      this.spawnerState = SpawnerState.Spawning;
      this.currentWave = index;
      this.ProcessCachedPausedEvents(index);
      this.waveGroupSpawners[this.currentWave].StartSpawner();
      this.hadWave = this.currentWave + 1;
      this._pauseWaveIndexList.Remove(index);
    }
  }

  private bool IsValidWaveIndex(int index)
  {
    return index >= 0 && index < this.waveGroupSpawners.Count && this.waveGroupSpawners[index] != null;
  }

  private bool ShouldPauseWave(int waveIndex)
  {
    return this.spawnerState == SpawnerState.Pause || this.CheckNeedOpenSpawnBox() && !this.CheckPlayerInSpawnBox();
  }

  private void CheckWaveTransitionConditions()
  {
    if (this.readyWave <= this.currentWave || !this.NextWaveCondIsAgreed())
      return;
    this.StartWaveImmediately(this.readyWave);
  }

  private void StartWaveImmediately(int waveIndex)
  {
    if (!this.IsValidWaveIndex(waveIndex))
      return;
    if (this.ShouldPauseWave(waveIndex))
      this.CachePausedWaveIndex(waveIndex);
    else
      this.StartWaveSpawnerDirectly(waveIndex);
  }

  private bool CachePausedWaveIndex(int waveIndex)
  {
    if (this.IsValidWaveIndex(waveIndex))
      return this._pauseWaveIndexList.Add(waveIndex);
    LogManager.SpawnerLogError($"[CachePausedWaveIndex] 无效的波次索引: {waveIndex}");
    return false;
  }

  private void CachePausedWaveEvent(int waveIndex, SpawnerIncident eventType)
  {
    if (!this.IsValidWaveIndex(waveIndex))
    {
      LogManager.SpawnerLogError($"[CachePausedWaveEvent] 无效的波次索引: {waveIndex}");
    }
    else
    {
      if (!this._pausedWaveEvents.ContainsKey(waveIndex))
        this._pausedWaveEvents[waveIndex] = new List<SpawnerIncident>();
      if (this._pausedWaveEvents[waveIndex].Contains(eventType))
        return;
      this._pausedWaveEvents[waveIndex].Add(eventType);
    }
  }

  private void ProcessCachedPausedEvents(int waveIndex)
  {
    if (!this._pausedWaveEvents.ContainsKey(waveIndex) || this._pausedWaveEvents[waveIndex].Count == 0)
      return;
    List<SpawnerIncident> list = this._pausedWaveEvents[waveIndex].ToList<SpawnerIncident>();
    this._pausedWaveEvents[waveIndex].Clear();
    foreach (SpawnerIncident spawnerEvent in list)
    {
      if (this.IsValidWaveIndex(waveIndex))
        this.waveGroupSpawners[waveIndex].ReceiveSpawnerEvent(spawnerEvent);
    }
  }

  private void CheckStateTransitions(bool currentInSpawnBox, bool currentInDestroyBox)
  {
    if (this._lastDestroyBoxState && !currentInDestroyBox)
      this.HandleLeaveDestroyBox();
    else if (!this._lastSpawnBoxState & currentInSpawnBox & currentInDestroyBox)
      this.HandleEnterSpawnBoxFromDestroyBox();
    else
      this.HandleNormalState(currentInSpawnBox);
  }

  private void HandleNormalState(bool currentInSpawnBox)
  {
    if (currentInSpawnBox)
    {
      if (this.spawnerState != SpawnerState.Pause)
        return;
      this.spawnerState = SpawnerState.Spawning;
      this.ReleasePausedWaves();
    }
    else
    {
      if (this.spawnerState != SpawnerState.Spawning)
        return;
      this.spawnerState = SpawnerState.Pause;
    }
  }

  private void HandleLeaveDestroyBox()
  {
    if (!this.HasActiveSpawnerWithEnemies() || this._isRecycleTriggered)
      return;
    this.RecycleEnemiesWithoutDeathEvent();
    this._isRecycleTriggered = true;
    this._isResumeTriggered = false;
  }

  private void HandleEnterSpawnBoxFromDestroyBox()
  {
    this.spawnerState = SpawnerState.Spawning;
    if (this.HasDestroyBoxActivatedWithEnemiesDestroyed() && !this._isResumeTriggered && this._isRecycleTriggered)
    {
      this.ResumePausedWaveSpawner();
      this._isResumeTriggered = true;
      this._isRecycleTriggered = false;
    }
    if (this._pauseWaveIndexList.Count > 0)
      this.ReleasePausedWaves();
    else
      this.ProcessCachedPausedEvents(this.currentWave);
  }

  private bool HasActiveSpawnerWithEnemies()
  {
    return this.waveGroupSpawners != null && this.waveGroupSpawners.Count != 0 && this.waveGroupSpawners.Any<RORWaveSpawner>((Func<RORWaveSpawner, bool>) (waveGroup => waveGroup != null && waveGroup.AllSpawnedUnitCounts > 0));
  }

  private bool HasDestroyBoxActivatedWithEnemiesDestroyed()
  {
    return this._hasDestroyedEnemies && this.enemyCalculateData != null;
  }

  private void RecycleEnemiesWithoutDeathEvent()
  {
    if (this.waveGroupSpawners == null)
      return;
    foreach (RORWaveSpawner rorWaveSpawner in this.waveGroupSpawners.Where<RORWaveSpawner>((Func<RORWaveSpawner, bool>) (waveGroup => waveGroup != null && waveGroup.AllSpawnedUnitCounts > 0)))
      rorWaveSpawner.RecycleAllEnemiesWithoutDeathEvent();
    this._hasDestroyedEnemies = true;
  }

  private void ResumePausedWaveSpawner()
  {
    if (this.waveGroupSpawners == null)
      return;
    this.spawnerState = SpawnerState.Spawning;
    foreach (RORWaveSpawner rorWaveSpawner in this.waveGroupSpawners.Where<RORWaveSpawner>((Func<RORWaveSpawner, bool>) (waveGroup => waveGroup != null)))
      rorWaveSpawner.ResumePausedWaveSpawner();
    this._hasDestroyedEnemies = false;
  }

  public int[] emyLvArray { get; private set; }

  public int groupIndex
  {
    get
    {
      EnemyGroupAssetSpawnerData emySpawnerData = this.emySpawnerData;
      return emySpawnerData == null ? -1 : emySpawnerData.groupIndex;
    }
  }

  public EnemyCalculateData enemyCalculateData { get; private set; }

  public string AssetName => ((UnityEngine.Object) this.emySpawnerData.enemyGroupAsset).name;

  public List<RORWaveSpawner> waveGroupSpawners { get; private set; }

  public ROREnemyGroupSpawner(SpawnerDataBase spawnerData)
    : base(spawnerData)
  {
    this.emySpawnerData = spawnerData as EnemyGroupAssetSpawnerData;
    this.enemyCalculateData = new EnemyCalculateData();
    if (!this.CheckSpawnerIsSecurity())
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<SpawnerIncident>("SpawnerStartNextWave", new Action<SpawnerIncident>(this.StartWaveEventFun));
    Opsive.Shared.Events.EventHandler.RegisterEvent<EnemyUnit>("OnEnemyDieEvent", new Action<EnemyUnit>(this.EnemyDeadEvent));
    this.SetWaveData();
    this.SetEmyLevelData();
    this.Initial();
  }

  private void SetWaveData()
  {
    IWaveSpawnerNode[] waveSpawners = this.emySpawnerData.enemyGroupAsset.WaveSpawners;
    this.waveGroupSpawners = new List<RORWaveSpawner>(waveSpawners.Length);
    for (int uid = 0; uid < waveSpawners.Length; ++uid)
      this.waveGroupSpawners.Add(new RORWaveSpawner(uid, this, waveSpawners[uid], this.source, new Action<BeUnit, int, SpawnerItemData>((this).SpawnerItemCallBack)));
    this.waveGroupSpawners.Sort((Comparison<RORWaveSpawner>) ((x, y) => x.waveIndex.CompareTo(y.waveIndex)));
  }

  private void SetEmyLevelData()
  {
    int fixedEmyLv = this.emySpawnerData.fixedEmyLv;
    if (fixedEmyLv > -1)
    {
      this.emyLvArray = new int[4]
      {
        fixedEmyLv,
        fixedEmyLv,
        fixedEmyLv,
        fixedEmyLv
      };
    }
    else
    {
      this.emyLvArray = new int[4]{ 1, 1, 1, 1 };
      int[] enemyLevel = Singleton<MapManager>.instance.activeRoom.roomSht.EnemyLevel;
      if (enemyLevel.IntArrayIsEmpty())
      {
        LogManager.LogError($"房间={Singleton<MapManager>.instance.activeRoom.roomSht.ID} EnemyLevel字段配置有问题");
      }
      else
      {
        this.emyLvArray[0] = enemyLevel[Util.ClamArrayIndex(0, enemyLevel.Length)];
        this.emyLvArray[1] = enemyLevel[Util.ClamArrayIndex(1, enemyLevel.Length)];
        this.emyLvArray[2] = enemyLevel[Util.ClamArrayIndex(2, enemyLevel.Length)];
        this.emyLvArray[3] = enemyLevel[Util.ClamArrayIndex(3, enemyLevel.Length)];
      }
    }
  }

  protected sealed override void Initial()
  {
    this.currentWave = 0;
    this.InitialCreditEarn();
    this.spawnerState = SpawnerState.Spawning;
    this.StartWaveSpawner(0);
    this.StartTimer();
  }

  public void ReceiveCacheWaveEvent(List<SpawnerIncident> spawnerIncident)
  {
    if (spawnerIncident == null)
      return;
    foreach (SpawnerIncident eventType in spawnerIncident)
      this.StartWaveEventFun(eventType);
  }

  public void ReadyStartNextWave(int uid, bool checkInterval)
  {
    if (uid != this.currentWave || this.IsEndStageWave(uid))
      return;
    int waveIndex = this.currentWave + 1;
    this.readyWave = waveIndex;
    if (!checkInterval)
      this.StartWaveImmediately(waveIndex);
    else
      this.CheckWaveTransitionConditions();
  }

  private void EnemyDeadEvent(EnemyUnit enemyUnit)
  {
    if (enemyUnit?.SpawnerObjCounter == null || this.m_spawnerData.roomData != Singleton<MapManager>.instance.activeRoom || enemyUnit?.SpawnerObjCounter == null)
      return;
    if (enemyUnit.SpawnerObjCounter.Equals((object) this))
    {
      this.DelSpawnerUnit((BaseUnit) enemyUnit);
      this.CheckEventCountInterval();
      this.CheckWaveTransitionConditions();
    }
    else
      this.CheckWaveTransitionConditions();
  }

  private void StartWaveEventFun(SpawnerIncident eventType)
  {
    if (this.m_spawnerData.roomData != Singleton<MapManager>.instance.activeRoom)
      return;
    if (!this.IsEndStageWave(this.currentWave))
    {
      int num = this.currentWave + 1;
      if (this.IsValidWaveIndex(num) && this.waveGroupSpawners[num].ContainIncidentEvent(eventType))
        this.HandleNextWaveEvent(num, eventType);
    }
    this.HandleCurrentWaveEvent(eventType);
  }

  private void HandleNextWaveEvent(int nextWave, SpawnerIncident eventType)
  {
    if (this.spawnerState == SpawnerState.Pause)
    {
      this.CachePausedWaveEvent(nextWave, eventType);
      this.CachePausedWaveIndex(nextWave);
    }
    else
      this.StartWaveSpawner(nextWave);
  }

  private void HandleCurrentWaveEvent(SpawnerIncident eventType)
  {
    if (this.spawnerState == SpawnerState.Pause)
    {
      this.CachePausedWaveEvent(this.currentWave, eventType);
    }
    else
    {
      if (!this.IsValidWaveIndex(this.currentWave))
        return;
      this.waveGroupSpawners[this.currentWave].ReceiveSpawnerEvent(eventType);
    }
  }

  protected override void SpawnerWaveItem() => throw new NotImplementedException();

  protected sealed override bool CheckSpawnerIsSecurity()
  {
    EnemyGroupAsset enemyGroupAsset = this.emySpawnerData.enemyGroupAsset;
    if (!((UnityEngine.Object) enemyGroupAsset != (UnityEngine.Object) null))
      return false;
    IWaveSpawnerNode[] waveSpawners = enemyGroupAsset.WaveSpawners;
    return waveSpawners != null && waveSpawners.Length != 0;
  }

  protected override void InitialCreditEarn()
  {
    this.initialCreditEarn = 100000f;
    this.CreditEarn = 100000f;
  }

  protected override bool NextWaveCondIsAgreed()
  {
    return this.readyWave > this.currentWave && this.CountInterIsEnough();
  }

  public override float GetSpawnerInternal()
  {
    return this.waveGroupSpawners == null ? 1f : this.waveGroupSpawners[this.currentWave].SpawnerInterval;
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

  public override bool IsClearAllEntityByState()
  {
    return (this.spawnerState & SpawnerState.NotSpawning) == this.spawnerState && this.enemyCalculateData.AllEmyIsClear();
  }

  public bool EmyClearWithWaveWait()
  {
    return this.CurrentEntityClear() && this.waveGroupSpawners[this.currentWave].allWaveSpawnerEnd && this.readyWave > this.currentWave;
  }

  public override bool CurrentEntityClear() => this.enemyCalculateData.AllEmyIsClear();

  protected override void RegisterObj(BeUnit unit, int itemCost, SpawnerItemData spawnerData)
  {
    if (unit == null)
    {
      LogManager.SpawnerLogError("EnemyUnit is null ");
    }
    else
    {
      if (!(unit is EnemyUnit enemyUnit) || enemyUnit.IsDead)
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, EnmType>("SpawnerEmyEvent", this.HadSpawnedObjCount, enemyUnit.EnemyLevelSht.EnmType);
      this.enemyCalculateData?.AddSpawnerEmy(enemyUnit);
    }
  }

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
    if (!LinqExtensions.IsNullOrEmpty<RORWaveSpawner>((IList<RORWaveSpawner>) this.waveGroupSpawners))
    {
      foreach (RORWaveSpawner waveGroupSpawner in this.waveGroupSpawners)
        waveGroupSpawner?.EndSpawner();
    }
    Opsive.Shared.Events.EventHandler.UnregisterEvent<SpawnerIncident>("SpawnerStartNextWave", new Action<SpawnerIncident>(this.StartWaveEventFun));
    base.EndSpawner();
  }

  public override void DelSpawnerUnit(BaseUnit beUnit)
  {
    lock (ROREnemyGroupSpawner.LockObj)
    {
      if (!(beUnit is EnemyUnit enemyUnit) || !enemyUnit.IsDead || enemyUnit.isDestroyed)
        return;
      base.DelSpawnerUnit(beUnit);
      this.enemyCalculateData.AddDelEmy(enemyUnit);
      this.CheckEventCountInterval();
      if ((this.spawnerState & SpawnerState.End) == this.spawnerState)
      {
        if (!this.enemyCalculateData.EnmIsClear(enemyUnit.EnemyLevelSht.EnmType))
          return;
        string clearEnemyEventName = this.GetClearEnemyEventName(enemyUnit.EnemyLevelSht.EnmType);
        if (!string.IsNullOrEmpty(clearEnemyEventName))
          Opsive.Shared.Events.EventHandler.ExecuteEvent<ROREnemyGroupSpawner>(clearEnemyEventName, this);
        if (enemyUnit.EnemyLevelSht.EnmType == EnmType.Epic)
          Singleton<RORSpawnManager>.instance.SetBossClear(true);
        this.CheckRoomClearState();
      }
      else
      {
        for (int index = 0; index <= this.currentWave; ++index)
        {
          if (index < this.waveGroupSpawners.Count)
            this.waveGroupSpawners[index]?.AddKillEmy(enemyUnit);
        }
        this.CheckWaveTransitionConditions();
        if (!this.CurrentEntityClear() || this.readyWave <= this.currentWave)
          return;
        this.CheckRoomClearState();
      }
    }
  }

  private void CheckEventCountInterval()
  {
    float aliveEmyPercent = this.GetAliveEmyPercent();
    if (this.currentWave > this.waveGroupSpawners.Count)
      return;
    this.waveGroupSpawners[this.currentWave].CheckEventCountInterval(aliveEmyPercent);
  }

  private string GetClearEnemyEventName(EnmType enmType)
  {
    if (enmType == EnmType.Epic)
      return "SpawnerBossClear";
    return enmType != EnmType.Ordinary ? "" : "SpawnerCreepClear";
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

  public bool IsEndStageWave(int uid) => uid == this.waveGroupSpawners.Count - 1;

  private bool CountInterIsEnough()
  {
    if (this.hadWave <= 0)
      return false;
    float countInterval = this.waveGroupSpawners[this.currentWave].countInterval;
    return (double) countInterval >= 0.0 && (double) this.GetAliveEmyPercent() <= (double) countInterval;
  }

  private float GetAliveEmyPercent()
  {
    return (float) (this.HadSpawnedObjCount - this.HadDestroyObjCount) / (float) this.waveGroupSpawners[this.currentWave].AllSpawnedUnitCounts;
  }

  public bool GetFarEnemyRangePos(
    RORSpawnerAdapter rorSpawnerAdapter,
    bool isFly,
    out Vector3 position)
  {
    position = Vector3.zero;
    if (!this.ValidateInputParameters(rorSpawnerAdapter))
      return false;
    Vector3 characterPosition = this.GetCachedCharacterPosition();
    (float minDistance, float maxDistance)? distanceConfiguration = this.GetDistanceConfiguration();
    if (!distanceConfiguration.HasValue)
      return false;
    float finalMinDistance = distanceConfiguration.Value.minDistance;
    float finalMaxDistance = distanceConfiguration.Value.maxDistance;
    Vector3 position1;
    return (this.TryGetWaveBasedPosition(rorSpawnerAdapter, characterPosition, distanceConfiguration.Value, out position1, out finalMinDistance, out finalMaxDistance) || this.TryGetRandomFarPosition(characterPosition, finalMinDistance, finalMaxDistance, out position1)) && this.ValidateAndSetFinalPosition(position1, characterPosition, finalMinDistance, finalMaxDistance, isFly, out position);
  }

  private bool ValidateInputParameters(RORSpawnerAdapter rorSpawnerAdapter)
  {
    if (rorSpawnerAdapter == null)
    {
      LogManager.LogError("@tdk ROREnemyGroupSpawner ValidateInputParameters: rorSpawnerAdapter is null");
      return false;
    }
    if ((UnityEngine.Object) this.emySpawnerData?.enemyGroupAsset == (UnityEngine.Object) null)
    {
      LogManager.LogError("@tdk ROREnemyGroupSpawner ValidateInputParameters: enemyGroupAsset is null");
      return false;
    }
    return !((UnityEngine.Object) Singleton<CharacterManager>.instance.CharacterObj == (UnityEngine.Object) null);
  }

  private Vector3 GetCachedCharacterPosition()
  {
    SelfObject beObject = Singleton<CharacterManager>.instance?.Character?.beObject;
    return (UnityEngine.Object) beObject != (UnityEngine.Object) null ? beObject.transform.position : Vector3.zero;
  }

  private (float minDistance, float maxDistance)? GetDistanceConfiguration()
  {
    EnemyGroupAsset enemyGroupAsset = this.emySpawnerData.enemyGroupAsset;
    return (UnityEngine.Object) enemyGroupAsset == (UnityEngine.Object) null ? new (float, float)?() : new (float, float)?((enemyGroupAsset.MinFarEmyDis, enemyGroupAsset.MaxFarEmyDis));
  }

  private bool TryGetWaveBasedPosition(
    RORSpawnerAdapter rorSpawnerAdapter,
    Vector3 characterPosition,
    (float minDistance, float maxDistance) distanceConfig,
    out Vector3 position,
    out float finalMinDistance,
    out float finalMaxDistance)
  {
    position = Vector3.zero;
    finalMinDistance = distanceConfig.minDistance;
    finalMaxDistance = distanceConfig.maxDistance;
    EnemyGroupAsset enemyGroupAsset = this.emySpawnerData.enemyGroupAsset;
    Vector3 waveOriginPosition;
    if (!enemyGroupAsset.FarEnemyByWave || (double) enemyGroupAsset.FraWaveDiameter <= 1.0 / 1000.0 || !this.GetOrCreateWaveOriginPosition(rorSpawnerAdapter, characterPosition, distanceConfig, out waveOriginPosition) || !this.TryGetRandomFarPosition(waveOriginPosition, 0.0f, enemyGroupAsset.FraWaveDiameter, out position))
      return false;
    finalMinDistance = 0.0f;
    finalMaxDistance += enemyGroupAsset.FraWaveDiameter;
    return true;
  }

  private RORWaveSpawner FindTargetGroupSpawner(RORSpawnerAdapter rorSpawnerAdapter)
  {
    RORWaveSpawner targetGroupSpawner = this.waveGroupSpawners?.Find((Predicate<RORWaveSpawner>) (x => x.ContainStageSpawner(rorSpawnerAdapter)));
    if (targetGroupSpawner != null)
      return targetGroupSpawner;
    LogManager.LogError("@tdk ROREnemyGroupSpawner FindTargetGroupSpawner: targetGroupSpawner is null");
    return targetGroupSpawner;
  }

  private bool GetOrCreateWaveOriginPosition(
    RORSpawnerAdapter rorSpawnerAdapter,
    Vector3 characterPosition,
    (float minDistance, float maxDistance) distanceConfig,
    out Vector3 waveOriginPosition)
  {
    if (this.farWaveOriPosDict == null)
      this.farWaveOriPosDict = new Dictionary<int, Vector3>();
    waveOriginPosition = Vector3.zero;
    if (!this.farWaveOriPosDict.TryGetValue(rorSpawnerAdapter.uid, out waveOriginPosition))
    {
      if (this.TryGetRandomFarPosition(characterPosition, distanceConfig.minDistance, distanceConfig.maxDistance, out waveOriginPosition))
      {
        this.farWaveOriPosDict[rorSpawnerAdapter.uid] = waveOriginPosition;
      }
      else
      {
        LogManager.LogError("@tdk ROREnemyGroupSpawner GetOrCreateWaveOriginPosition: Failed to create wave origin position");
        return false;
      }
    }
    return true;
  }

  private bool TryGetRandomFarPosition(
    Vector3 originPosition,
    float minDistance,
    float maxDistance,
    out Vector3 position)
  {
    return this.GetFraEnemyRandomPos(originPosition, minDistance, maxDistance, out position);
  }

  private bool ValidateAndSetFinalPosition(
    Vector3 targetPosition,
    Vector3 characterPosition,
    float minDistance,
    float maxDistance,
    bool isFly,
    out Vector3 finalPosition)
  {
    finalPosition = Vector3.zero;
    Vector3 pos1 = targetPosition.AstarPosFixed(isFly);
    if (!this.IsDistanceValid(this.CalculateHorizontalDistance(pos1, characterPosition), minDistance, maxDistance))
      return false;
    finalPosition = pos1;
    return true;
  }

  private float CalculateHorizontalDistance(Vector3 pos1, Vector3 pos2)
  {
    return new Vector3(pos1.x - pos2.x, 0.0f, pos1.z - pos2.z).magnitude;
  }

  private bool IsDistanceValid(float distance, float minDistance, float maxDistance)
  {
    return (double) distance >= (double) minDistance && (double) distance <= (double) maxDistance;
  }

  private bool GetFraEnemyRandomPos(
    Vector3 originPosition,
    float minDistance,
    float maxDistance,
    out Vector3 targetPosition)
  {
    targetPosition = Vector3.zero;
    if ((double) maxDistance <= (double) minDistance || (double) maxDistance <= 1.0 / 1000.0)
    {
      LogManager.LogError($"{"@tdk ROREnemyGroupSpawner"} GetFraEnemyRandomPos: Invalid distance parameters - min: {minDistance}, max: {maxDistance}");
      return false;
    }
    List<Vector3> points = IPool<Vector3>.Get();
    try
    {
      Util.GenerateRandomPointsInRing(originPosition, minDistance, maxDistance, 1, ref points);
      if (points.Count <= 0)
        return false;
      targetPosition = points[0];
      return true;
    }
    finally
    {
      IPool<Vector3>.Release(points);
    }
  }

  public bool IsNeedCheckFarEnemyRange()
  {
    EnemyGroupAsset enemyGroupAsset = this.emySpawnerData?.enemyGroupAsset;
    if ((UnityEngine.Object) enemyGroupAsset == (UnityEngine.Object) null || !enemyGroupAsset.IsNeedCheckFarEnemyRange() || Singleton<CharacterManager>.instance.Character == null)
      return false;
    Singleton<CharacterManager>.instance.Character.Invalid();
    return false;
  }

  public override void Dispose()
  {
    base.Dispose();
    this.enemyCalculateData?.Dispose();
    this.farWaveOriPosDict?.Clear();
    this._pausedWaveEvents?.Clear();
    this._pauseWaveIndexList?.Clear();
    if (!LinqExtensions.IsNullOrEmpty<RORWaveSpawner>((IList<RORWaveSpawner>) this.waveGroupSpawners))
    {
      foreach (RORWaveSpawner waveGroupSpawner in this.waveGroupSpawners)
        waveGroupSpawner?.Dispose();
      this.waveGroupSpawners?.Clear();
    }
    Opsive.Shared.Events.EventHandler.UnregisterEvent<EnemyUnit>("OnEnemyDieEvent", new Action<EnemyUnit>(this.EnemyDeadEvent));
    this.StopTimer();
  }
}
