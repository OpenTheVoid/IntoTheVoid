// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TargetManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPSData;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class TargetManager : ITargetingDataProvider
{
  private CharacterLockTargetDataJobs parent;
  private JobCoordinator jobCoordinator;
  private bool jobSystemInitialized;
  private Dictionary<int, BeUnit> targetCache;
  private List<BeUnit> cachedBeUnitList;
  private float lastCacheUpdateTime;
  private const float CACHE_UPDATE_INTERVAL = 0.1f;
  private NativeArray<float> disWeightCurve;
  private NativeArray<float> angleWeightCurve;
  private bool isInit;

  public TargetManager(CharacterLockTargetDataJobs parent)
  {
    this.parent = parent;
    this.Init();
  }

  private void Init()
  {
    this.jobCoordinator = new JobCoordinator((ITargetingDataProvider) this);
    this.jobSystemInitialized = true;
    this.targetCache = new Dictionary<int, BeUnit>();
    this.cachedBeUnitList = new List<BeUnit>();
  }

  public void UnInit()
  {
    this.jobCoordinator?.Dispose();
    this.targetCache?.Clear();
    this.cachedBeUnitList?.Clear();
    this.jobSystemInitialized = false;
    if (this.disWeightCurve.IsCreated)
      this.disWeightCurve.Dispose();
    if (!this.angleWeightCurve.IsCreated)
      return;
    this.angleWeightCurve.Dispose();
  }

  public TargetResults FindTargets(
    RaycastHit[] raycastHits,
    int hitCount,
    int hitCountWithBlock,
    bool finalUseSmartAim)
  {
    if (!this.jobSystemInitialized)
      this.Init();
    try
    {
      this.jobCoordinator.ScheduleAllJobs(raycastHits, hitCount, hitCountWithBlock, finalUseSmartAim).Complete();
      return this.jobCoordinator.ProcessResults();
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("目标查找失败: " + ex.Message));
      return new TargetResults();
    }
  }

  public List<BeUnit> GetAllUnit()
  {
    this.UpdateAllUnitCache();
    this.cachedBeUnitList.Clear();
    foreach (KeyValuePair<int, BeUnit> keyValuePair in this.targetCache)
    {
      int num;
      BeUnit beUnit;
      keyValuePair.Deconstruct(out num, out beUnit);
      this.cachedBeUnitList.Add(beUnit);
    }
    return this.cachedBeUnitList;
  }

  public BeUnit GetTargetByUid(int uid)
  {
    this.UpdateAllUnitCache();
    BeUnit targetByUid;
    this.targetCache.TryGetValue(uid, out targetByUid);
    return targetByUid;
  }

  private void UpdateAllUnitCache()
  {
    if ((double) Time.time - (double) this.lastCacheUpdateTime < 0.10000000149011612)
      return;
    this.targetCache.Clear();
    IReadOnlyList<EnemyUnit> allUnit1 = Singleton<EnemyManager>.GetInstance().GetAllUnit();
    if (allUnit1 != null)
    {
      foreach (EnemyUnit enemyUnit in (IEnumerable<EnemyUnit>) allUnit1)
      {
        if (enemyUnit != null && !enemyUnit.Invalid())
          this.targetCache[enemyUnit.UID] = (BeUnit) enemyUnit;
      }
    }
    IReadOnlyList<InteractiveUnit> allUnit2 = Singleton<InteractiveManager>.GetInstance().GetAllUnit();
    if (allUnit2 != null)
    {
      foreach (InteractiveUnit interactiveUnit in (IEnumerable<InteractiveUnit>) allUnit2)
      {
        if (interactiveUnit != null && !interactiveUnit.Invalid())
          this.targetCache[interactiveUnit.UID] = (BeUnit) interactiveUnit;
      }
    }
    this.lastCacheUpdateTime = Time.time;
  }

  public CameraData GetCameraData()
  {
    Camera mainCamera = this.parent.mainCamera;
    float attrValue = this.parent.Character.GetAttrValue(AttributeType.AARange, AttributeStateType.Final, false);
    Vector3 vector3 = this.parent.GetSmartAimArea() * attrValue;
    return new CameraData()
    {
      position = (float3) mainCamera.transform.position,
      forward = (float3) mainCamera.transform.forward,
      viewProjectionMatrix = (float4x4) (mainCamera.projectionMatrix * mainCamera.worldToCameraMatrix),
      screenWidth = (float) Screen.width,
      screenHeight = (float) Screen.height,
      halfAreaX = vector3.x * 0.5f,
      halfAreaY = vector3.y * 0.5f
    };
  }

  public PlayerData GetPlayerData()
  {
    SelfUnit character = this.parent.Character;
    Vector3 pointPos = character.beObject.GetPointPos(TPSData.PointType.chest);
    float attrValue1 = character.GetAttrValue(AttributeType.AutoFireDistance, AttributeStateType.Final, false);
    float attrValue2 = character.GetAttrValue(AttributeType.OutOfDistance, AttributeStateType.Final, false);
    float num = Mathf.Max(attrValue2 + 10f, 100f);
    GameSettingAsset settingAsset = Singleton<GameSettingManager>.GetInstance().settingAsset;
    if ((UnityEngine.Object) settingAsset != (UnityEngine.Object) null && !this.isInit)
    {
      this.disWeightCurve = new NativeArray<float>(1001, Allocator.Persistent);
      for (int index = 0; index <= 1000; ++index)
        this.disWeightCurve[index] = (settingAsset.DisWeightCurve.Evaluate((float) index / 1000f));
      this.angleWeightCurve = new NativeArray<float>(1001, Allocator.Persistent);
      for (int index = 0; index <= 1000; ++index)
        this.angleWeightCurve[index] = (settingAsset.AngleWeightCurve.Evaluate((float) index / 1000f));
      this.isInit = true;
    }
    return new PlayerData()
    {
      chestPoint = (float3) pointPos,
      forward = (float3) character.beObject.transform.forward,
      up = (float3) character.beObject.transform.up,
      attackDistance = attrValue1,
      outOfRangeDistance = attrValue2,
      rayCastMaxDistance = num,
      disWeightCurve = this.disWeightCurve,
      angleWeightCurve = this.angleWeightCurve
    };
  }
}
