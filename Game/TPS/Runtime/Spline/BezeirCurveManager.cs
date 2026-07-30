// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.BezeirCurveManager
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

public class BezeirCurveManager : BattleSingletonBase<BezeirCurveManager>
{
  private NativeList<BezeirCurveCreateData> _CreatePendingDatas;
  private NativeList<Vector3> _PointsDatas;
  private NativeParallelHashMap<int, NativeArrayIndex> _BezeirCurveSectionsIndexMap;
  private TransformAccessArray _CreatePendingTransforms;
  private HashSet<int> _CreatePendingUIDs;
  private List<int> _ClosePendingList;
  private Dictionary<int, int> _BezeirCurveIndexMap;
  private NativeList<BezeirCurveData> _BezeirCurveDatas;
  private TransformAccessArray _BezeirCurveTransforms;
  private Dictionary<int, int> _EntityLayer;
  private CoroutineHandle _timer;
  private Dictionary<int, HashSet<GameObject>> splineHitDatas;
  private NativeArrayPool<BezeirCurveData> _newBezeirCurves;
  private NativeArrayPool<SplineRaycastData> _splineTargetPos;
  private NativeArrayPool<RaycastHit> _raycastHits;
  private NativeArrayPool<RaycastCommand> _raycastCommands;
  private NativeArrayPool<SpherecastCommand> _spherecastCommands;
  private const int max = 31 /*0x1F*/;
  private NativeArray<long> _Fac;

  public override void OnEnter()
  {
    if (this._CreatePendingDatas.IsCreated)
      return;
    this._CreatePendingDatas = new NativeList<BezeirCurveCreateData>(Allocator.Persistent);
    this._PointsDatas = new NativeList<Vector3>(Allocator.Persistent);
    this._BezeirCurveSectionsIndexMap = new NativeParallelHashMap<int, NativeArrayIndex>(0, (Allocator.Persistent));
    this._BezeirCurveDatas = new NativeList<BezeirCurveData>(Allocator.Persistent);
    this._BezeirCurveTransforms = new TransformAccessArray(0);
    this._CreatePendingTransforms = new TransformAccessArray(0);
    this._CreatePendingUIDs = new HashSet<int>();
    this._ClosePendingList = new List<int>();
    this.splineHitDatas = new Dictionary<int, HashSet<GameObject>>();
    this._BezeirCurveIndexMap = new Dictionary<int, int>();
    this._EntityLayer = new Dictionary<int, int>();
    this._newBezeirCurves = new NativeArrayPool<BezeirCurveData>();
    this._splineTargetPos = new NativeArrayPool<SplineRaycastData>();
    this._raycastHits = new NativeArrayPool<RaycastHit>();
    this._raycastCommands = new NativeArrayPool<RaycastCommand>();
    this._spherecastCommands = new NativeArrayPool<SpherecastCommand>();
    this._Fac = new NativeArray<long>(31 /*0x1F*/, Allocator.Persistent);
    this.InitDa();
    this._timer = Timing.CallContinuously(float.MaxValue, new Action(this.Update), MEC.Segment.FixedUpdate);
  }

  protected override void OnExit()
  {
    if (this._CreatePendingDatas.IsCreated)
      this._CreatePendingDatas.Dispose();
    if (this._PointsDatas.IsCreated)
      this._PointsDatas.Dispose();
    if (this._BezeirCurveSectionsIndexMap.IsCreated)
      this._BezeirCurveSectionsIndexMap.Dispose();
    if (this._CreatePendingTransforms.isCreated)
      this._CreatePendingTransforms.Dispose();
    if (this._BezeirCurveDatas.IsCreated)
      this._BezeirCurveDatas.Dispose();
    if (this._BezeirCurveTransforms.isCreated)
      this._BezeirCurveTransforms.Dispose();
    if (this._Fac.IsCreated)
      this._Fac.Dispose();
    this.splineHitDatas?.Clear();
    this._CreatePendingUIDs?.Clear();
    this._ClosePendingList?.Clear();
    this._BezeirCurveIndexMap?.Clear();
    this._EntityLayer?.Clear();
    this.splineHitDatas?.Clear();
    this._newBezeirCurves?.Clear();
    this._splineTargetPos?.Clear();
    this._raycastHits?.Clear();
    this._raycastCommands?.Clear();
    this._spherecastCommands?.Clear();
    Timing.KillCoroutines(this._timer);
  }

  private void Update()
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
      NativeArray<BezeirCurveData> array = this._newBezeirCurves.Get(length);
      IJobParallelForExtensions.Schedule<BezeirCurveCreateJob>(new BezeirCurveCreateJob()
      {
        bezeirCurveCreateDatas = this._CreatePendingDatas.AsArray(),
        bezeirCurveDatas = array
      }, length, 16 /*0x10*/).Complete();
      for (int index = 0; index < length; ++index)
      {
        BezeirCurveData bezeirCurveData = array[index];
        if (bezeirCurveData.impactLayers == 0)
        {
          LayerMask impactLayers = this.GetImpactLayers(bezeirCurveData.uid);
          bezeirCurveData.impactLayers = (int) impactLayers;
        }
        this._BezeirCurveDatas.Add(ref bezeirCurveData);
        this._BezeirCurveTransforms.Add(this._CreatePendingTransforms[index]);
        this._BezeirCurveIndexMap.Add(array[index].uid, this._BezeirCurveDatas.Length - 1);
      }
      this._newBezeirCurves.Release(array);
      this._CreatePendingDatas.Clear();
      for (int index = 0; index < length; ++index)
        this._CreatePendingTransforms.RemoveAtSwapBack(0);
    }
    int count = this._BezeirCurveIndexMap.Count;
    if (count <= 0)
      return;
    NativeArray<SplineRaycastData> array1 = this._splineTargetPos.Get(count);
    JobHandle dependsOn1 = IJobParallelForTransformExtensions.Schedule<BezeirCurveFollowJob>(new BezeirCurveFollowJob()
    {
      timeScale = GameGlobalManager.GlobalTimeScale,
      deltaTime = Time.fixedDeltaTime,
      bezeirCurveDatas = this._BezeirCurveDatas.AsArray(),
      pointsDatas = this._PointsDatas.AsArray(),
      fac = this._Fac,
      bezeirCurveSectionsIndexMap = this._BezeirCurveSectionsIndexMap,
      SplineTargetPos = array1
    }, this._BezeirCurveTransforms);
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
    IJobParallelForTransformExtensions.Schedule<BezeirCurveCollideJob>(new BezeirCurveCollideJob()
    {
      SplineTargetPos = array1
    }, this._BezeirCurveTransforms).Complete();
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
    if (!this._BezeirCurveIndexMap.ContainsKey(closeID))
      return;
    int bezeirCurveIndex = this._BezeirCurveIndexMap[closeID];
    this._BezeirCurveIndexMap[this._BezeirCurveDatas[this._BezeirCurveDatas.Length - 1].uid] = bezeirCurveIndex;
    this._BezeirCurveDatas.RemoveAtSwapBack(bezeirCurveIndex);
    this._BezeirCurveTransforms.RemoveAtSwapBack(bezeirCurveIndex);
    this._BezeirCurveIndexMap.Remove(closeID);
    this._BezeirCurveSectionsIndexMap.Remove(closeID);
    HashSet<GameObject> gameObjectSet;
    if (!this.splineHitDatas.TryGetValue(closeID, out gameObjectSet))
      return;
    gameObjectSet?.Clear();
    this.splineHitDatas.Remove(closeID);
  }

  public void CreateBezeirCurve(
    BezeirCurveCreateData createData,
    Vector3[] points,
    Transform transform,
    int layer = 0)
  {
    int length = points.Length;
    if (length > 31 /*0x1F*/)
    {
      LogManager.LogError($"要创造的贝塞尔曲线控制点数量过多，不得大于{31 /*0x1F*/}");
    }
    else
    {
      if (this._BezeirCurveIndexMap.ContainsKey(createData.uid) || this._CreatePendingUIDs.Contains(createData.uid))
        return;
      this._CreatePendingDatas.Add(ref createData);
      this._CreatePendingTransforms.Add(transform);
      this._CreatePendingUIDs.Add(createData.uid);
      this._EntityLayer[createData.uid] = layer;
      this._BezeirCurveSectionsIndexMap.Add(createData.uid, new NativeArrayIndex()
      {
        startIndex = this._PointsDatas.Length,
        length = length
      });
      for (var index = 0; index < points.Length; index++)
      {
        Vector3 point = points[index];
        this._PointsDatas.Add(ref point);
      }
    }
  }

  public void CloseBezeirCurve(int uid) => this._ClosePendingList.Add(uid);

  private void InitDa()
  {
    this._Fac[0] = (1L);
    this._Fac[1] = (1L);
    for (int index = 2; index < 31 /*0x1F*/; ++index)
      this._Fac[index] = (this._Fac[index - 1] * (long) index % 1000000007L);
  }
}
