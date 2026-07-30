// Decompiled with JetBrains decompiler
// Type: HurtBoxFollowManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

#nullable disable
public class HurtBoxFollowManager : BattleSingletonBase<HurtBoxFollowManager>
{
  private const int INITIAL_CAPACITY = 512 /*0x0200*/;
  private NativeList<HurtBoxFollowData> _followDataList;
  private NativeList<float3> _targetPositions;
  private NativeList<quaternion> _targetRotations;
  private NativeList<bool> _activeFlags;
  private TransformAccessArray _hurtBoxTransforms;
  private TransformAccessArray _followTargetTransforms;
  private List<HurtBox> _registeredHurtBoxes;
  private List<Transform> _followTargets;
  private Dictionary<HurtBox, int> _hurtBoxToIndex;
  private Queue<int> _freeIndices;
  private HurtBoxUpdateJob _cachedUpdateJob;
  private CollectFollowTargetsJob _cachedCollectJob;
  private bool _jobsInitialized;
  private JobHandle _updateJobHandle;
  private JobHandle _collectJobHandle;
  private int _activeHurtBoxCount;
  private List<Transform> _hurtBoxTransformsList;
  private List<Transform> _followTargetTransformsList;
  private bool _isDirty;
  private Queue<(HurtBox hurtBox, Transform followTarget)> _pendingRegistrations;
  private Queue<HurtBox> _pendingUnregistrations;

  public override void Init()
  {
    base.Init();
    this._followDataList = new NativeList<HurtBoxFollowData>(512 /*0x0200*/, (Allocator.Persistent));
    this._targetPositions = new NativeList<float3>(512 /*0x0200*/, (Allocator.Persistent));
    this._targetRotations = new NativeList<quaternion>(512 /*0x0200*/, (Allocator.Persistent));
    this._activeFlags = new NativeList<bool>(512 /*0x0200*/, (Allocator.Persistent));
    this._registeredHurtBoxes = new List<HurtBox>(512 /*0x0200*/);
    this._followTargets = new List<Transform>(512 /*0x0200*/);
    this._hurtBoxToIndex = new Dictionary<HurtBox, int>(512 /*0x0200*/);
    this._hurtBoxTransformsList = new List<Transform>();
    this._followTargetTransformsList = new List<Transform>();
    this._freeIndices = new Queue<int>();
    GameGlobalManager.s_OnApplicationUpdate += new Action<float>(this.Update);
  }

  public override void UnInit()
  {
    base.UnInit();
    this.CompleteAllJobs();
    if (this._followDataList.IsCreated)
      this._followDataList.Dispose();
    if (this._targetPositions.IsCreated)
      this._targetPositions.Dispose();
    if (this._targetRotations.IsCreated)
      this._targetRotations.Dispose();
    if (this._activeFlags.IsCreated)
      this._activeFlags.Dispose();
    if (this._hurtBoxTransforms.isCreated)
      this._hurtBoxTransforms.Dispose();
    if (this._followTargetTransforms.isCreated)
      this._followTargetTransforms.Dispose();
    this._hurtBoxTransformsList.Clear();
    this._followTargetTransformsList.Clear();
    GameGlobalManager.s_OnApplicationUpdate -= new Action<float>(this.Update);
  }

  private void InitializeCachedJobs()
  {
    if (this._jobsInitialized)
      return;
    this._cachedUpdateJob = new HurtBoxUpdateJob();
    this._cachedCollectJob = new CollectFollowTargetsJob();
    this._jobsInitialized = true;
  }

  public int RegisterHurtBox(HurtBox hurtBox, Transform followTarget)
  {
    if ((UnityEngine.Object) hurtBox == (UnityEngine.Object) null || (UnityEngine.Object) followTarget == (UnityEngine.Object) null)
    {
      LogManager.LogError("[HurtBoxFollowManager] 注册参数为空");
      return -1;
    }
    if (this._hurtBoxToIndex.ContainsKey(hurtBox))
      return this._hurtBoxToIndex[hurtBox];
    this.CompleteAllJobs();
    int index;
    if (this._freeIndices.Count > 0)
    {
      index = this._freeIndices.Dequeue();
      this._registeredHurtBoxes[index] = hurtBox;
      this._followTargets[index] = followTarget;
      HurtBoxFollowData hurtBoxFollowData = new HurtBoxFollowData()
      {
        targetPosition = (float3) followTarget.position,
        targetRotation = (quaternion) followTarget.rotation,
        isActive = true,
        followTransformIndex = index
      };
      this._followDataList[index] = hurtBoxFollowData;
      this._activeFlags[index] = true;
    }
    else
    {
      index = this._registeredHurtBoxes.Count;
      this._registeredHurtBoxes.Add(hurtBox);
      this._followTargets.Add(followTarget);
      HurtBoxFollowData hurtBoxFollowData = new HurtBoxFollowData()
      {
        targetPosition = (float3) followTarget.position,
        targetRotation = (quaternion) followTarget.rotation,
        isActive = true,
        followTransformIndex = index
      };
      this._followDataList.Add(ref hurtBoxFollowData);
      ref NativeList<float3> local1 = ref this._targetPositions;
      float3 position = (float3) followTarget.position;
      ref float3 local2 = ref position;
      local1.Add(ref local2);
      ref NativeList<quaternion> local3 = ref this._targetRotations;
      quaternion rotation = (quaternion) followTarget.rotation;
      ref quaternion local4 = ref rotation;
      local3.Add(ref local4);
      ref NativeList<bool> local5 = ref this._activeFlags;
      bool flag = true;
      ref bool local6 = ref flag;
      local5.Add(ref local6);
    }
    this._hurtBoxToIndex[hurtBox] = index;
    ++this._activeHurtBoxCount;
    this._isDirty = true;
    return index;
  }

  public void UnregisterHurtBox(HurtBox hurtBox)
  {
    int index;
    if (!this._hurtBoxToIndex.TryGetValue(hurtBox, out index))
      return;
    this.CompleteAllJobs();
    HurtBoxFollowData followData = this._followDataList[index] with
    {
      isActive = false
    };
    this._followDataList[index] = followData;
    this._activeFlags[index] = false;
    this._registeredHurtBoxes[index] = (HurtBox) null;
    this._followTargets[index] = (Transform) null;
    this._hurtBoxToIndex.Remove(hurtBox);
    this._freeIndices.Enqueue(index);
    --this._activeHurtBoxCount;
    this._isDirty = true;
  }

  public void SetHurtBoxActive(HurtBox hurtBox, bool active)
  {
    int num1;
    if (!this._hurtBoxToIndex.TryGetValue(hurtBox, out num1))
      return;
    this.CompleteAllJobs();
    HurtBoxFollowData followData = this._followDataList[num1];
    int num2 = followData.isActive ? 1 : 0;
    followData.isActive = active;
    this._followDataList[num1] = followData;
    this._activeFlags[num1] = active;
    int num3 = active ? 1 : 0;
    if (num2 == num3)
      return;
    if (active)
      ++this._activeHurtBoxCount;
    else
      --this._activeHurtBoxCount;
  }

  public void Update(float deltaTime)
  {
    this.ProcessPendingRegistrations();
    this.ProcessPendingUnregistrations();
    this.CompleteAllJobs();
    if (this._isDirty)
    {
      this.RebuildTransformArrays();
      this._isDirty = false;
    }
    if (this._activeHurtBoxCount == 0)
      return;
    this.PerformBatchUpdate(deltaTime);
  }

  private void PerformBatchUpdate(float deltaTime)
  {
    if (this._activeHurtBoxCount == 0)
      return;
    this.ScheduleCollectTargetsJob();
    this.ScheduleUpdateJob(deltaTime);
  }

  private int GetActiveCount() => this._activeHurtBoxCount;

  private void ScheduleCollectTargetsJob()
  {
    if (!this._followTargetTransforms.isCreated || this._followTargetTransforms.length == 0)
      return;
    this.InitializeCachedJobs();
    this._cachedCollectJob.positions = this._targetPositions.AsArray();
    this._cachedCollectJob.rotations = this._targetRotations.AsArray();
    this._collectJobHandle = IJobParallelForTransformExtensions.Schedule<CollectFollowTargetsJob>(this._cachedCollectJob, this._followTargetTransforms);
  }

  private void ScheduleUpdateJob(float deltaTime)
  {
    if (!this._hurtBoxTransforms.isCreated || this._hurtBoxTransforms.length == 0)
      return;
    this._updateJobHandle = IJobParallelForTransformExtensions.Schedule<HurtBoxUpdateJob>(new HurtBoxUpdateJob()
    {
      followData = this._followDataList.AsArray(),
      targetPositions = this._targetPositions.AsArray(),
      targetRotations = this._targetRotations.AsArray()
    }, this._hurtBoxTransforms, this._collectJobHandle);
  }

  private void CompleteAllJobs()
  {
    this._updateJobHandle.Complete();
    this._collectJobHandle.Complete();
  }

  private void RebuildTransformArrays()
  {
    this.CompleteAllJobs();
    if (this._hurtBoxTransforms.isCreated)
      this._hurtBoxTransforms.Dispose();
    if (this._followTargetTransforms.isCreated)
      this._followTargetTransforms.Dispose();
    this._hurtBoxTransformsList.Clear();
    this._followTargetTransformsList.Clear();
    for (int index = 0; index < this._registeredHurtBoxes.Count; ++index)
    {
      HurtBox registeredHurtBox = this._registeredHurtBoxes[index];
      Transform followTarget = this._followTargets[index];
      if ((UnityEngine.Object) registeredHurtBox != (UnityEngine.Object) null && (UnityEngine.Object) followTarget != (UnityEngine.Object) null)
      {
        this._hurtBoxTransformsList.Add(registeredHurtBox.transform);
        this._followTargetTransformsList.Add(followTarget);
      }
    }
    if (this._hurtBoxTransformsList.Count <= 0)
      return;
    this._hurtBoxTransforms = new TransformAccessArray(this._hurtBoxTransformsList.Count);
    for (int index = 0; index < this._hurtBoxTransformsList.Count; ++index)
      this._hurtBoxTransforms.Add(this._hurtBoxTransformsList[index]);
    this._followTargetTransforms = new TransformAccessArray(this._followTargetTransformsList.Count);
    for (int index = 0; index < this._followTargetTransformsList.Count; ++index)
      this._followTargetTransforms.Add(this._followTargetTransformsList[index]);
  }

  public void RegisterHurtBoxDeferred(HurtBox hurtBox, Transform followTarget)
  {
    if (this._pendingRegistrations == null)
      this._pendingRegistrations = new Queue<(HurtBox, Transform)>();
    this._pendingRegistrations.Enqueue((hurtBox, followTarget));
  }

  private void ProcessPendingRegistrations()
  {
    if (this._pendingRegistrations == null || this._pendingRegistrations.Count == 0)
      return;
    this.CompleteAllJobs();
    while (this._pendingRegistrations.Count > 0)
    {
      (HurtBox hurtBox, Transform followTarget) tuple = this._pendingRegistrations.Dequeue();
      this.RegisterHurtBoxImmediate(tuple.hurtBox, tuple.followTarget);
    }
    this._isDirty = true;
  }

  private int RegisterHurtBoxImmediate(HurtBox hurtBox, Transform followTarget)
  {
    if ((UnityEngine.Object) hurtBox == (UnityEngine.Object) null || (UnityEngine.Object) followTarget == (UnityEngine.Object) null)
    {
      LogManager.LogError("[HurtBoxFollowManager] 注册参数为空");
      return -1;
    }
    if (this._hurtBoxToIndex.ContainsKey(hurtBox))
      return this._hurtBoxToIndex[hurtBox];
    int index;
    if (this._freeIndices.Count > 0)
    {
      index = this._freeIndices.Dequeue();
      this._registeredHurtBoxes[index] = hurtBox;
      this._followTargets[index] = followTarget;
      HurtBoxFollowData hurtBoxFollowData = new HurtBoxFollowData()
      {
        targetPosition = (float3) followTarget.position,
        targetRotation = (quaternion) followTarget.rotation,
        isActive = true,
        followTransformIndex = index
      };
      this._followDataList[index] = hurtBoxFollowData;
      this._targetPositions[index] = (float3) followTarget.position;
      this._targetRotations[index] = (quaternion) followTarget.rotation;
      this._activeFlags[index] = true;
    }
    else
    {
      index = this._registeredHurtBoxes.Count;
      this._registeredHurtBoxes.Add(hurtBox);
      this._followTargets.Add(followTarget);
      HurtBoxFollowData hurtBoxFollowData = new HurtBoxFollowData()
      {
        targetPosition = (float3) followTarget.position,
        targetRotation = (quaternion) followTarget.rotation,
        isActive = true,
        followTransformIndex = index
      };
      this._followDataList.Add(ref hurtBoxFollowData);
      ref NativeList<float3> local1 = ref this._targetPositions;
      float3 position = (float3) followTarget.position;
      ref float3 local2 = ref position;
      local1.Add(ref local2);
      ref NativeList<quaternion> local3 = ref this._targetRotations;
      quaternion rotation = (quaternion) followTarget.rotation;
      ref quaternion local4 = ref rotation;
      local3.Add(ref local4);
      ref NativeList<bool> local5 = ref this._activeFlags;
      bool flag = true;
      ref bool local6 = ref flag;
      local5.Add(ref local6);
    }
    this._hurtBoxToIndex[hurtBox] = index;
    ++this._activeHurtBoxCount;
    return index;
  }

  private void UnregisterHurtBoxImmediate(HurtBox hurtBox)
  {
    int index;
    if (!this._hurtBoxToIndex.TryGetValue(hurtBox, out index))
      return;
    HurtBoxFollowData followData = this._followDataList[index] with
    {
      isActive = false
    };
    this._followDataList[index] = followData;
    this._activeFlags[index] = false;
    this._registeredHurtBoxes[index] = (HurtBox) null;
    this._followTargets[index] = (Transform) null;
    this._hurtBoxToIndex.Remove(hurtBox);
    this._freeIndices.Enqueue(index);
    --this._activeHurtBoxCount;
  }

  private void ProcessPendingUnregistrations()
  {
    if (this._pendingUnregistrations == null || this._pendingUnregistrations.Count == 0)
      return;
    while (this._pendingUnregistrations.Count > 0)
      this.UnregisterHurtBoxImmediate(this._pendingUnregistrations.Dequeue());
  }

  public void UnregisterHurtBoxDeferred(HurtBox hurtBox)
  {
    if (this._pendingUnregistrations == null)
      this._pendingUnregistrations = new Queue<HurtBox>();
    this._pendingUnregistrations.Enqueue(hurtBox);
  }
}
