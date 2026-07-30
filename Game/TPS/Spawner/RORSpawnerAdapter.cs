// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.RORSpawnerAdapter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Map;
using TPSData;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace TPS.Spawner;

public class RORSpawnerAdapter
{
  public CancellationTokenSource m_source;
  private readonly SpawnerBase m_spawner;
  private Action<BeUnit, int, SpawnerItemData> m_spawnerCBFun;
  private Action<SpawnerEntityEndStatus> m_spawnerWaveEndFun;
  private static int SingleEntityLoadMaxTime = 2;
  private readonly List<LoopItemData> loopDatas;
  private readonly List<SpawnerItemData> allSpawnerData;
  private bool isDispose;
  private bool isEnd;
  private bool showEntity;
  private static int UID = 0;
  private bool spawnerFinish;
  private int needLoadCount;
  private int hadLoadCount;

  public SpawnerEntityEndStatus endStatus { set; get; }

  public int uid { get; private set; }

  public RORSpawnerAdapter(
    SpawnerBase spawner,
    CancellationTokenSource source,
    Action<BeUnit, int, SpawnerItemData> spawnerCb,
    Action<SpawnerEntityEndStatus> spawnerEndCb,
    bool isShowEntity = true)
  {
    this.loopDatas = new List<LoopItemData>();
    this.allSpawnerData = new List<SpawnerItemData>();
    this.m_spawner = spawner;
    this.endStatus = SpawnerEntityEndStatus.ReadyNextWave;
    this.m_source = source;
    this.m_spawnerCBFun = spawnerCb;
    this.m_spawnerWaveEndFun = spawnerEndCb;
    this.isDispose = false;
    this.isEnd = false;
    this.showEntity = isShowEntity;
    this.uid = this.GetUniqueID();
  }

  private int GetUniqueID()
  {
    if (RORSpawnerAdapter.UID >= int.MaxValue)
      Interlocked.Exchange(ref RORSpawnerAdapter.UID, 0);
    return Interlocked.Increment(ref RORSpawnerAdapter.UID);
  }

  public async UniTaskVoid SpawnerItems(List<LoopItemData> itemDataList)
  {
    RORSpawnerAdapter rorSpawnerAdapter = this;
    if (RoomManagerDemo.IsInRoom && Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      return;
    if (rorSpawnerAdapter.m_spawner == null || itemDataList == null || itemDataList.Count <= 0)
    {
      rorSpawnerAdapter.endStatus = SpawnerEntityEndStatus.End;
      Action<SpawnerEntityEndStatus> spawnerWaveEndFun = rorSpawnerAdapter.m_spawnerWaveEndFun;
      if (spawnerWaveEndFun == null)
        return;
      spawnerWaveEndFun(rorSpawnerAdapter.endStatus);
    }
    else if (rorSpawnerAdapter.m_source == null || rorSpawnerAdapter.m_source.Token.IsCancellationRequested)
    {
      rorSpawnerAdapter.endStatus = SpawnerEntityEndStatus.End;
      Action<SpawnerEntityEndStatus> spawnerWaveEndFun = rorSpawnerAdapter.m_spawnerWaveEndFun;
      if (spawnerWaveEndFun == null)
        return;
      spawnerWaveEndFun(rorSpawnerAdapter.endStatus);
    }
    else
    {
      rorSpawnerAdapter.spawnerFinish = false;
      rorSpawnerAdapter.loopDatas.AddRange((IEnumerable<LoopItemData>) itemDataList);
      UniRx.Async.UniTaskExtensions.Forget(rorSpawnerAdapter.StartSpawner(itemDataList));
      // ISSUE: reference to a compiler-generated method
      await UniTask.WaitUntil(new Func<bool>(rorSpawnerAdapter.\u003CSpawnerItems\u003Eb__24_0), cancellationToken: rorSpawnerAdapter.m_source.Token);
      Action<SpawnerEntityEndStatus> spawnerWaveEndFun = rorSpawnerAdapter.m_spawnerWaveEndFun;
      if (spawnerWaveEndFun == null)
        return;
      spawnerWaveEndFun(rorSpawnerAdapter.endStatus);
    }
  }

  [CompilerGenerated]
  private bool \u003CSpawnerItems\u003Eb__24_0()
  {
    return this.spawnerFinish || this.m_spawner.spawnerState == SpawnerState.End;
  }

  private async UniTask StartSpawner(List<LoopItemData> itemData)
  {
    int index = 10;
    this.endStatus = SpawnerEntityEndStatus.ReadyNextWave;
    try
    {
      this.needLoadCount = 0;
      this.hadLoadCount = 0;
      foreach (LoopItemData loopItemData in itemData)
      {
        LoopItemData item = loopItemData;
        LoopItemData spawnTarget = item;
        int count = item.spawnerCount;
        if (count > 0)
        {
          for (int i = 0; i < count; ++i)
          {
            ++index;
            try
            {
              await UniTask.Delay(index, cancellationToken: this.m_source.Token);
              await UniTask.WaitWhile((Func<bool>) (() => (double) GameGlobalManager.GlobalTimeScale <= 0.0), cancellationToken: this.m_source.Token);
              if (this.m_spawner.spawnerState == SpawnerState.End)
              {
                this.endStatus = SpawnerEntityEndStatus.End;
                return;
              }
              if (spawnTarget != null)
              {
                int itemCost;
                if (!this.ContinueSpawnByCredit(spawnTarget, i, out itemCost))
                  return;
                if (this.isDispose || this.isEnd)
                {
                  this.spawnerFinish = true;
                  return;
                }
                if (this.m_spawner.spawnerState == SpawnerState.End)
                  return;
                Vector3 vec;
                Transform trans;
                UltimateSpawner.Spawning.Spawner bound;
                bool spawnerPosData = this.FindSpawnerPosData(item, out vec, out trans, out bound);
                if (!spawnerPosData)
                {
                  int waitTime;
                  if (this.IsNeedWaitWhileCantGetSpawnerPos(item, out waitTime))
                  {
                    for (; this.m_spawner.spawnerState != SpawnerState.End && !spawnerPosData; spawnerPosData = this.FindSpawnerPosData(item, out vec, out trans, out bound))
                      await UniTask.Delay(waitTime, cancellationToken: this.m_source.Token);
                    if (this.m_spawner.spawnerState == SpawnerState.End)
                      return;
                  }
                  else
                    break;
                }
                SpawnerItemData spawnerData = this.WrapSpawnerItemData(spawnTarget, this.m_spawner.m_spawnerData.posType, new Vector3?(vec), trans, bound);
                if (spawnerData != null)
                {
                  if (spawnerData.isValid)
                  {
                    spawnerData.itemCost = itemCost;
                    spawnerData.entityLoadEnd = false;
                    this.LoadEntity(spawnerData);
                    await UniTask.Delay((int) ((double) this.m_spawner.GetSpawnerInternal() * 1000.0), cancellationToken: this.m_source.Token);
                  }
                  else
                    break;
                }
                else
                  break;
              }
            }
            catch (OperationCanceledException ex)
            {
              this.endStatus = SpawnerEntityEndStatus.End;
              return;
            }
          }
          spawnTarget = (LoopItemData) null;
          item = (LoopItemData) null;
        }
      }
    }
    catch (TimeoutException ex)
    {
      LogManager.SpawnerLogError($"Spawner生成过程超时,WaitTime={RORSpawnerAdapter.SingleEntityLoadMaxTime * this.needLoadCount}");
      this.endStatus = SpawnerEntityEndStatus.End;
    }
    catch (Exception ex)
    {
      LogManager.SpawnerLogError("生成过程发生异常: " + ex.Message);
      this.endStatus = SpawnerEntityEndStatus.End;
    }
    finally
    {
      this.spawnerFinish = true;
    }
  }

  private void LoadEntity(SpawnerItemData spawnerData)
  {
    if (!spawnerData.isValid)
    {
      spawnerData.entityLoadEnd = true;
    }
    else
    {
      ++this.needLoadCount;
      bool needAStarProjecting;
      Vector3 spawnPos = this.GetSpawnPos(spawnerData, out needAStarProjecting);
      BeUnit beUnit1;
      if (spawnerData.loopData.poolType == PoolType.EnemySht)
      {
        int order = spawnerData.loopData.order;
        if (this.m_spawner is ROREnemySpawner spawner)
          spawner.GetEnemyLv(spawnerData.excelID, ref order);
        EnemyManager instance = Singleton<EnemyManager>.GetInstance();
        int excelId = spawnerData.excelID;
        Vector3 spawnerPos = spawnPos;
        SpawnerItemData userdata1 = spawnerData;
        CreateBeObjectSuccessCallback CallBack = (CreateBeObjectSuccessCallback) (beObject =>
        {
          // ISSUE: explicit non-virtual call
          if ((beObject.beUnit is EnemyUnit beUnit3 ? (beUnit3.Userdata) : (object) null) is SpawnerItemData userdata3)
          {
            userdata3.entityLoadEnd = true;
            ReferencePool.Release((IReference) userdata3);
          }
          else
            LogManager.LogError($"Spawner创建怪物回包UserData数据不正确 {beUnit3?.Userdata.GetType()}");
          this.SpawnerCallBack(beObject);
        });
        int enemyLv = order;
        bool flag = needAStarProjecting;
        int num1 = this.showEntity ? 1 : 0;
        int num2 = flag ? 1 : 0;
        beUnit1 = (BeUnit) instance.CreateEnemyAsync(excelId, spawnerPos, userdata: (object) userdata1, CallBack: CallBack, enemyLv: enemyLv, visible: num1 != 0, needAStarProjecting: num2 != 0);
      }
      else
        beUnit1 = spawnerData.loopData.poolType != PoolType.InteractionSht ? (BeUnit) Singleton<EntityManager>.GetInstance().CreateEntityAsync(spawnerData.excelID, spawnPos, Quaternion.identity, userdata: (object) spawnerData, callBack: (CreateBeObjectSuccessCallback) (beObject =>
        {
          // ISSUE: explicit non-virtual call
          if ((beObject.beUnit is EntityUnit beUnit5 ? (beUnit5.Userdata) : (object) null) is SpawnerItemData userdata5)
          {
            userdata5.entityLoadEnd = true;
            ReferencePool.Release((IReference) userdata5);
          }
          else
            LogManager.LogError($"Spawner创建实体回包UserData数据不正确 {beUnit5?.Userdata.GetType()}");
          this.SpawnerCallBack(beObject);
        })) : (BeUnit) Singleton<InteractiveManager>.GetInstance().Create(spawnerData.excelID, spawnPos, Quaternion.identity, (object) spawnerData, (CreateBeObjectSuccessCallback) (beObject =>
        {
          // ISSUE: explicit non-virtual call
          if ((beObject.beUnit is InteractiveUnit beUnit7 ? (beUnit7.Userdata) : (object) null) is SpawnerItemData userdata7)
          {
            userdata7.entityLoadEnd = true;
            ReferencePool.Release((IReference) userdata7);
          }
          else
            LogManager.LogError($"Spawner创建交互物回包UserData数据不正确 {beUnit7?.Userdata.GetType()}");
          this.SpawnerCallBack(beObject);
        }), this.showEntity);
      if (beUnit1 != null)
        return;
      spawnerData.entityLoadEnd = true;
    }
  }

  private void SpawnerCallBack(BeObject beObject)
  {
    ++this.hadLoadCount;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
      LogManager.SpawnerLogError("Entity BeObject ==null");
    else if (!(beObject.beUnit is ISpawnableTarget beUnit))
      LogManager.SpawnerLogError($"Spanwer 数据不正确 type={beObject.beUnit.GetType()}");
    else if (beUnit.Userdata is SpawnerItemData userdata)
    {
      beObject.transform.rotation = userdata.GetObjRot();
      beUnit.SpawnerObjCounter = (ICounter) this.m_spawner;
      beUnit.RoomBase = userdata.room;
      Action<BeUnit, int, SpawnerItemData> spawnerCbFun = this.m_spawnerCBFun;
      if (spawnerCbFun == null)
        return;
      spawnerCbFun(beObject.beUnit, userdata.itemCost, userdata);
    }
    else
      LogManager.SpawnerLogError($"Spanwer userData 类型不正确 type={beUnit.Userdata.GetType()}");
  }

  private Vector3 GetSpawnPos(SpawnerItemData spawnerData, out bool needAStarProjecting)
  {
    needAStarProjecting = true;
    if (spawnerData == null)
    {
      LogManager.LogError("spawnerData ==null");
      return Vector3.zero;
    }
    PoolType poolType = spawnerData.loopData.poolType;
    Vector3 vec = spawnerData.GetObjPos();
    switch (poolType)
    {
      case PoolType.EnemySht:
        needAStarProjecting = spawnerData.NeedAStarProjecting();
        break;
      case PoolType.EntitySht:
        EntitySht entitySht = Singleton<ExcelDataLoader>.instance.Get<EntitySht>(spawnerData.excelID);
        if (entitySht != null && entitySht.Mapping != 1)
        {
          vec = vec.AstarPosFixed(false);
          break;
        }
        break;
      case PoolType.InteractionSht:
        InteractionLevelSht interactionLevelSht = Singleton<ExcelDataLoader>.instance.Get<InteractionLevelSht>(spawnerData.excelID);
        if (interactionLevelSht == null || interactionLevelSht.Projecting == 1)
          return vec;
        vec = vec.AstarPosFixed(false);
        break;
    }
    return vec;
  }

  private bool ContinueSpawnByCredit(LoopItemData loopData, int index, out int itemCost)
  {
    itemCost = loopData.GetItemCost(index);
    if (this.m_spawner.CostIsEnough(itemCost))
      return true;
    this.endStatus = this.m_spawner.waveSpawnerCount <= 0 ? SpawnerEntityEndStatus.End : SpawnerEntityEndStatus.ReadyNextWave;
    this.spawnerFinish = true;
    return false;
  }

  private SpawnerItemData WrapSpawnerItemData(
    LoopItemData loopData,
    SpawnerPosType posType,
    Vector3? point = null,
    Transform trans = null,
    UltimateSpawner.Spawning.Spawner bond = null)
  {
    if (this.m_spawner.spawnerState == SpawnerState.End)
      return (SpawnerItemData) null;
    if (loopData.poolType == PoolType.EnemySht && !GlobalConfig.instance.spawnerEnemy)
      return (SpawnerItemData) null;
    string prefabPath = loopData.GetPrefabPath();
    int itemId = loopData.itemId;
    if (string.IsNullOrEmpty(prefabPath))
    {
      LogManager.SpawnerLogError(this.m_spawner, "dont found found prefab:" + prefabPath);
      return (SpawnerItemData) null;
    }
    SpawnerItemData spawnerItemData = this.GetSpawnerItemData();
    spawnerItemData.ResetData(itemId);
    this.allSpawnerData.Add(spawnerItemData);
    RoomBase roomBase = this.m_spawner.m_spawnerData.roomData;
    switch (posType)
    {
      case SpawnerPosType.Vector:
        spawnerItemData.SetPointData(roomBase, loopData, prefabPath, point.Value);
        break;
      case SpawnerPosType.Bonds:
        if (roomBase == null)
          roomBase = bond is SpawnWeigthInterface spawnWeigthInterface ? spawnWeigthInterface.roomBase : (RoomBase) null;
        spawnerItemData.SetBoundData(roomBase, loopData, prefabPath, bond);
        break;
    }
    return spawnerItemData;
  }

  private bool IsNeedWaitWhileCantGetSpawnerPos(LoopItemData loopData, out int waitTime)
  {
    waitTime = 0;
    SpawnerSht spawnerSht = this.m_spawner.m_spawnerData.spawnerSht;
    if ((spawnerSht != null ? (spawnerSht.SpawnerType == TPSData.SpawnerType.VastLandRogue ? 1 : 0) : 0) != 0)
    {
      waitTime = 5000;
      return true;
    }
    if (!(this.m_spawner is IEnemyGroup spawner) || !spawner.IsNeedCheckFarEnemyRange())
      return false;
    waitTime = 5000;
    return true;
  }

  private bool FindSpawnerPosData(
    LoopItemData loopData,
    out Vector3 vec,
    out Transform trans,
    out UltimateSpawner.Spawning.Spawner bound)
  {
    vec = Vector3.zero;
    trans = (Transform) null;
    bound = (UltimateSpawner.Spawning.Spawner) null;
    switch (this.m_spawner.m_spawnerData.posType)
    {
      case SpawnerPosType.Vector:
        if (this.m_spawner is IEnemyGroup spawner && spawner.IsNeedCheckFarEnemyRange())
          return this.GetEnemyGroupPos(spawner, loopData, out vec);
        vec = loopData.point;
        return true;
      case SpawnerPosType.Bonds:
        string areaName = loopData.areaName;
        if (string.IsNullOrEmpty(areaName))
          areaName = this.m_spawner.m_spawnerData.GetAreaName;
        bound = this.m_spawner.GetBoundSpawner(areaName);
        return (UnityEngine.Object) bound != (UnityEngine.Object) null;
      default:
        return false;
    }
  }

  private bool GetEnemyGroupPos(IEnemyGroup groupSpawner, LoopItemData loopData, out Vector3 vec)
  {
    vec = loopData.point;
    EnemyLevelSht enemyLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<EnemyLevelSht>(loopData.itemId);
    if (enemyLevelSht != null)
    {
      if (groupSpawner.IsNeedCheckFarEnemyRange())
      {
        Vector3 position;
        if (!groupSpawner.GetFarEnemyRangePos(this, enemyLevelSht.Fly == 1, out position))
          return false;
        vec = position;
        return true;
      }
    }
    else
      LogManager.LogError($"[EnemyLevelSht] 找不到id : [{loopData.itemId}]");
    return true;
  }

  private SpawnerItemData GetSpawnerItemData() => ReferencePool.Acquire<SpawnerItemData>();

  private void ReleaseAndClearLoopDatas()
  {
    if (!LinqExtensions.IsNullOrEmpty<LoopItemData>((IList<LoopItemData>) this.loopDatas))
    {
      // ISSUE: explicit non-virtual call
      foreach (IReference ireference in this.loopDatas.Where<LoopItemData>((Func<LoopItemData, bool>) (data => (data != null ? ((data.IsRelease) ? 1 : 0) : 1) == 0)))
        ReferencePool.Release(ireference);
    }
    this.loopDatas?.Clear();
  }

  private void ReleaseAndClearAllSpawnerData()
  {
    if (!LinqExtensions.IsNullOrEmpty<SpawnerItemData>((IList<SpawnerItemData>) this.allSpawnerData))
    {
      // ISSUE: explicit non-virtual call
      foreach (IReference ireference in this.allSpawnerData.Where<SpawnerItemData>((Func<SpawnerItemData, bool>) (data => (data != null ? ((data.IsRelease) ? 1 : 0) : 1) == 0)))
        ReferencePool.Release(ireference);
    }
    this.allSpawnerData.Clear();
  }

  public void EndSpawner()
  {
    this.ReleaseAndClearLoopDatas();
    this.isEnd = true;
  }

  public void Dispose()
  {
    this.m_spawnerCBFun = (Action<BeUnit, int, SpawnerItemData>) null;
    this.m_spawnerWaveEndFun = (Action<SpawnerEntityEndStatus>) null;
    this.ReleaseAndClearLoopDatas();
    this.ReleaseAndClearAllSpawnerData();
    this.isEnd = true;
    this.isDispose = true;
  }
}
