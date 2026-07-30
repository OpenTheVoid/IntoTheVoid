// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.SplineMatrixCalculateJob
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

#nullable disable
namespace TPS.RunTime.Spline;

[BurstCompile]
public struct SplineMatrixCalculateJob : IJobParallelForTransform
{
  [WriteOnly]
  public NativeArray<JobSplineData> splineDatas;
  [ReadOnly]
  public NativeArray<SplineCreateData> splineCreateDatas;
  [ReadOnly]
  public NativeArray<SplineSectionPoint> AllSectionPoints;
  [ReadOnly]
  public NativeParallelHashMap<int, NativeArrayIndex> SectionsIndexMap;
  private const float kEpsilon = 0.0001f;

  public void Execute(int index, TransformAccess transform)
  {
    if (index >= this.splineCreateDatas.Length)
      return;
    SplineCreateData splineCreateData = this.splineCreateDatas[index];
    if (!this.SectionsIndexMap.ContainsKey(splineCreateData.jobSplineId))
      return;
    NativeArrayIndex sectionsIndex = this.SectionsIndexMap[splineCreateData.jobSplineId];
    int startIndex = sectionsIndex.startIndex;
    int length = sectionsIndex.length;
    float3 position = (float3) transform.position;
    float3 targetPosition = (float3) splineCreateData.targetPosition;
    float3 x1 = targetPosition - position;
    Matrix4x4 identity = Matrix4x4.identity with
    {
      m03 = position.x,
      m13 = position.y,
      m23 = position.z
    };
    Quaternion a = (double) math.lengthsq(x1) < 9.9999997473787516E-05 || math.any(math.isnan(x1)) ? Quaternion.identity : Quaternion.LookRotation((Vector3) math.normalize(x1));
    Vector3 axis = identity.MultiplyVector(Vector3.forward);
    Quaternion b = Quaternion.AngleAxis(splineCreateData.rotationZAxis, axis);
    Quaternion q = (Quaternion) math.mul((quaternion) a, (quaternion) b);
    identity.SetTRS(new Vector3(position.x, position.y, position.z), q, Vector3.one);
    NativeArray<SplineSectionPoint> subArray = this.AllSectionPoints.GetSubArray(startIndex, length);
    SplinePoint splinePoint = SplineSectionPoint.JobSafe_CalcPositionByRatio(subArray, splineCreateData.targetAnchorRatio, splineCreateData.splineClosed, out Vector3 _);
    Vector3 x2 = identity.MultiplyVector(splinePoint.position) - identity.MultiplyVector(subArray[0].sectionPoint.position);
    float num1 = 0.0f;
    float num2 = math.length((float3) x2);
    if ((double) num2 > 9.9999997473787516E-05)
      num1 = math.length(x1) / num2;
    Vector3 s = new Vector3(num1, num1, num1);
    identity.SetTRS(new Vector3(position.x, position.y, position.z), q, s);
    float distanceFromStart = subArray[length - 1].distanceFromStart;
    float num3 = splineCreateData.moveSpeed;
    if (splineCreateData.TrackMoveOnSplineMove == (byte) 1)
    {
      if (splineCreateData.moveMode == SplineMoveMode.ByTime && (double) distanceFromStart > 9.9999997473787516E-05)
        num3 = distanceFromStart / splineCreateData.finishTime;
    }
    else if (splineCreateData.moveMode == SplineMoveMode.BySpeed && (double) math.abs(num1) > 9.9999997473787516E-05)
      num3 /= num1;
    else if (splineCreateData.moveMode == SplineMoveMode.ByTime && (double) distanceFromStart > 9.9999997473787516E-05)
      num3 = distanceFromStart / splineCreateData.finishTime;
    this.splineDatas[index] = (new JobSplineData()
    {
      uid = splineCreateData.uid,
      targetPosition = (Vector3) targetPosition,
      splineID = splineCreateData.splineID,
      splineLevelIndex = splineCreateData.splineLevelIndex,
      toWorldMatrix = identity,
      moveMode = splineCreateData.moveMode,
      moveSpeed = num3,
      finishTime = splineCreateData.finishTime,
      followRotation = splineCreateData.followRotation,
      splineClosed = splineCreateData.splineClosed,
      sliding = splineCreateData.sliding,
      forwardSliding = splineCreateData.forwardSliding,
      TrackMoveOnSlider = splineCreateData.TrackMoveOnSlider,
      TrackMoveOnSplineMove = splineCreateData.TrackMoveOnSplineMove,
      StopTrackMove = splineCreateData.StopTrackMove,
      TrackDelay = splineCreateData.TrackDelay,
      RotationSpeed = splineCreateData.RotationSpeed,
      impactLayers = splineCreateData.LayerMask,
      ignoreHitPos = splineCreateData.ignoreHitPos,
      timeScaleByGlobal = splineCreateData.timeScaleByGlobal,
      exitForever = splineCreateData.exitForever
    });
  }
}
