// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.JobCoordinator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Game;
using System;
using System.Collections.Generic;
using TPS.RunTime.JobSystem;
using TPSData;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class JobCoordinator : IDisposable
{
  private ITargetingDataProvider dataProvider;
  private NativeArray<TargetJobResult> raycastResults;
  private NativeArray<TargetJobResult> finalResults;
  private NativeArray<ProjectionJobData> targetData;
  private NativeArray<ProjectionTargetJobResult> projectionResults;
  private NativeArray<RaycastHit> smartSelectRaycastHitInfos;
  private NativeArray<RaycastCommand> smartSelectRaycastCommands;
  private NativeArray<ProjectionTargetJobResult> finalProjectionResults;
  private SelectRaycastJob selectRaycastJob;
  private ProjectionJob projectionJob;
  private JobHandle selectRaycastHandle;
  private JobHandle projectionHandle;
  private JobHandle combinedHandle;
  private bool isInit;
  private int curRayCount;
  private int curProjectionCount;

  public JobCoordinator(ITargetingDataProvider provider)
  {
    this.dataProvider = provider;
    this.InitializeNativeArrays();
  }

  private void InitializeNativeArrays()
  {
    this.raycastResults = new NativeArray<TargetJobResult>(200, Allocator.Persistent);
    this.finalResults = new NativeArray<TargetJobResult>(200, Allocator.Persistent);
    this.targetData = new NativeArray<ProjectionJobData>(100, Allocator.Persistent);
    this.projectionResults = new NativeArray<ProjectionTargetJobResult>(100, Allocator.Persistent);
    this.smartSelectRaycastHitInfos = new NativeArray<RaycastHit>(100, Allocator.Persistent);
    this.smartSelectRaycastCommands = new NativeArray<RaycastCommand>(100, Allocator.Persistent);
    this.finalProjectionResults = new NativeArray<ProjectionTargetJobResult>(100, Allocator.Persistent);
    this.isInit = true;
  }

  public void Dispose()
  {
    this.combinedHandle.Complete();
    if (this.raycastResults.IsCreated)
      this.raycastResults.Dispose();
    if (this.finalResults.IsCreated)
      this.finalResults.Dispose();
    if (this.targetData.IsCreated)
      this.targetData.Dispose();
    if (this.smartSelectRaycastHitInfos.IsCreated)
      this.smartSelectRaycastHitInfos.Dispose();
    if (this.projectionResults.IsCreated)
      this.projectionResults.Dispose();
    if (this.smartSelectRaycastCommands.IsCreated)
      this.smartSelectRaycastCommands.Dispose();
    if (this.finalProjectionResults.IsCreated)
      this.finalProjectionResults.Dispose();
    this.isInit = false;
  }

  public JobHandle ScheduleAllJobs(
    RaycastHit[] raycastHits,
    int hitCount,
    int hitCountWithBlock,
    bool finalUseSmartAim)
  {
    if (!this.isInit)
    {
      this.curRayCount = 0;
      this.curProjectionCount = 0;
      throw new InvalidOperationException("JobCoordinator not initialized");
    }
    if (raycastHits == null || raycastHits.Length == 0)
    {
      this.curRayCount = 0;
      this.curProjectionCount = 0;
      return new JobHandle();
    }
    CameraData cameraData = this.dataProvider.GetCameraData();
    PlayerData playerData = this.dataProvider.GetPlayerData();
    bool raycastHandle = this.TryCreateRaycastHandle(raycastHits, hitCount, hitCountWithBlock, cameraData, playerData, out this.selectRaycastHandle);
    bool projectionHandle = this.TryCreateProjectionHandle(finalUseSmartAim, cameraData, playerData, out this.projectionHandle);
    this.combinedHandle = raycastHandle ? (projectionHandle ? JobHandle.CombineDependencies(this.selectRaycastHandle, this.projectionHandle) : this.selectRaycastHandle) : (projectionHandle ? this.projectionHandle : new JobHandle());
    return this.combinedHandle;
  }

  private bool TryCreateRaycastHandle(
    RaycastHit[] raycastHits,
    int hitCount,
    int hitCountWithBlock,
    CameraData cameraData,
    PlayerData playerData,
    out JobHandle handle)
  {
    this.curRayCount = hitCount;
    if (hitCount == 0)
    {
      handle = new JobHandle();
      return false;
    }
    for (int index = 0; index < hitCount; ++index)
    {
      RaycastHit raycastHit = raycastHits[index];
      TargetJobResult targetJobResult = this.raycastResults[index] with
      {
        hitInfo = raycastHit,
        colliderPosition = (float3) raycastHit.collider.transform.position,
        distance = raycastHit.distance,
        layer = raycastHit.collider.gameObject.layer,
        isValid = true
      };
      BeUnit beUnit = raycastHit.collider.gameObject.TryGetBeUnit();
      bool flag = beUnit != null && !beUnit.IsDead && (UnityEngine.Object) beUnit.beObject != (UnityEngine.Object) null;
      targetJobResult.beUnitIsValid = flag;
      if (flag)
      {
        targetJobResult.beUnitIsCharaCamp = beUnit.IsCharacterCamp();
        targetJobResult.hasAimLockTriggerMark = (UnityEngine.Object) GameObjectExtensions.GetCachedComponent<AimLockTriggerMark>(raycastHit.collider.gameObject) != (UnityEngine.Object) null;
        targetJobResult.hasHurtBox = (UnityEngine.Object) GameObjectExtensions.GetCachedComponent<HurtBox>(raycastHit.collider.gameObject) != (UnityEngine.Object) null;
      }
      targetJobResult.isBlock = index >= hitCountWithBlock;
      this.raycastResults[index] = (targetJobResult);
    }
    this.selectRaycastJob = new SelectRaycastJob()
    {
      raycastResults = this.raycastResults,
      cameraPosition = cameraData.position,
      cameraForward = cameraData.forward,
      disWeightCurve = playerData.disWeightCurve,
      angleWeightCurve = playerData.angleWeightCurve,
      attackDistance = playerData.attackDistance,
      outOfRangeDistance = playerData.outOfRangeDistance,
      raycastMaxDistance = playerData.rayCastMaxDistance,
      finalResults = this.finalResults
    };
    handle = IJobParallelForExtensions.Schedule<SelectRaycastJob>(this.selectRaycastJob, this.curRayCount, 8);
    return true;
  }

  private bool TryCreateProjectionHandle(
    bool finalUseSmartAim,
    CameraData cameraData,
    PlayerData playerData,
    out JobHandle handle)
  {
    if (!finalUseSmartAim)
    {
      handle = new JobHandle();
      this.curProjectionCount = 0;
      return false;
    }
    this.curProjectionCount = this.PrepareProjectionJobData();
    if (this.curProjectionCount == 0)
    {
      handle = new JobHandle();
      return false;
    }
    this.projectionJob = new ProjectionJob()
    {
      jobData = this.targetData,
      chestPoint = playerData.chestPoint,
      cameraPosition = cameraData.position,
      cameraForward = cameraData.forward,
      characterUp = playerData.up,
      viewProjectionMatrix = cameraData.viewProjectionMatrix,
      screenWidth = cameraData.screenWidth,
      screenHeight = cameraData.screenHeight,
      halfAreaX = cameraData.halfAreaX,
      halfAreaY = cameraData.halfAreaY,
      maxDistance = playerData.attackDistance,
      results = this.finalProjectionResults
    };
    for (int index = 0; index < this.curProjectionCount; ++index)
    {
      float3 direction = this.targetData[index].attachPointPosition - cameraData.position;
      this.smartSelectRaycastCommands[index] = new RaycastCommand((Vector3) cameraData.position, (Vector3) direction, playerData.attackDistance, (1 << LayerManager.Enemy | (int) TargetingConstants.BLOCK_LAYERS));
    }
    JobHandle dependsOn = IJobParallelForExtensions.Schedule<ProjectionJob>(this.projectionJob, this.curProjectionCount, 8);
    handle = RaycastCommand.ScheduleBatch(this.smartSelectRaycastCommands, this.smartSelectRaycastHitInfos, this.curProjectionCount, dependsOn);
    return true;
  }

  private int PrepareProjectionJobData()
  {
    List<BeUnit> allUnit = this.dataProvider.GetAllUnit();
    if (allUnit == null || allUnit.Count == 0)
      return 0;
    int curCount = 0;
    for (int index = 0; index < allUnit.Count && curCount < 99; ++index)
    {
      BeUnit target = allUnit[index];
      if (!((UnityEngine.Object) target?.beObject == (UnityEngine.Object) null) && !target.IsDead && !target.IsCharacterCamp() && target.beObject.Available)
        curCount = this.InitByUnit(target, curCount);
    }
    return curCount;
  }

  private int InitByUnit(BeUnit target, int curCount)
  {
    BeObject beObject = target.beObject;
    switch (target)
    {
      case EnemyUnit enemyUnit:
        string[] aaSkeleton = enemyUnit.EnemySht.AASkeleton;
        if (aaSkeleton == null)
          return curCount;
        for (int index = 0; index < aaSkeleton.Length; ++index)
        {
          string pointName = aaSkeleton[index];
          GameObject pointObjByNameForJob = beObject.GetPointObjByNameForJob(pointName);
          if (!((UnityEngine.Object) pointObjByNameForJob == (UnityEngine.Object) null) && pointObjByNameForJob.activeInHierarchy)
          {
            if (curCount < 99)
            {
              this.targetData[curCount] = (new ProjectionJobData()
              {
                UID = target.UID,
                attachPointPosition = (float3) pointObjByNameForJob.transform.position,
                isValid = true
              });
              ++curCount;
            }
            else
              break;
          }
        }
        break;
      case InteractiveUnit interactiveUnit:
        if (interactiveUnit.beObject.IsCulled())
          return curCount;
        int[] aaPoint = interactiveUnit.InteractionSht.AAPoint;
        if (aaPoint == null)
          return curCount;
        for (int index = 0; index < aaPoint.Length; ++index)
        {
          int key = aaPoint[index];
          AttachPointSht attachPointSht = Singleton<ExcelDataLoader>.GetInstance().Get<AttachPointSht>(key);
          if (attachPointSht != null)
          {
            GameObject pointObjByNameForJob = beObject.GetPointObjByNameForJob(attachPointSht.AttachPointName);
            if (!((UnityEngine.Object) pointObjByNameForJob == (UnityEngine.Object) null) && pointObjByNameForJob.activeInHierarchy)
            {
              if (curCount < 99)
              {
                this.targetData[curCount] = (new ProjectionJobData()
                {
                  UID = target.UID,
                  attachPointPosition = (float3) pointObjByNameForJob.transform.position,
                  isValid = true
                });
                ++curCount;
              }
              else
                break;
            }
          }
        }
        break;
      default:
        return curCount;
    }
    return curCount;
  }

  public TargetResults ProcessResults()
  {
    if (!this.combinedHandle.IsCompleted)
      this.combinedHandle.Complete();
    TargetResults targetResults = new TargetResults();
    GameObject gameObject1 = (GameObject) null;
    BeUnit beUnit1 = (BeUnit) null;
    BeUnit beUnit2 = (BeUnit) null;
    BeUnit beUnit3 = (BeUnit) null;
    BeUnit beUnit4 = (BeUnit) null;
    GameObject gameObject2 = (GameObject) null;
    float num1 = 0.0f;
    float num2 = float.MaxValue;
    float num3 = float.MaxValue;
    float num4 = float.MaxValue;
    float num5 = float.MaxValue;
    float num6 = float.MaxValue;
    bool flag = false;
    for (int index = 0; index < this.curRayCount; ++index)
    {
      TargetJobResult targetJobResult = this.finalResults[index];
      if (targetJobResult.isValid)
      {
        GameObject gameObject3 = targetJobResult.hitInfo.collider.gameObject;
        BeUnit beUnit5 = targetJobResult.hitInfo.collider.gameObject.TryGetBeUnit();
        if (targetJobResult.isFollowTarget && (double) targetJobResult.followPriority > (double) num1)
        {
          gameObject1 = gameObject3;
          num1 = targetJobResult.followPriority;
        }
        if (!flag)
        {
          if (targetJobResult.isLockTarget && (double) targetJobResult.lockPriority < (double) num2)
          {
            beUnit1 = beUnit5;
            num2 = targetJobResult.lockPriority;
          }
          if (targetJobResult.isAimTarget && (double) targetJobResult.attackPriority < (double) num3)
          {
            beUnit2 = beUnit5;
            num3 = targetJobResult.attackPriority;
          }
          if (targetJobResult.isOutOfRangeTarget && (double) targetJobResult.attackPriority < (double) num4)
          {
            beUnit3 = beUnit5;
            num4 = targetJobResult.attackPriority;
          }
          if (targetJobResult.isRaycastTarget && (double) targetJobResult.attackPriority < (double) num5)
          {
            beUnit4 = beUnit5;
            num5 = targetJobResult.attackPriority;
          }
          if (targetJobResult.isBlock)
            flag = true;
        }
      }
    }
    for (int index = 0; index < this.curProjectionCount; ++index)
    {
      ProjectionTargetJobResult projectionTargetJobResult = this.finalProjectionResults[index];
      if (projectionTargetJobResult.isValid)
      {
        Collider collider = this.smartSelectRaycastHitInfos[index].collider;
        if (!((UnityEngine.Object) collider == (UnityEngine.Object) null))
        {
          GameObject gameObject4 = collider.gameObject;
          BeUnit beUnit6 = gameObject4.TryGetBeUnit();
          if (beUnit6 != null)
          {
            BeUnit targetByUid = this.dataProvider.GetTargetByUid(projectionTargetJobResult.UID);
            if (beUnit6 == targetByUid && (double) projectionTargetJobResult.viewDistanceSqr < (double) num6)
            {
              gameObject2 = gameObject4;
              num6 = projectionTargetJobResult.viewDistanceSqr;
            }
          }
        }
      }
    }
    targetResults.followTarget = gameObject1;
    targetResults.lockTarget = beUnit1;
    targetResults.aimTarget = beUnit2;
    targetResults.outOfRangeTarget = beUnit3;
    targetResults.raycastTarget = beUnit4;
    targetResults.smartAimTarget = gameObject2;
    return targetResults;
  }
}
