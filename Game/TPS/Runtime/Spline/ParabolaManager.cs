// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.ParabolaManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Game;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

#nullable disable
namespace TPS.RunTime.Spline;

public class ParabolaManager : BattleSingletonBase<ParabolaManager>
{
  private NativeList<ParabolaCreateData> _CreatePendingDatas;
  private TransformAccessArray _CreatePendingTransforms;
  private HashSet<int> _CreatePendingUIDs;
  private List<int> _ClosePendingList;
  private Dictionary<int, int> _ParabolaIndexMap;
  private NativeList<ParabolaData> _ParabolaDatas;
  private TransformAccessArray _ParabolaTransforms;
  private Dictionary<int, int> _EntityLayer;
  private CoroutineHandle _timer;
  public Dictionary<int, HashSet<GameObject>> splineHitDatas;
  private NativeArrayPool<ParabolaData> _newParabolas;
  private NativeArrayPool<SplineRaycastData> _splineTargetPos;
  private NativeArrayPool<RaycastHit> _raycastHits;
  private NativeArrayPool<RaycastCommand> _raycastCommands;
  private NativeArrayPool<SpherecastCommand> _spherecastCommands;

  public override void OnEnter()
  {
    if (this._CreatePendingDatas.IsCreated)
      return;
    this._CreatePendingDatas = new NativeList<ParabolaCreateData>(Allocator.Persistent);
    this._ParabolaDatas = new NativeList<ParabolaData>(Allocator.Persistent);
    this._ParabolaTransforms = new TransformAccessArray(0);
    this._CreatePendingTransforms = new TransformAccessArray(0);
    this._CreatePendingUIDs = new HashSet<int>();
    this._ClosePendingList = new List<int>();
    this.splineHitDatas = new Dictionary<int, HashSet<GameObject>>();
    this._ParabolaIndexMap = new Dictionary<int, int>();
    this._EntityLayer = new Dictionary<int, int>();
    this._newParabolas = new NativeArrayPool<ParabolaData>();
    this._splineTargetPos = new NativeArrayPool<SplineRaycastData>();
    this._raycastHits = new NativeArrayPool<RaycastHit>();
    this._raycastCommands = new NativeArrayPool<RaycastCommand>();
    this._spherecastCommands = new NativeArrayPool<SpherecastCommand>();
    this._timer = Timing.CallContinuously(float.MaxValue, new Action(this.Update), MEC.Segment.FixedUpdate);
  }

  protected override void OnExit()
  {
    if (this._CreatePendingDatas.IsCreated)
      this._CreatePendingDatas.Dispose();
    if (this._CreatePendingTransforms.isCreated)
      this._CreatePendingTransforms.Dispose();
    if (this._ParabolaDatas.IsCreated)
      this._ParabolaDatas.Dispose();
    if (this._ParabolaTransforms.isCreated)
      this._ParabolaTransforms.Dispose();
    this.splineHitDatas?.Clear();
    this._CreatePendingUIDs?.Clear();
    this._ClosePendingList?.Clear();
    this._ParabolaIndexMap?.Clear();
    this._EntityLayer?.Clear();
    this.splineHitDatas?.Clear();
    this._newParabolas?.Clear();
    this._splineTargetPos?.Clear();
    this._raycastHits?.Clear();
    this._raycastCommands?.Clear();
    this._spherecastCommands?.Clear();
    Timing.KillCoroutines(this._timer);
  }

  protected void Update()
  {
    if (this._ClosePendingList.Count > 0)
    {
      foreach (int closePending in this._ClosePendingList)
        this.RemoveSpline(closePending);
      this._ClosePendingList.Clear();
    }
    int length = this._CreatePendingDatas.Length;
    if (length > 0)
    {
      NativeArray<ParabolaData> array = this._newParabolas.Get(length);
      IJobParallelForExtensions.Schedule<ParabolaCreateJob>(new ParabolaCreateJob()
      {
        parabolaCreateDatas = this._CreatePendingDatas.AsArray(),
        parabolaDatas = array
      }, length, 16 /*0x10*/).Complete();
      for (int index = 0; index < length; ++index)
      {
        ParabolaData parabolaData = array[index];
        if (parabolaData.impactLayers == 0)
        {
          LayerMask impactLayers = this.GetImpactLayers(parabolaData.uid);
          parabolaData.impactLayers = (int) impactLayers;
        }
        this._ParabolaDatas.Add(ref parabolaData);
        this._ParabolaTransforms.Add(this._CreatePendingTransforms[index]);
        this._ParabolaIndexMap.Add(array[index].uid, this._ParabolaDatas.Length - 1);
      }
      this._newParabolas.Release(array);
      this._CreatePendingDatas.Clear();
      for (int index = 0; index < length; ++index)
        this._CreatePendingTransforms.RemoveAtSwapBack(0);
    }
    int count = this._ParabolaIndexMap.Count;
    if (count <= 0)
      return;
    NativeArray<SplineRaycastData> array1 = this._splineTargetPos.Get(count);
    JobHandle dependsOn1 = IJobParallelForTransformExtensions.Schedule<ParabolaFollowJob>(new ParabolaFollowJob()
    {
      timeScale = GameGlobalManager.GlobalTimeScale,
      deltaTime = Time.fixedDeltaTime,
      parabolaDatas = (this._ParabolaDatas),
      SplineTargetPos = array1
    }, this._ParabolaTransforms);
    NativeArray<RaycastHit> nativeArray1 = this._raycastHits.Get(count);
    NativeArray<RaycastCommand> nativeArray2 = this._raycastCommands.Get(count);
    JobHandle dependsOn2 = IJobParallelForExtensions.Schedule<PrepareRaycastCommands>(new PrepareRaycastCommands()
    {
      SplineTargetPos = array1,
      Raycasts = nativeArray2
    }, count, Mathf.Max(1, count / 2), dependsOn1);
    JobHandle dependsOn3 = RaycastCommand.ScheduleBatch(nativeArray2, nativeArray1, Mathf.Max(1, count / 4), dependsOn2);
    JobHandle dependsOn4 = IJobParallelForExtensions.Schedule<IntegratePhysics>(new IntegratePhysics()
    {
      rayCastsData = array1,
      Hits = nativeArray1
    }, count, Mathf.Max(1, count / 5), dependsOn3);
    NativeArray<SpherecastCommand> nativeArray3 = this._spherecastCommands.Get(count);
    JobHandle dependsOn5 = IJobParallelForExtensions.Schedule<SpherecastCommands>(new SpherecastCommands()
    {
      SplineTargetPos = array1,
      Raycasts = nativeArray3
    }, count, Mathf.Max(1, count / 2), dependsOn4);
    JobHandle dependsOn6 = SpherecastCommand.ScheduleBatch(nativeArray3, nativeArray1, Mathf.Max(1, count / 4), dependsOn5);
    IJobParallelForExtensions.Schedule<IntegratePhysics>(new IntegratePhysics()
    {
      rayCastsData = array1,
      Hits = nativeArray1
    }, count, Mathf.Max(1, count / 5), dependsOn6).Complete();
    IJobParallelForTransformExtensions.Schedule<ParabolaCollideJob>(new ParabolaCollideJob()
    {
      parabolaDatas = (this._ParabolaDatas),
      Hits = nativeArray1,
      SplineTargetPos = array1
    }, this._ParabolaTransforms).Complete();
    for (int index = 0; index < count; ++index)
    {
      SplineRaycastData splineRaycastData = array1[index];
      EntityUnit unit1 = Singleton<EntityManager>.GetInstance().GetUnit(splineRaycastData.uid);
      if (unit1 != null && !unit1.Invalid())
      {
        bool flag = splineRaycastData.isHit == (byte) 1;
        Vector3 finalPos = splineRaycastData.finalPos;
        HashSet<GameObject> gameObjectSet;
        if (!this.splineHitDatas.TryGetValue(splineRaycastData.uid, out gameObjectSet))
        {
          gameObjectSet = new HashSet<GameObject>();
          this.splineHitDatas[splineRaycastData.uid] = gameObjectSet;
        }
        unit1.SetAttrValue(EntityAttr.AttrType.Velocity, splineRaycastData.velocity.magnitude);
        if (!finalPos.IsNaN())
        {
          unit1.beObject.transform.position = finalPos;
          if (flag)
          {
            GameObject gameObject = splineRaycastData.raycastHit.collider.gameObject;
            if (gameObjectSet.Add(gameObject))
            {
              EntityUnit unit2 = Singleton<EntityManager>.GetInstance().GetUnit(splineRaycastData.uid);
              if (unit2 != null)
                Opsive.Shared.Events.EventHandler.ExecuteEvent<Collider>((object) unit2.beObject.gameObject, "OnEntityTriggerEnter", splineRaycastData.raycastHit.collider);
            }
          }
          if (splineRaycastData.followRot == (byte) 1 && !flag)
            unit1.beObject.transform.rotation = splineRaycastData.qua;
        }
      }
    }
    this._splineTargetPos.Release(array1);
    this._raycastHits.Release(nativeArray1);
    this._raycastCommands.Release(nativeArray2);
    this._spherecastCommands.Release(nativeArray3);
  }

  private LayerMask GetImpactLayers(int uid)
  {
    int impactLayers = 1 << LayerManager.Character;
    int num;
    if (this._EntityLayer.TryGetValue(uid, out num))
      impactLayers |= num;
    return (LayerMask) impactLayers;
  }

  private void RemoveSpline(int closeID)
  {
    if (!this._ParabolaIndexMap.ContainsKey(closeID))
      return;
    int parabolaIndex = this._ParabolaIndexMap[closeID];
    this._ParabolaIndexMap[this._ParabolaDatas[this._ParabolaDatas.Length - 1].uid] = parabolaIndex;
    this._ParabolaDatas.RemoveAtSwapBack(parabolaIndex);
    this._ParabolaTransforms.RemoveAtSwapBack(parabolaIndex);
    this._ParabolaIndexMap.Remove(closeID);
    this._CreatePendingUIDs.Remove(closeID);
    HashSet<GameObject> gameObjectSet;
    if (!this.splineHitDatas.TryGetValue(closeID, out gameObjectSet))
      return;
    gameObjectSet?.Clear();
    this.splineHitDatas.Remove(closeID);
  }

  public void CloseSplineImmediate(int closeID) => this.RemoveSpline(closeID);

  public void CreateParabola(ParabolaCreateData createData, Transform transform, int layer = 0)
  {
    if (this._ParabolaIndexMap.ContainsKey(createData.uid) || this._CreatePendingUIDs.Contains(createData.uid))
      return;
    this._CreatePendingDatas.Add(ref createData);
    this._CreatePendingTransforms.Add(transform);
    this._CreatePendingUIDs.Add(createData.uid);
    this._EntityLayer[createData.uid] = layer;
  }

  public void CloseParabola(int uid) => this._ClosePendingList.Add(uid);
}
