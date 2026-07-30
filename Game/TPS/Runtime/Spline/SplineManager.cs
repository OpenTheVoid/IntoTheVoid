// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.SplineManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using DrawSystem;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.RunTime.ISelectGameObjectFunc;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

#nullable disable
namespace TPS.RunTime.Spline;

public class SplineManager : BattleSingletonBase<SplineManager>
{
  public static SplineDataGroup _splineDataGroupHandle;
  private Dictionary<int, SplineDataSO> _loadedSplineDataSOs = new Dictionary<int, SplineDataSO>();
  private Dictionary<int, float> _splineDataLastUsedTime = new Dictionary<int, float>();
  private const float UNLOAD_THRESHOLD = 300f;
  private const float CHECK_UNLOAD_INTERVAL = 60f;
  private float _lastCheckUnloadTime;
  private NativeArray<SplineSectionPoint> _SplineSections;
  private NativeList<SplineSectionPoint> _SplineSectionsTemp;
  private NativeParallelHashMap<int, NativeArrayIndex> _SplineSectionsIndexMap;
  private HashSet<int> _ClosePendingList;
  private NativeList<SplineCreateData> _CreatePendingDatas;
  private TransformAccessArray _CreatePendingTransforms;
  private Dictionary<int, ITrackSearchCondition[]> _ExitTrackState;
  private NativeArrayPool<float3> _transPosPool;
  private NativeArrayPool<quaternion> _transQuaPool;
  private NativeArrayPool<SplineSectionPoint> _SplineSectionPoint;
  private NativeArrayPool<JobSplineData> _NewSplines;
  private NativeArrayPool<RaycastCommand> _raycastCommands;
  private NativeArrayPool<RaycastHit> _raycastHits;
  private NativeParallelMultiHashMap<int, Keyframe> _SplineAnimationCurveFramesmap;
  private NativeList<JobSplineData> _SplineDatas;
  private Dictionary<int, int> _SplineIndexMap;
  private NativeArrayPool<SplineRaycastData> _SplineTargetPos;
  private TransformAccessArray _SplineTransforms;
  private Dictionary<int, ITrackSearchCondition[]> _TrackTargetCondition;
  private Dictionary<int, ITargetObject[]> _TrackTargetTransforms;
  public Dictionary<int, List<GameObject>> splineHitDatas;
  private List<int> _tempKeyList = new List<int>(16 /*0x10*/);
  private NativeList<TrackSplineCreateData> _CreateTrackPendingDatas;
  private NativeParallelMultiHashMap<int, Keyframe> _CreateTrackAnimationCurveFrames;
  private TransformAccessArray _CreateEntityPendingTransforms;
  private List<int> _CloseTrackPendingList;
  private Dictionary<int, int> _TrackSplineIndexMap;
  private NativeArrayPool<SplineRaycastData> _trackNewSplineTargetPos;
  private NativeArrayPool<RaycastHit> _trackRaycastHits;
  private NativeArrayPool<RaycastCommand> _trackRaycastCommand;

  public GameObject _BGCurvePrefab { get; set; }

  public BGCurve bgCurve { get; set; }

  public override void Init()
  {
    base.Init();
    if (!this._SplineSectionsTemp.IsCreated)
      this._SplineSectionsTemp = new NativeList<SplineSectionPoint>(Allocator.Persistent);
    if (!this._SplineSections.IsCreated)
      this._SplineSections = new NativeArray<SplineSectionPoint>(0, Allocator.Persistent);
    if (!this._SplineSectionsIndexMap.IsCreated)
      this._SplineSectionsIndexMap = new NativeParallelHashMap<int, NativeArrayIndex>(0, (Allocator.Persistent));
    this.LoadSplineDataGroup();
  }

  public override void UnInit()
  {
    if (this._SplineSections.IsCreated)
      this._SplineSections.Dispose();
    if (this._SplineSectionsTemp.IsCreated)
      this._SplineSectionsTemp.Dispose();
    if (this._SplineSectionsIndexMap.IsCreated)
      this._SplineSectionsIndexMap.Dispose();
    this.UnloadAllSplineDataSOs();
    if ((UnityEngine.Object) SplineManager._splineDataGroupHandle != (UnityEngine.Object) null)
    {
      ResourceManager.UnloadAsset((object) SplineManager._splineDataGroupHandle);
      SplineManager._splineDataGroupHandle = (SplineDataGroup) null;
    }
    base.UnInit();
  }

  public override void OnEnter()
  {
    if ((UnityEngine.Object) this._BGCurvePrefab == (UnityEngine.Object) null)
    {
      this._BGCurvePrefab = new GameObject();
      this._BGCurvePrefab.name = "_BGCurvePrefab";
      this._BGCurvePrefab.SetActive(false);
      this.bgCurve = this._BGCurvePrefab.gameObject.SafeAddComponent<BGCurve>();
      this.bgCurve.Clear();
    }
    if (!this._CreatePendingDatas.IsCreated)
    {
      this._CreatePendingDatas = new NativeList<SplineCreateData>(Allocator.Persistent);
      this._SplineDatas = new NativeList<JobSplineData>(Allocator.Persistent);
      this._SplineAnimationCurveFramesmap = new NativeParallelMultiHashMap<int, Keyframe>(0, Allocator.Persistent);
      this._CreatePendingTransforms = new TransformAccessArray(0);
      this._SplineTransforms = new TransformAccessArray(0);
      this._TrackTargetTransforms = new Dictionary<int, ITargetObject[]>();
      this._TrackTargetCondition = new Dictionary<int, ITrackSearchCondition[]>();
      this._ExitTrackState = new Dictionary<int, ITrackSearchCondition[]>();
      this._ClosePendingList = new HashSet<int>();
      this.splineHitDatas = new Dictionary<int, List<GameObject>>();
      this._SplineIndexMap = new Dictionary<int, int>();
      this._NewSplines = new NativeArrayPool<JobSplineData>();
      this._SplineSectionPoint = new NativeArrayPool<SplineSectionPoint>();
      this._SplineTargetPos = new NativeArrayPool<SplineRaycastData>();
      this._raycastHits = new NativeArrayPool<RaycastHit>();
      this._raycastCommands = new NativeArrayPool<RaycastCommand>();
      this._transPosPool = new NativeArrayPool<float3>();
      this._transQuaPool = new NativeArrayPool<quaternion>();
      this.EnterTrack();
      GameGlobalManager.s_OnApplicationUpdate += new Action<float>(this.Update);
    }
    this._lastCheckUnloadTime = Time.time;
  }

  protected override void OnExit()
  {
    if (this._CreatePendingDatas.IsCreated)
      this._CreatePendingDatas.Dispose();
    if (this._CreatePendingTransforms.isCreated)
      this._CreatePendingTransforms.Dispose();
    if (this._SplineDatas.IsCreated)
      this._SplineDatas.Dispose();
    if (this._SplineTransforms.isCreated)
      this._SplineTransforms.Dispose();
    if (this._SplineAnimationCurveFramesmap.IsCreated)
      this._SplineAnimationCurveFramesmap.Dispose();
    this._NewSplines?.Clear();
    this._SplineSectionPoint?.Clear();
    this._SplineTargetPos?.Clear();
    this._raycastHits?.Clear();
    this._raycastCommands?.Clear();
    this._transPosPool?.Clear();
    this._transQuaPool?.Clear();
    this._TrackTargetTransforms?.Clear();
    this._TrackTargetCondition?.Clear();
    this._ExitTrackState?.Clear();
    this.splineHitDatas?.Clear();
    this._ClosePendingList?.Clear();
    this._SplineIndexMap?.Clear();
    if ((UnityEngine.Object) this._BGCurvePrefab != (UnityEngine.Object) null)
      UnityEngine.Object.Destroy((UnityEngine.Object) this._BGCurvePrefab);
    this.OnTrackExit();
    this.UnloadAllSplineDataSOs();
    GameGlobalManager.s_OnApplicationUpdate -= new Action<float>(this.Update);
    base.OnExit();
  }

  public void CalFramePos(
    Vector3[] perFrameMotionData,
    int startFrame,
    int duration,
    Vector3 startPos,
    Vector3 endWorldPos,
    AnimationCurve yScaleCurve,
    ref Dictionary<int, Vector3> perFramePos)
  {
    this.bgCurve.Clear();
    foreach (Vector3 position in perFrameMotionData)
      this.bgCurve.AddPoint(new BGCurvePoint(this.bgCurve, position));
    Quaternion rotation = Quaternion.LookRotation(endWorldPos - startPos) with
    {
      x = 0.0f,
      z = 0.0f
    };
    this._BGCurvePrefab.transform.SetPositionAndRotation(startPos, rotation);
    BGCurvePointI[] points1 = this.bgCurve.Points;
    Vector3 positionWorld = points1[points1.Length - 1].PositionWorld;
    Vector3 vector3_1 = (endWorldPos - positionWorld) / (float) duration;
    BGCurvePointI[] points2 = this.bgCurve.Points;
    Vector3 positionLocal = points2[points2.Length - 1].PositionLocal;
    float num1 = Vector3.Distance(startPos, endWorldPos);
    Vector3 zero = Vector3.zero;
    float num2 = Vector3.Distance(positionLocal, zero);
    float time = num1 / num2;
    float num3 = 1f;
    if (yScaleCurve != null)
    {
      num3 = yScaleCurve.Evaluate(time);
      if ((double) num3 == 0.0)
        num3 = 1f;
    }
    perFramePos[startFrame] = startPos;
    int length = perFrameMotionData.Length;
    for (int index = 1; index < length; ++index)
    {
      Vector3 vector3_2 = this.bgCurve.Points[index].PositionWorld + vector3_1 * (float) index;
      vector3_2.y *= num3;
      perFramePos[startFrame + index] = vector3_2;
    }
  }

  private void LoadSplineDataGroup()
  {
    if ((UnityEngine.Object) SplineManager._splineDataGroupHandle != (UnityEngine.Object) null)
      return;
    ResourceManager.LoadScriptObject<SplineDataGroup>(SplineDataGroup.DataBasePath + "SplineData.asset", (CallBack<SplineDataGroup>) (dataGroup =>
    {
      if ((UnityEngine.Object) dataGroup == (UnityEngine.Object) null)
        LogManager.LogError("加载 SplineDataGroup 失败");
      else
        SplineManager._splineDataGroupHandle = dataGroup;
    }));
  }

  public SplineData GetSplineData(int splineId)
  {
    this._splineDataLastUsedTime[splineId] = Time.time;
    SplineDataSO splineDataSo1;
    SplineData splineData;
    if (this._loadedSplineDataSOs.TryGetValue(splineId, out splineDataSo1) && (UnityEngine.Object) splineDataSo1 != (UnityEngine.Object) null && splineDataSo1.mSplineDataTable != null && splineDataSo1.mSplineDataTable.TryGetValue(splineId, out splineData))
      return splineData;
    string assetPath;
    if ((UnityEngine.Object) SplineManager._splineDataGroupHandle != (UnityEngine.Object) null && SplineManager._splineDataGroupHandle.mSplitSplineDataPaths != null && SplineManager._splineDataGroupHandle.mSplitSplineDataPaths.TryGetValue(splineId, out assetPath))
    {
      SplineDataSO splineDataSo2 = this.LoadSplineDataSO(splineId, assetPath);
      SplineData jobSplineData;
      if ((UnityEngine.Object) splineDataSo2 != (UnityEngine.Object) null && splineDataSo2.mSplineDataTable != null && splineDataSo2.mSplineDataTable.TryGetValue(splineId, out jobSplineData))
      {
        this.ProcessSplineDataForJobs(splineId, jobSplineData);
        return jobSplineData;
      }
    }
    LogManager.LogError($"未找到ID为 {splineId} 的样条数据");
    return (SplineData) null;
  }

  private void ProcessSplineDataForJobs(int splineId, SplineData jobSplineData)
  {
    if (jobSplineData == null || jobSplineData.mPointsDataLookUpTable == null)
      return;
    int length = this._SplineSectionsTemp.Length;
    int num1 = 0;
    foreach (KeyValuePair<int, PointData[]> keyValuePair in jobSplineData.mPointsDataLookUpTable)
    {
      int num2 = splineId * 1000 + keyValuePair.Key;
      PointData[] pointDataArray = keyValuePair.Value;
      if (pointDataArray != null && pointDataArray.Length != 0 && !this._SplineSectionsIndexMap.ContainsKey(num2))
      {
        this._SplineSectionsIndexMap.Add(num2, new NativeArrayIndex()
        {
          startIndex = length + num1,
          length = pointDataArray.Length
        });
        for (int index = 0; index < pointDataArray.Length; ++index)
        {
          SplinePoint splinePoint = new SplinePoint()
          {
            position = pointDataArray[index].PositionLocal,
            scale = Vector3.one
          };
          this._SplineSectionsTemp.Add(new SplineSectionPoint()
          {
            sectionPoint = splinePoint,
            tangent = pointDataArray[index].Tangent,
            distanceFromStart = pointDataArray[index].DistanceFromStart
          });
          ++num1;
        }
      }
    }
    if (num1 <= 0)
      return;
    this.UpdateSplineSections();
  }

  private void UpdateSplineSections()
  {
    if (this._SplineSections.IsCreated)
      this._SplineSections.Dispose();
    this._SplineSections = this._SplineSectionsTemp.AsArray();
  }

  private SplineDataSO LoadSplineDataSO(int splineId, string assetPath)
  {
    SplineDataSO splineDataSo = ResourceManager.LoadAssetSync<SplineDataSO>(assetPath);
    if ((UnityEngine.Object) splineDataSo == (UnityEngine.Object) null)
    {
      LogManager.LogError("加载样条数据失败: " + assetPath);
      return (SplineDataSO) null;
    }
    this._loadedSplineDataSOs[splineId] = splineDataSo;
    this._splineDataLastUsedTime[splineId] = Time.time;
    return splineDataSo;
  }

  private void CheckAndUnloadUnusedSplineDataSOs()
  {
    float time = Time.time;
    List<int> intList = new List<int>();
    foreach (KeyValuePair<int, float> keyValuePair in this._splineDataLastUsedTime)
    {
      int key = keyValuePair.Key;
      float num = keyValuePair.Value;
      if ((double) time - (double) num > 300.0)
      {
        SplineDataSO asset;
        if (this._loadedSplineDataSOs.TryGetValue(key, out asset))
          ResourceManager.UnloadAsset((object) asset);
        intList.Add(key);
      }
    }
    foreach (int key in intList)
    {
      this._loadedSplineDataSOs.Remove(key);
      this._splineDataLastUsedTime.Remove(key);
    }
  }

  private void UnloadAllSplineDataSOs()
  {
    foreach (SplineDataSO asset in this._loadedSplineDataSOs.Values)
    {
      if ((UnityEngine.Object) asset != (UnityEngine.Object) null)
        ResourceManager.UnloadAsset((object) asset);
    }
    this._loadedSplineDataSOs.Clear();
    this._splineDataLastUsedTime.Clear();
  }

  public void PreloadSplineData(int splineId)
  {
    if (this._loadedSplineDataSOs.ContainsKey(splineId))
    {
      this._splineDataLastUsedTime[splineId] = Time.time;
    }
    else
    {
      string assetPath;
      if (!((UnityEngine.Object) SplineManager._splineDataGroupHandle != (UnityEngine.Object) null) || SplineManager._splineDataGroupHandle.mSplitSplineDataPaths == null || !SplineManager._splineDataGroupHandle.mSplitSplineDataPaths.TryGetValue(splineId, out assetPath))
        return;
      SplineDataSO splineDataSo = this.LoadSplineDataSO(splineId, assetPath);
      SplineData jobSplineData;
      if (!((UnityEngine.Object) splineDataSo != (UnityEngine.Object) null) || splineDataSo.mSplineDataTable == null || !splineDataSo.mSplineDataTable.TryGetValue(splineId, out jobSplineData))
        return;
      this.ProcessSplineDataForJobs(splineId, jobSplineData);
    }
  }

  public void PreloadSplineData(IEnumerable<int> splineIds)
  {
    foreach (int splineId in splineIds)
      this.PreloadSplineData(splineId);
  }

  public void UnloadSplineData(int splineId)
  {
    SplineDataSO asset;
    if (!this._loadedSplineDataSOs.TryGetValue(splineId, out asset))
      return;
    ResourceManager.UnloadAsset((object) asset);
    this._loadedSplineDataSOs.Remove(splineId);
    this._splineDataLastUsedTime.Remove(splineId);
  }

  protected void Update(float timer)
  {
    if (this._ClosePendingList.Count > 0)
    {
      foreach (int closePending in this._ClosePendingList)
        this.RemoveSpline(closePending);
      this._ClosePendingList.Clear();
    }
    int length1 = this._CreatePendingDatas.Length;
    if (length1 > 0)
    {
      NativeArray<JobSplineData> array = this._NewSplines.Get(length1);
      IJobParallelForTransformExtensions.Schedule<SplineMatrixCalculateJob>(new SplineMatrixCalculateJob()
      {
        splineDatas = array,
        splineCreateDatas = this._CreatePendingDatas.AsArray(),
        AllSectionPoints = this._SplineSections,
        SectionsIndexMap = this._SplineSectionsIndexMap
      }, this._CreatePendingTransforms).Complete();
      int length2 = this._SplineDatas.Length;
      for (int index = 0; index < length1; ++index)
      {
        JobSplineData jobSplineData = array[index];
        this._SplineDatas.Add(ref jobSplineData);
        this._SplineTransforms.Add(this._CreatePendingTransforms[index]);
        if (!this._SplineIndexMap.ContainsKey(jobSplineData.uid))
          this._SplineIndexMap.Add(jobSplineData.uid, length2 + index);
      }
      this._NewSplines.Release(array);
      this._CreatePendingDatas.Clear();
      for (int index = 0; index < length1; ++index)
        this._CreatePendingTransforms.RemoveAtSwapBack(0);
    }
    this._tempKeyList.Clear();
    foreach (KeyValuePair<int, ITargetObject[]> trackTargetTransform in this._TrackTargetTransforms)
      this._tempKeyList.Add(trackTargetTransform.Key);
    for (int index = 0; index < this._tempKeyList.Count; ++index)
    {
      int tempKey = this._tempKeyList[index];
      EntityUnit unit = Singleton<EntityManager>.GetInstance().GetUnit(tempKey);
      if (!((UnityEngine.Object) unit?.beObject == (UnityEngine.Object) null))
      {
        Transform transform = unit.beObject.transform;
        int num;
        if (this._SplineIndexMap.TryGetValue(tempKey, out num))
        {
          JobSplineData splineData = this._SplineDatas[num];
          Vector3 targetPos;
          bool fallbackTarget = this._TrackTargetTransforms[tempKey].TryGetFallbackTarget(unit, out targetPos);
          ITrackSearchCondition[] list1 = this._TrackTargetCondition[tempKey];
          ITrackSearchCondition[] list2 = this._ExitTrackState[tempKey];
          bool flag = fallbackTarget && (list1 == null || list1.CanSearchFallback(transform, targetPos));
          splineData.TrackTargetPos = flag ? targetPos : transform.position + transform.forward * 100f;
          splineData.StopCondition = !fallbackTarget || splineData.hasExitForever == (byte) 1 || list2 != null && !list2.CanSearchFallback(transform, targetPos) ? (byte) 1 : (byte) 0;
          this._SplineDatas[num] = splineData;
        }
      }
    }
    int length3 = this._SplineDatas.Length;
    for (int index = 0; index < length3; ++index)
    {
      JobSplineData splineData = this._SplineDatas[index];
      int uid = splineData.uid;
      EntityUnit unit = Singleton<EntityManager>.GetInstance().GetUnit(uid);
      if (unit != null && this._SplineIndexMap.ContainsKey(uid))
      {
        splineData.TimeScale = splineData.timeScaleByGlobal == (byte) 0 ? unit.TimeScale * GameGlobalManager.GlobalTimeScale : GameGlobalManager.GlobalTimeScale;
        this._SplineDatas[index] = splineData;
      }
    }
    if (this._SplineIndexMap.Count > 0)
    {
      int length4 = this._SplineDatas.Length;
      int length5 = this._SplineTransforms.isCreated ? this._SplineTransforms.length : 0;
      if (Mathf.Min(length4, length5) != length4)
        LogManager.LogError($"数据不同步: SplineDatas.Length={length4}, SplineTransforms.length={length5}");
      NativeArray<SplineRaycastData> array1 = this._SplineTargetPos.Get(length4);
      NativeArray<float3> array2 = this._transPosPool.Get(length4);
      NativeArray<quaternion> array3 = this._transQuaPool.Get(length4);
      for (int index = 0; index < length4; ++index)
      {
        if ((UnityEngine.Object) this._SplineTransforms[index] != (UnityEngine.Object) null)
        {
          array2[index] = ((float3) this._SplineTransforms[index].position);
          array3[index] = ((quaternion) this._SplineTransforms[index].rotation);
        }
      }
      SplineFollowJob jobData = new SplineFollowJob()
      {
        deltaTime = timer,
        splineDatas = this._SplineDatas,
        AllSectionPoints = this._SplineSections,
        SectionsIndexMap = this._SplineSectionsIndexMap,
        SplineAnimationCurveFramesmap = this._SplineAnimationCurveFramesmap,
        SplineTargetPos = array1,
        positions = array2,
        rotations = array3
      };
      int minCommandsPerJob = Mathf.Max(1, length4 / 4);
      int innerloopBatchCount1 = length4 >= 30 ? (length4 > 50 ? Mathf.Max(1, length4 / 32 /*0x20*/) : Mathf.Max(1, length4 / 16 /*0x10*/)) : Mathf.Max(1, length4 / 8);
      int arrayLength = length4;
      int innerloopBatchCount2 = innerloopBatchCount1;
      JobHandle dependsOn1 = new JobHandle();
      JobHandle dependsOn2 = IJobParallelForExtensions.Schedule<SplineFollowJob>(jobData, arrayLength, innerloopBatchCount2, dependsOn1);
      NativeArray<RaycastHit> nativeArray1 = this._raycastHits.Get(length4);
      NativeArray<RaycastCommand> nativeArray2 = this._raycastCommands.Get(length4);
      JobHandle dependsOn3 = IJobParallelForExtensions.Schedule<PrepareRaycastCommands>(new PrepareRaycastCommands()
      {
        SplineTargetPos = array1,
        Raycasts = nativeArray2
      }, length4, innerloopBatchCount1, dependsOn2);
      JobHandle dependsOn4 = RaycastCommand.ScheduleBatch(nativeArray2, nativeArray1, minCommandsPerJob, dependsOn3);
      IJobParallelForExtensions.Schedule<IntegratePhysics>(new IntegratePhysics()
      {
        rayCastsData = array1,
        Hits = nativeArray1
      }, length4, innerloopBatchCount1, dependsOn4).Complete();
      for (int index = 0; index < length4; ++index)
      {
        if ((UnityEngine.Object) this._SplineTransforms[index] != (UnityEngine.Object) null)
        {
          this._SplineTransforms[index].position = (Vector3) array2[index];
          this._SplineTransforms[index].rotation = (Quaternion) array3[index];
        }
      }
      this._transPosPool.Release(array2);
      this._transQuaPool.Release(array3);
      for (int index1 = 0; index1 < length4; ++index1)
      {
        SplineRaycastData splineRaycastData = array1[index1];
        EntityUnit unit = Singleton<EntityManager>.GetInstance().GetUnit(splineRaycastData.uid);
        if (unit != null && !unit.Invalid())
        {
          bool flag1 = splineRaycastData.isHit == (byte) 1;
          Vector3 vector3 = splineRaycastData.finalPos;
          List<GameObject> gameObjectList;
          if (!this.splineHitDatas.TryGetValue(splineRaycastData.uid, out gameObjectList))
          {
            gameObjectList = IPool<GameObject>.Get();
            this.splineHitDatas[splineRaycastData.uid] = gameObjectList;
          }
          if (flag1 && LinqExtensions.IsNullOrEmpty<GameObject>((IList<GameObject>) gameObjectList) && splineRaycastData.useHitPos == (byte) 1)
            vector3 = splineRaycastData.raycastHit.point;
          if (!vector3.IsNaN())
          {
            if (math.all(math.isfinite((float3) vector3)))
              unit.beObject.transform.position = vector3;
            if (GlobalConfig.instance.drawEntityPos)
              DrawInGame.DrawSphereAndHideDelayed(3f, splineRaycastData.finalPos, Quaternion.identity, Vector3.one, 1f, DrawType.Outline, Color.gray, "SphereDamageCollider" + unit.beObject.name);
            if (flag1)
            {
              GameObject gameObject = splineRaycastData.raycastHit.collider.gameObject;
              bool flag2 = false;
              for (int index2 = 0; index2 < gameObjectList.Count; ++index2)
              {
                if (gameObjectList[index2] == gameObject)
                {
                  flag2 = true;
                  break;
                }
              }
              if (!flag2)
              {
                gameObjectList.Add(gameObject);
                Opsive.Shared.Events.EventHandler.ExecuteEvent<Collider>((object) unit.beObject.gameObject, "OnEntityTriggerEnter", splineRaycastData.raycastHit.collider);
              }
            }
            if (splineRaycastData.followRot == (byte) 1)
              unit.beObject.transform.rotation = splineRaycastData.qua;
          }
        }
      }
      this._raycastHits.Release(nativeArray1);
      this._raycastCommands.Release(nativeArray2);
      this._SplineTargetPos.Release(array1);
    }
    for (int index = 0; index < this._SplineDatas.Length; ++index)
    {
      JobSplineData splineData = this._SplineDatas[index];
      if (splineData.reachTarget == (byte) 1)
      {
        int uid = splineData.uid;
        EntityUnit unit = Singleton<EntityManager>.GetInstance().GetUnit(uid);
        if (unit != null)
          Opsive.Shared.Events.EventHandler.ExecuteEvent((object) unit, "OnEntityMoveEnd");
        if (splineData.sliding == (byte) 0)
          this.RemoveSpline(uid);
      }
    }
    this.TrackUpdate(timer);
    if ((double) Time.time - (double) this._lastCheckUnloadTime <= 60.0)
      return;
    this.CheckAndUnloadUnusedSplineDataSOs();
    this._lastCheckUnloadTime = Time.time;
  }

  private void RemoveSpline(int closeID)
  {
    if (!this._SplineIndexMap.ContainsKey(closeID))
      return;
    for (int index = this._CreatePendingDatas.Length - 1; index >= 0; --index)
    {
      if (this._CreatePendingDatas[index].uid == closeID)
      {
        this._CreatePendingDatas.RemoveAtSwapBack(index);
        if (index < this._CreatePendingTransforms.length)
          this._CreatePendingTransforms.RemoveAtSwapBack(index);
      }
    }
    this._TrackTargetTransforms.Remove(closeID);
    this._TrackTargetCondition.Remove(closeID);
    this._ExitTrackState.Remove(closeID);
    int splineIndex = this._SplineIndexMap[closeID];
    if (this._SplineDatas.Length > 0 && splineIndex < this._SplineDatas.Length)
    {
      if (splineIndex < this._SplineDatas.Length - 1)
      {
        ref NativeList<JobSplineData> local = ref this._SplineDatas;
        this._SplineIndexMap[local[local.Length - 1].uid] = splineIndex;
      }
      this._SplineDatas.RemoveAtSwapBack(splineIndex);
      this._SplineTransforms.RemoveAtSwapBack(splineIndex);
    }
    this._SplineIndexMap.Remove(closeID);
    this._SplineAnimationCurveFramesmap.Remove(closeID);
    List<GameObject> list;
    if (!this.splineHitDatas.TryGetValue(closeID, out list))
      return;
    IPool<GameObject>.Release(list);
    this.splineHitDatas.Remove(closeID);
  }

  public void CreateSpline(
    SplineCreateData createData,
    Transform transform,
    AnimationCurve easeCurve,
    ITargetObject[] trackTargetTransforms = null,
    ITrackSearchCondition[] searchCond = null,
    ITrackSearchCondition[] exitCond = null)
  {
    if (!this._SplineSectionsIndexMap.IsCreated || createData.targetPosition.IsNaN())
      return;
    if (!this._SplineSectionsIndexMap.ContainsKey(createData.jobSplineId))
    {
      int splineId = createData.splineID;
      string assetPath;
      if ((UnityEngine.Object) SplineManager._splineDataGroupHandle != (UnityEngine.Object) null && SplineManager._splineDataGroupHandle.mSplitSplineDataPaths != null && SplineManager._splineDataGroupHandle.mSplitSplineDataPaths.TryGetValue(splineId, out assetPath))
      {
        SplineDataSO splineDataSo = this.LoadSplineDataSO(splineId, assetPath);
        SplineData jobSplineData;
        if ((UnityEngine.Object) splineDataSo != (UnityEngine.Object) null && splineDataSo.mSplineDataTable != null && splineDataSo.mSplineDataTable.TryGetValue(splineId, out jobSplineData))
        {
          this.ProcessSplineDataForJobs(splineId, jobSplineData);
          if (!this._SplineSectionsIndexMap.ContainsKey(createData.jobSplineId))
          {
            LogManager.LogError($"@策划：Spline数据缺失:{createData.splineID}, ScaleLevel:{createData.splineLevelIndex}");
            return;
          }
        }
        else
        {
          LogManager.LogError($"@策划：Spline数据缺失. ID：{createData.splineID}");
          return;
        }
      }
      else
      {
        LogManager.LogError($"@策划：Spline数据缺失. ID：{createData.splineID}");
        return;
      }
    }
    if (this._SplineAnimationCurveFramesmap.ContainsKey(createData.uid))
      this._SplineAnimationCurveFramesmap.Remove(createData.uid);
    foreach (Keyframe key in easeCurve.keys)
      this._SplineAnimationCurveFramesmap.Add(createData.uid, key);
    this._CreatePendingDatas.Add(ref createData);
    this._CreatePendingTransforms.Add(transform);
    this._TrackTargetTransforms[createData.uid] = trackTargetTransforms;
    this._TrackTargetCondition[createData.uid] = searchCond;
    this._ExitTrackState[createData.uid] = exitCond;
  }

  public void CloseSpline(int uid)
  {
    this._ClosePendingList.Add(uid);
    int num;
    if (!this._SplineIndexMap.TryGetValue(uid, out num))
      return;
    JobSplineData splineData = this._SplineDatas[num] with
    {
      reachTarget = 1
    };
    this._SplineDatas[num] = splineData;
  }

  public void CloseSplineImmediate(int uid) => this.RemoveSpline(uid);

  public JobSplineData? GetJobSplineData(int uid)
  {
    int num;
    return this._SplineIndexMap.TryGetValue(uid, out num) ? new JobSplineData?(this._SplineDatas[num]) : new JobSplineData?();
  }

  private void EnterTrack()
  {
    this._CreateTrackPendingDatas = new NativeList<TrackSplineCreateData>(Allocator.Persistent);
    this._CreateEntityPendingTransforms = new TransformAccessArray(0);
    this._CreateTrackAnimationCurveFrames = new NativeParallelMultiHashMap<int, Keyframe>(0, Allocator.Persistent);
    this._CloseTrackPendingList = new List<int>();
    this._TrackSplineIndexMap = new Dictionary<int, int>();
    this._trackNewSplineTargetPos = new NativeArrayPool<SplineRaycastData>();
    this._trackRaycastHits = new NativeArrayPool<RaycastHit>();
    this._trackRaycastCommand = new NativeArrayPool<RaycastCommand>();
  }

  private void OnTrackExit()
  {
    if (this._CreateTrackPendingDatas.IsCreated)
      this._CreateTrackPendingDatas.Dispose();
    if (this._CreateEntityPendingTransforms.isCreated)
      this._CreateEntityPendingTransforms.Dispose();
    if (this._CreatePendingTransforms.isCreated)
      this._CreatePendingTransforms.Dispose();
    if (this._SplineAnimationCurveFramesmap.IsCreated)
      this._SplineAnimationCurveFramesmap.Dispose();
    if (this._CreateTrackAnimationCurveFrames.IsCreated)
      this._CreateTrackAnimationCurveFrames.Dispose();
    this._CloseTrackPendingList?.Clear();
    this._TrackSplineIndexMap?.Clear();
    this._trackNewSplineTargetPos?.Clear();
    this._trackRaycastHits?.Clear();
    this._trackRaycastCommand?.Clear();
  }

  private void TrackUpdate(float time)
  {
    if (this._CloseTrackPendingList.Count > 0)
    {
      foreach (int closeTrackPending in this._CloseTrackPendingList)
        this.RemoveTrackSpline(closeTrackPending);
      this._CloseTrackPendingList.Clear();
    }
    int length = this._CreateTrackPendingDatas.Length;
    if (length > 0)
    {
      NativeArray<SplineRaycastData> array = this._trackNewSplineTargetPos.Get(length);
      JobHandle dependsOn1 = IJobParallelForTransformExtensions.Schedule<TrackJobData>(new TrackJobData()
      {
        timer = time,
        timerScale = GameGlobalManager.GlobalTimeScale,
        trackSplineData = this._CreateTrackPendingDatas,
        SplineAnimationCurveFramesmap = this._CreateTrackAnimationCurveFrames,
        SplineTargetPos = array
      }, this._CreateEntityPendingTransforms);
      NativeArray<RaycastHit> nativeArray1 = this._trackRaycastHits.Get(length);
      NativeArray<RaycastCommand> nativeArray2 = this._trackRaycastCommand.Get(length);
      JobHandle dependsOn2 = IJobParallelForExtensions.Schedule<PrepareRaycastCommands>(new PrepareRaycastCommands()
      {
        SplineTargetPos = array,
        Raycasts = nativeArray2
      }, length, Mathf.Max(1, length / 2), dependsOn1);
      JobHandle dependsOn3 = RaycastCommand.ScheduleBatch(nativeArray2, nativeArray1, Mathf.Max(1, length / 4), dependsOn2);
      IJobParallelForExtensions.Schedule<IntegratePhysics>(new IntegratePhysics()
      {
        rayCastsData = array,
        Hits = nativeArray1
      }, length, Mathf.Max(1, length / 4), dependsOn3).Complete();
      for (int index = 0; index < length; ++index)
      {
        SplineRaycastData splineRaycastData = array[index];
        EntityUnit unit1 = Singleton<EntityManager>.GetInstance().GetUnit(splineRaycastData.uid);
        if (unit1 != null && !unit1.Invalid())
        {
          bool flag = splineRaycastData.isHit == (byte) 1;
          Vector3 self = splineRaycastData.finalPos;
          List<GameObject> gameObjectList;
          if (!this.splineHitDatas.TryGetValue(splineRaycastData.uid, out gameObjectList))
          {
            gameObjectList = IPool<GameObject>.Get();
            this.splineHitDatas[splineRaycastData.uid] = gameObjectList;
          }
          if (flag && LinqExtensions.IsNullOrEmpty<GameObject>((IList<GameObject>) gameObjectList))
            self = splineRaycastData.raycastHit.point;
          if (!self.IsNaN())
          {
            unit1.beObject.transform.forward = splineRaycastData.fwd;
            unit1.beObject.transform.position = splineRaycastData.finalPos;
            if (flag)
            {
              GameObject hitObj = splineRaycastData.raycastHit.collider.gameObject;
              if (!gameObjectList.Exists((Predicate<GameObject>) (obj => object.Equals((object) hitObj, (object) obj))))
              {
                gameObjectList.Add(hitObj);
                EntityUnit unit2 = Singleton<EntityManager>.GetInstance().GetUnit(splineRaycastData.uid);
                if (unit2 != null)
                  Opsive.Shared.Events.EventHandler.ExecuteEvent<Collider>((object) unit2.beObject.gameObject, "OnEntityTriggerEnter", splineRaycastData.raycastHit.collider);
              }
            }
          }
        }
      }
      this._trackNewSplineTargetPos.Release(array);
      this._trackRaycastHits.Release(nativeArray1);
      this._trackRaycastCommand.Release(nativeArray2);
    }
    foreach (TrackSplineCreateData trackPendingData in this._CreateTrackPendingDatas)
    {
      if (trackPendingData.reachTarget == (byte) 1)
      {
        int uid = trackPendingData.uid;
        EntityUnit unit = Singleton<EntityManager>.GetInstance().GetUnit(uid);
        if (unit != null)
          Opsive.Shared.Events.EventHandler.ExecuteEvent((object) unit, "OnEntityMoveEnd");
      }
    }
  }

  public void CreateTrackSpline(
    TrackSplineCreateData createData,
    Transform transform,
    AnimationCurve easeCurve)
  {
    if ((UnityEngine.Object) transform == (UnityEngine.Object) null)
    {
      LogManager.LogError("[TrackSpline] transform==null");
    }
    else
    {
      if (this._TrackSplineIndexMap.ContainsKey(createData.uid))
      {
        LogManager.LogError("TrackSpline已在job中，移除上一次添加当前数据");
        this.CloseTrackSplineImmediate(createData.uid);
      }
      if (this._CreateTrackAnimationCurveFrames.ContainsKey(createData.uid))
        this._CreateTrackAnimationCurveFrames.Remove(createData.uid);
      if (easeCurve != null)
      {
        foreach (Keyframe key in easeCurve.keys)
          this._CreateTrackAnimationCurveFrames.Add(createData.uid, key);
      }
      this._CreateTrackPendingDatas.Add(ref createData);
      this._CreateEntityPendingTransforms.Add(transform);
      this._TrackSplineIndexMap[createData.uid] = this._CreateTrackPendingDatas.Length - 1;
    }
  }

  public void RefreshTrackTargetPos(int uid, Vector3 targetPos)
  {
    int num;
    if (targetPos.IsNaN() || !this._TrackSplineIndexMap.TryGetValue(uid, out num))
      return;
    TrackSplineCreateData trackPendingData = this._CreateTrackPendingDatas[num] with
    {
      targetPosition = targetPos
    };
    this._CreateTrackPendingDatas[num] = trackPendingData;
  }

  public void CloseTrackSpline(int uid) => this._CloseTrackPendingList.Add(uid);

  public void CloseTrackSplineImmediate(int uid)
  {
    if (!this._TrackSplineIndexMap.ContainsKey(uid))
      return;
    int trackSplineIndex = this._TrackSplineIndexMap[uid];
    this._CreateTrackPendingDatas.RemoveAtSwapBack(trackSplineIndex);
    this._CreateEntityPendingTransforms.RemoveAtSwapBack(trackSplineIndex);
    this._CreateTrackAnimationCurveFrames.Remove(uid);
    this._TrackSplineIndexMap.Remove(uid);
  }

  private void RemoveTrackSpline(int closeID)
  {
    if (!this._SplineAnimationCurveFramesmap.ContainsKey(closeID))
      return;
    int index;
    if (this._TrackSplineIndexMap.TryGetValue(closeID, out index))
    {
      this._CreateTrackPendingDatas.RemoveAtSwapBack(index);
      this._CreateEntityPendingTransforms.RemoveAtSwapBack(index);
    }
    this._CreateTrackAnimationCurveFrames.Remove(closeID);
    this._TrackSplineIndexMap.Remove(closeID);
    List<GameObject> list;
    if (!this.splineHitDatas.TryGetValue(closeID, out list))
      return;
    IPool<GameObject>.Release(list);
    this.splineHitDatas.Remove(closeID);
  }
}
