// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.TetherCtrl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.Spawner;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Spawning;

public class TetherCtrl : TetherInter
{
  private Dictionary<int, TetherPoint> allTetherDict;
  private Dictionary<int, TetherPoint> activeTetherDict;
  private Dictionary<int, int> enemyTetherDict;
  private Dictionary<int, int> emyVolumDic;
  private Dictionary<int, List<int>> tetherEnemyDict;
  private Dictionary<int, (int, int)> tetherCalDic;
  private Transform tetherRootTrans;
  private EnemyUnit emyUnit;
  private NativeArrayPool<TetherCtrl.TetherRaycastData> _activeCheckDatas;
  private NativeArray<TetherCtrl.TetherRaycastData> _tempCheckDatas;
  private NativeArrayPool<RaycastCommand> _activeRaycastCommand;
  private NativeArray<RaycastCommand> _tempRaycastCommand;
  private NativeArrayPool<RaycastHit> _raycastHits;
  private NativeArray<RaycastHit> _tempRaycastHits;
  private List<TetherPoint> cacheTethers;
  private List<TetherCtrl.TetherRaycastData> checkList;
  private int activePointCount;
  private int activeSubPointCount;
  private Dictionary<int, Tuple<float, Vector3>> cachefilterData;
  private bool dirty;

  public void Initial(Transform tetherParent)
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<EnemyUnit>("OnEnemyDieEvent", new Action<EnemyUnit>(this.OnEnemyDieEventFun));
    this.tetherRootTrans = tetherParent;
    this.enemyTetherDict = new Dictionary<int, int>();
    this.tetherEnemyDict = new Dictionary<int, List<int>>();
    this.allTetherDict = new Dictionary<int, TetherPoint>();
    this.activeTetherDict = new Dictionary<int, TetherPoint>();
    this.emyVolumDic = new Dictionary<int, int>();
    this.tetherCalDic = new Dictionary<int, (int, int)>();
    this.cacheTethers = new List<TetherPoint>();
    this._activeCheckDatas = new NativeArrayPool<TetherCtrl.TetherRaycastData>();
    this._activeRaycastCommand = new NativeArrayPool<RaycastCommand>();
    this._raycastHits = new NativeArrayPool<RaycastHit>();
    int childCount = tetherParent.childCount;
    for (int index = 1; index <= childCount; ++index)
    {
      Transform child = tetherParent.GetChild(index - 1);
      if (child.gameObject.activeInHierarchy)
      {
        TetherPoint component = child.GetComponent<TetherPoint>();
        if ((bool) (UnityEngine.Object) component)
        {
          component.Init(index);
          this.allTetherDict[index] = component;
        }
      }
    }
    foreach (KeyValuePair<int, TetherPoint> keyValuePair in this.allTetherDict)
    {
      if ((bool) (UnityEngine.Object) keyValuePair.Value && keyValuePair.Value.subPoints.Count > 0)
        keyValuePair.Value.SetTetherRaycastData(this);
    }
    foreach (KeyValuePair<int, TetherPoint> keyValuePair in this.allTetherDict)
    {
      if ((bool) (UnityEngine.Object) keyValuePair.Value && keyValuePair.Value.subPoints.Count > 0)
        this.tetherCalDic[keyValuePair.Key] = (0, 0);
    }
    this.OnCullingChange();
  }

  private void OnCullingChange()
  {
    this.activeTetherDict.Clear();
    this.activeSubPointCount = 0;
    foreach (KeyValuePair<int, TetherPoint> keyValuePair in this.allTetherDict)
    {
      if (keyValuePair.Value.gameObject.activeSelf)
      {
        this.activeTetherDict[keyValuePair.Key] = keyValuePair.Value;
        this.activeSubPointCount += keyValuePair.Value.subPoints.Count;
      }
    }
    this.activePointCount = this.activeTetherDict.Count;
    if (this._tempCheckDatas.IsCreated)
      this._activeCheckDatas.Release(this._tempCheckDatas);
    if (this._tempRaycastCommand.IsCreated)
      this._activeRaycastCommand.Release(this._tempRaycastCommand);
    if (this._tempRaycastHits.IsCreated)
      this._raycastHits.Release(this._tempRaycastHits);
    this._tempCheckDatas = this._activeCheckDatas.Get(this.activeSubPointCount);
    this._tempRaycastCommand = this._activeRaycastCommand.Get(this.activeSubPointCount);
    this._tempRaycastHits = this._raycastHits.Get(this.activeSubPointCount);
    int index = 0;
    foreach (KeyValuePair<int, TetherPoint> keyValuePair in this.allTetherDict)
    {
      if (keyValuePair.Value.gameObject.activeSelf)
      {
        foreach (TetherCtrl.TetherRaycastData tetherRaycastData in keyValuePair.Value.TetherRaycastData)
        {
          this._tempCheckDatas[index] = (tetherRaycastData);
          ++index;
        }
      }
    }
  }

  private void OnEnemyDieEventFun(EnemyUnit enemy) => this.RmvEmyFromTP(enemy.UID);

  public bool GetPosInSmallTP(int emyUID, out int tetherID, out Vector3 pos)
  {
    pos = this.tetherRootTrans.position;
    if (!this.enemyTetherDict.TryGetValue(emyUID, out tetherID))
      return false;
    TetherPoint tetherPoint;
    if (!this.activeTetherDict.TryGetValue(tetherID, out tetherPoint))
    {
      LogManager.LogError($"没有发现ID={tetherID}的Tether配置");
      return false;
    }
    List<SubPoint> cachePassPoint = tetherPoint.cachePassPoint;
    // ISSUE: explicit non-virtual call
    if ((cachePassPoint != null ? ((cachePassPoint.Count) > 0 ? 1 : 0) : 0) == 0)
      return false;
    int randomArrayIndex = TPS.RunTime.Util.GetRandomArrayIndex(tetherPoint.cachePassPoint.Count);
    pos = tetherPoint.cachePassPoint[randomArrayIndex].targetTransform.position.AstarPosFixed(false);
    return true;
  }

  public bool GetPosInBigTP(int emyUID, int needVolume, out int tetherID, out Vector3 pos)
  {
    this.cachefilterData = this.cachefilterData ?? new Dictionary<int, Tuple<float, Vector3>>();
    this.cachefilterData.Clear();
    pos = this.tetherRootTrans.position;
    tetherID = 0;
    int num1;
    this.enemyTetherDict.TryGetValue(emyUID, out num1);
    foreach (KeyValuePair<int, TetherPoint> keyValuePair in this.activeTetherDict)
    {
      if (keyValuePair.Key != num1 && (double) keyValuePair.Value.curVolume >= (double) needVolume)
      {
        float visibility = keyValuePair.Value.visibility;
        Vector3 vec;
        if ((double) visibility > 0.0 && keyValuePair.Value.GetRandomPointFromCache(out vec))
          this.cachefilterData[keyValuePair.Key] = new Tuple<float, Vector3>(visibility, vec);
      }
    }
    if (this.cachefilterData.Count <= 0)
      return false;
    float num2 = 0.0f;
    foreach (KeyValuePair<int, Tuple<float, Vector3>> keyValuePair in this.cachefilterData)
    {
      if ((double) keyValuePair.Value.Item1 > (double) num2)
      {
        tetherID = keyValuePair.Key;
        pos = keyValuePair.Value.Item2;
        num2 = keyValuePair.Value.Item1;
      }
    }
    pos = pos.AstarPosFixed(false);
    return true;
  }

  public void AddEmyToTP(int emyID, int tetherID, int costVolume)
  {
    TetherPoint tetherPoint;
    if (!this.allTetherDict.TryGetValue(tetherID, out tetherPoint))
    {
      LogManager.LogError($"不存在TetherID={tetherID}的配置数据");
    }
    else
    {
      int num;
      if (this.enemyTetherDict.TryGetValue(emyID, out num) && num == tetherID)
        return;
      this.RmvEmyFromTP(emyID);
      this.emyVolumDic[emyID] = costVolume;
      tetherPoint.ChangeVolume(-costVolume);
      this.enemyTetherDict[emyID] = tetherID;
      List<int> intList;
      if (!this.tetherEnemyDict.TryGetValue(tetherID, out intList))
      {
        intList = new List<int>();
        this.tetherEnemyDict[tetherID] = intList;
      }
      if (intList.Contains(emyID))
        return;
      intList.Add(emyID);
    }
  }

  public void RmvEmyVolume(int emyID, int tetherID)
  {
    int num;
    if (!this.emyVolumDic.Remove(emyID, out num))
      return;
    TetherPoint tetherPoint;
    this.allTetherDict.TryGetValue(tetherID, out tetherPoint);
    if ((UnityEngine.Object) tetherPoint == (UnityEngine.Object) null)
      return;
    tetherPoint.ChangeVolume(num);
  }

  public void RmvEmyFromTP(int emyID)
  {
    int num;
    if (!this.enemyTetherDict.Remove(emyID, out num))
      return;
    this.RmvEmyVolume(emyID, num);
    List<int> intList;
    if (!this.tetherEnemyDict.TryGetValue(num, out intList) || !intList.Contains(emyID))
      return;
    intList.Remove(emyID);
  }

  public List<EnemyUnit> CheckTPEnemyCount(int tetherID)
  {
    List<EnemyUnit> enemyUnitList = new List<EnemyUnit>();
    List<int> intList;
    if (this.tetherEnemyDict.TryGetValue(tetherID, out intList))
    {
      for (int index = intList.Count - 1; index >= 0; --index)
      {
        EnemyUnit unit = Singleton<EnemyManager>.instance.GetUnit(intList[index]);
        if (unit == null || unit.Invalid())
          intList.RemoveAt(index);
        else
          enemyUnitList.Add(unit);
      }
    }
    return enemyUnitList;
  }

  public void SetDirty() => this.dirty = true;

  public void RefreshTPData()
  {
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    if (!(bool) (UnityEngine.Object) characterObj)
      return;
    Vector3 pointPos = characterObj.GetPointPos(TPSData.PointType.fixedChest);
    Dictionary<int, TetherPoint> allTetherDict = this.allTetherDict;
    if (allTetherDict == null || allTetherDict.Count <= 0)
      return;
    if (this.dirty)
    {
      this.OnCullingChange();
      this.dirty = false;
    }
    if (this.activePointCount <= 0)
      return;
    IJobParallelForExtensions.Schedule<TetherCtrl.RaycastResultJob>(new TetherCtrl.RaycastResultJob()
    {
      raycastsData = this._tempCheckDatas,
      Hits = this._tempRaycastHits
    }, this.activeSubPointCount, 128 /*0x80*/, RaycastCommand.ScheduleBatch(this._tempRaycastCommand, this._tempRaycastHits, 32 /*0x20*/, IJobParallelForExtensions.Schedule<TetherCtrl.TetherRaycastCommandsJob>(new TetherCtrl.TetherRaycastCommandsJob()
    {
      raycastData = this._tempCheckDatas,
      commands = this._tempRaycastCommand,
      charaPos = pointPos
    }, this.activeSubPointCount, 128 /*0x80*/))).Complete();
    foreach (KeyValuePair<int, TetherPoint> keyValuePair in this.activeTetherDict)
    {
      keyValuePair.Value.ResetCachePassPoint();
      this.tetherCalDic[keyValuePair.Key] = (0, 0);
    }
    int index1 = 0;
    int index2 = this.activeSubPointCount - 1;
    int length = this._tempCheckDatas.Length;
    while (index1 <= index2 && index1 < length && index2 < length)
    {
      TetherCtrl.TetherRaycastData firstNat = this._tempCheckDatas[index1];
      TetherCtrl.TetherRaycastData tetherRaycastData = this._tempCheckDatas[index2];
      (int, int) calData1;
      (int, int) calData2;
      if (!this.tetherCalDic.TryGetValue(firstNat.tetherUID, out calData1) || !this.tetherCalDic.TryGetValue(tetherRaycastData.tetherUID, out calData2))
      {
        ++index1;
        --index2;
      }
      else
      {
        this.ProcessSubPoint(firstNat, calData1, index1 != index2 ? new TetherCtrl.TetherRaycastData?(tetherRaycastData) : new TetherCtrl.TetherRaycastData?(), calData2);
        ++index1;
        --index2;
      }
    }
    foreach (KeyValuePair<int, (int, int)> keyValuePair in this.tetherCalDic)
    {
      TetherPoint tetherPoint;
      if (this.activeTetherDict.TryGetValue(keyValuePair.Key, out tetherPoint))
        tetherPoint.visibility = (float) keyValuePair.Value.Item2 / (float) keyValuePair.Value.Item1;
    }
  }

  private void ProcessSubPoint(
    TetherCtrl.TetherRaycastData firstNat,
    (int, int) calData1,
    TetherCtrl.TetherRaycastData? secNat,
    (int, int) calData2)
  {
    int num1 = calData1.Item1 + 1;
    int num2 = calData1.Item2 + (firstNat.isHit == (byte) 0 ? 1 : 0);
    TetherPoint tetherPoint1;
    if (this.activeTetherDict.TryGetValue(firstNat.tetherUID, out tetherPoint1))
    {
      tetherPoint1.SetSubPointState(firstNat.selfUID, firstNat.isHit == (byte) 0);
      this.tetherCalDic[firstNat.tetherUID] = (num1, num2);
    }
    if (!secNat.HasValue)
      return;
    int num3 = calData2.Item1 + 1;
    int num4 = calData2.Item2 + (secNat.Value.isHit == (byte) 0 ? 1 : 0);
    TetherPoint tetherPoint2;
    if (!this.activeTetherDict.TryGetValue(secNat.Value.tetherUID, out tetherPoint2))
      return;
    tetherPoint2.SetSubPointState(secNat.Value.selfUID, secNat.Value.isHit == (byte) 0);
    this.tetherCalDic[secNat.Value.tetherUID] = (num3, num4);
  }

  public List<TetherPoint> GetValidRateTPs(int needVolume, int filterEmyID = -1)
  {
    this.cacheTethers = this.cacheTethers ?? new List<TetherPoint>(30);
    lock (this.cacheTethers)
    {
      this.cacheTethers.Clear();
      int valueOrDefault = CollectionExtensions.GetValueOrDefault<int, int>((IReadOnlyDictionary<int, int>) this.enemyTetherDict, filterEmyID, -1);
      Dictionary<int, TetherPoint> allTetherDict = this.allTetherDict;
      // ISSUE: explicit non-virtual call
      if ((allTetherDict != null ? ((allTetherDict.Count) > 0 ? 1 : 0) : 0) != 0)
      {
        foreach (KeyValuePair<int, TetherPoint> keyValuePair in this.allTetherDict)
        {
          if ((double) keyValuePair.Value.visibility > 0.0 && (keyValuePair.Key == valueOrDefault || keyValuePair.Value.VomumeIsEnough(needVolume)))
            this.cacheTethers.Add(keyValuePair.Value);
        }
        if (this.cacheTethers.Count > 1)
          this.cacheTethers.Sort((Comparison<TetherPoint>) ((x, y) =>
          {
            if ((double) x.visibility < (double) y.visibility)
              return 1;
            return (double) x.visibility > (double) y.visibility ? -1 : 0;
          }));
      }
    }
    return this.cacheTethers;
  }

  public Dictionary<int, TetherPoint> GetAllTetherPts() => this.allTetherDict;

  public void Dispose()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<EnemyUnit>("OnEnemyDieEvent", new Action<EnemyUnit>(this.OnEnemyDieEventFun));
    if (this._tempCheckDatas.IsCreated)
      this._activeCheckDatas.Release(this._tempCheckDatas);
    this._activeCheckDatas?.Clear();
    if (this._tempRaycastCommand.IsCreated)
      this._activeRaycastCommand.Release(this._tempRaycastCommand);
    this._activeRaycastCommand?.Clear();
    if (this._tempRaycastHits.IsCreated)
      this._raycastHits.Release(this._tempRaycastHits);
    this._raycastHits?.Clear();
    this.tetherCalDic?.Clear();
    this.enemyTetherDict?.Clear();
    this.tetherEnemyDict?.Clear();
    this.allTetherDict?.Clear();
    this.activeTetherDict?.Clear();
    this.emyVolumDic?.Clear();
    this.cacheTethers?.Clear();
  }

  [BurstCompile]
  public struct TetherRaycastCommandsJob : IJobParallelFor
  {
    [ReadOnly]
    public NativeArray<TetherCtrl.TetherRaycastData> raycastData;
    [WriteOnly]
    public NativeArray<RaycastCommand> commands;
    [ReadOnly]
    public Vector3 charaPos;

    public void Execute(int i)
    {
      TetherCtrl.TetherRaycastData tetherRaycastData = this.raycastData[i];
      Vector3 vector3 = this.charaPos - tetherRaycastData.startPos;
      this.commands[i] = new RaycastCommand(tetherRaycastData.startPos, vector3.normalized, vector3.magnitude, ((int) tetherRaycastData.layerMask));
    }
  }

  [BurstCompile]
  private struct RaycastResultJob : IJobParallelFor
  {
    public NativeArray<TetherCtrl.TetherRaycastData> raycastsData;
    [ReadOnly]
    public NativeArray<RaycastHit> Hits;

    public void Execute(int i)
    {
      TetherCtrl.TetherRaycastData tetherRaycastData = this.raycastsData[i];
      byte num = (double) math.lengthsq((float3) this.Hits[i].normal) > 0.0 ? (byte) 1 : (byte) 0;
      if ((int) tetherRaycastData.isHit == (int) num)
        return;
      tetherRaycastData.isHit = num;
      this.raycastsData[i] = (tetherRaycastData);
    }
  }

  public struct TetherRaycastData
  {
    public int tetherUID;
    public int selfUID;
    public Vector3 startPos;
    public LayerMask layerMask;
    public byte isHit;
  }
}
