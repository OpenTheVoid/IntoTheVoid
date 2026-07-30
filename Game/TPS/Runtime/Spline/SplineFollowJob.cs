// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.SplineFollowJob
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Spline;

[BurstCompile]
public struct SplineFollowJob : IJobParallelFor
{
  public float deltaTime;
  public NativeArray<JobSplineData> splineDatas;
  [ReadOnly]
  public NativeArray<SplineSectionPoint> AllSectionPoints;
  [ReadOnly]
  public NativeParallelHashMap<int, NativeArrayIndex> SectionsIndexMap;
  [ReadOnly]
  public NativeParallelMultiHashMap<int, Keyframe> SplineAnimationCurveFramesmap;
  [WriteOnly]
  public NativeArray<SplineRaycastData> SplineTargetPos;
  [NativeDisableParallelForRestriction]
  public NativeArray<float3> positions;
  [NativeDisableParallelForRestriction]
  public NativeArray<quaternion> rotations;
  private const float kEpsilon = 0.0001f;
  private const float kMinRotationSpeed = 0.1f;
  private const float kMinForwardMagnitude = 0.0001f;

  [MethodImpl((MethodImplOptions) 256 /*0x0100*/)]
  private void ProcessTimeBasedMovement(
    ref JobSplineData data,
    bool hasKeyframe,
    float totalDistance,
    float deltaTimeScaled,
    NativeArray<SplineSectionPoint> sectionSubArray,
    SplineSectionPoint lastSection,
    float3 curPos,
    quaternion curQua,
    bool shouldTrackOnSlider,
    bool shouldTrackOnMove,
    bool isSliding,
    bool isForwardSliding,
    out float3 finalPos,
    out quaternion finalQua)
  {
    data.movedValue += deltaTimeScaled;
    float ratio = math.min(1f, data.movedValue / data.finishTime);
    float curveValue = hasKeyframe ? TPS.RunTime.Spline.Spline.JobSafe_AnimationCurveEvaluate(this.SplineAnimationCurveFramesmap.GetValuesForKey(data.uid), ratio, out Keyframe _) : 0.0f;
    if (((double) data.movedValue < (double) data.finishTime ? 0 : (data.splineClosed == (byte) 0 ? 1 : 0)) != 0)
    {
      data.reachTarget = (byte) 1;
      this.ProcessEndMovement(ref data, lastSection, curPos, curQua, shouldTrackOnSlider, isSliding, isForwardSliding, curveValue, deltaTimeScaled, out finalPos, out finalQua);
    }
    else
      this.ProcessNormalTimeMovement(ref data, totalDistance, curveValue, sectionSubArray, curPos, curQua, shouldTrackOnMove, deltaTimeScaled, lastSection, out finalPos, out finalQua);
  }

  [MethodImpl((MethodImplOptions) 256 /*0x0100*/)]
  private void ProcessSpeedBasedMovement(
    ref JobSplineData data,
    bool hasKeyframe,
    float totalDistance,
    float deltaTimeScaled,
    NativeArray<SplineSectionPoint> sectionSubArray,
    SplineSectionPoint lastSection,
    float3 curPos,
    quaternion curQua,
    bool shouldTrackOnSlider,
    bool shouldTrackOnMove,
    bool isSliding,
    bool isForwardSliding,
    out float3 finalPos,
    out quaternion finalQua)
  {
    float num1 = (double) totalDistance > 9.9999997473787516E-05 ? 1f / totalDistance : 0.0f;
    float ratio = math.min(1f, data.movedValue * num1);
    float curveValue = hasKeyframe ? TPS.RunTime.Spline.Spline.JobSafe_AnimationCurveEvaluate(this.SplineAnimationCurveFramesmap.GetValuesForKey(data.uid), ratio, out Keyframe _) : 0.0f;
    float num2 = 1f + curveValue;
    float num3 = data.moveSpeed * num2 * deltaTimeScaled;
    data.movedValue += num3;
    if (((double) data.movedValue < (double) totalDistance ? 0 : (data.splineClosed == (byte) 0 ? 1 : 0)) != 0)
    {
      data.reachTarget = (byte) 1;
      this.ProcessEndMovement(ref data, lastSection, curPos, curQua, shouldTrackOnSlider, isSliding, isForwardSliding, curveValue, deltaTimeScaled, out finalPos, out finalQua);
    }
    else
      this.ProcessNormalSpeedMovement(ref data, sectionSubArray, curPos, curQua, shouldTrackOnMove, deltaTimeScaled, lastSection, out finalPos, out finalQua);
  }

  [MethodImpl((MethodImplOptions) 256 /*0x0100*/)]
  private void ProcessNormalTimeMovement(
    ref JobSplineData data,
    float totalDistance,
    float curveValue,
    NativeArray<SplineSectionPoint> sectionSubArray,
    float3 curPos,
    quaternion curQua,
    bool shouldTrackOnMove,
    float deltaTimeScaled,
    SplineSectionPoint lastSection,
    out float3 finalPos,
    out quaternion finalQua)
  {
    if (shouldTrackOnMove && this.ProcessTrackMovement(ref data, curPos, curQua, lastSection, deltaTimeScaled, out finalPos, out finalQua))
      return;
    if ((double) totalDistance > 9.9999997473787516E-05)
    {
      float3 tangent;
      SplinePoint point;
      finalPos = this.OptimizedMoveByTime(sectionSubArray, totalDistance, curveValue, data, out tangent, out point);
      finalQua = this.OptimizedLookTangentRotation(data, tangent, point);
    }
    else
    {
      finalPos = curPos;
      finalQua = curQua;
    }
  }

  [MethodImpl((MethodImplOptions) 256 /*0x0100*/)]
  private void ProcessNormalSpeedMovement(
    ref JobSplineData data,
    NativeArray<SplineSectionPoint> sectionSubArray,
    float3 curPos,
    quaternion curQua,
    bool shouldTrackOnMove,
    float deltaTimeScaled,
    SplineSectionPoint lastSection,
    out float3 finalPos,
    out quaternion finalQua)
  {
    if (shouldTrackOnMove && this.ProcessTrackMovement(ref data, curPos, curQua, lastSection, deltaTimeScaled, out finalPos, out finalQua))
      return;
    if (((double) math.abs(data.movedValue) <= 9.9999997473787516E-05 ? 0 : (math.isfinite(data.movedValue) ? 1 : 0)) != 0)
    {
      float3 tangent;
      SplinePoint point;
      finalPos = this.OptimizedMoveBySpeed(sectionSubArray, data, out tangent, out point);
      finalQua = this.OptimizedLookTangentRotation(data, tangent, point);
    }
    else
    {
      finalPos = curPos;
      finalQua = curQua;
    }
  }

  [MethodImpl((MethodImplOptions) 256 /*0x0100*/)]
  private void ProcessEndMovement(
    ref JobSplineData data,
    SplineSectionPoint lastSection,
    float3 curPos,
    quaternion curQua,
    bool shouldTrackOnSlider,
    bool isSliding,
    bool isForwardSliding,
    float curveValue,
    float deltaTimeScaled,
    out float3 finalPos,
    out quaternion finalQua)
  {
    if (shouldTrackOnSlider && this.ProcessTrackMovement(ref data, curPos, curQua, lastSection, deltaTimeScaled, out finalPos, out finalQua))
      return;
    if (isSliding)
    {
      if (isForwardSliding)
        this.OptimizedForwardSliderMove(curPos, curQua, lastSection, data, curveValue, deltaTimeScaled, out finalPos, out finalQua);
      else
        this.OptimizedSlideMove(curPos, curQua, lastSection, data, curveValue, deltaTimeScaled, out finalPos, out finalQua);
    }
    else
    {
      finalPos = (float3) data.targetPosition;
      finalQua = curQua;
    }
  }

  [MethodImpl((MethodImplOptions) 256 /*0x0100*/)]
  private bool ProcessTrackMovement(
    ref JobSplineData data,
    float3 curPos,
    quaternion curQua,
    SplineSectionPoint lastSection,
    float deltaTimeScaled,
    out float3 finalPos,
    out quaternion finalQua)
  {
    if ((double) data.TrackDelay > 0.0)
    {
      data.TrackDelay -= deltaTimeScaled;
      finalPos = curPos;
      finalQua = curQua;
      return true;
    }
    Vector3 trackTargetPos = data.TrackTargetPos;
    if (!trackTargetPos.IsNaN() && (data.StopTrackMove != (byte) 1 || data.StopCondition != (byte) 1))
      return this.OptimizedTrackMove(curPos, curQua, lastSection, (float3) trackTargetPos, data, deltaTimeScaled, out finalPos, out finalQua);
    finalPos = curPos + math.mul(curQua, new float3(0.0f, 0.0f, 1f)) * data.moveSpeed * deltaTimeScaled;
    finalQua = curQua;
    if (data.exitForever == (byte) 1)
      data.hasExitForever = (byte) 1;
    return true;
  }

  [MethodImpl((MethodImplOptions) 256 /*0x0100*/)]
  private float3 OptimizedMoveBySpeed(
    NativeArray<SplineSectionPoint> sectionSubArray,
    JobSplineData data,
    out float3 tangent,
    out SplinePoint point)
  {
    point = SplineFollowJob.OptimizedCalcPositionByDistance(sectionSubArray, data.movedValue, data.splineClosed, out tangent, out int _);
    point = TPS.RunTime.Spline.Spline.JobSafe_TransformSplinePoint(point, data.toWorldMatrix);
    return (float3) point.position;
  }

  [MethodImpl((MethodImplOptions) 256 /*0x0100*/)]
  private float3 OptimizedMoveByTime(
    NativeArray<SplineSectionPoint> sectionSubArray,
    float totalDistance,
    float curveValue,
    JobSplineData data,
    out float3 tangent,
    out SplinePoint point)
  {
    float distance = totalDistance * curveValue;
    point = SplineFollowJob.OptimizedCalcPositionByDistance(sectionSubArray, distance, data.splineClosed, out tangent, out int _);
    point = TPS.RunTime.Spline.Spline.JobSafe_TransformSplinePoint(point, data.toWorldMatrix);
    return (float3) point.position;
  }

  [MethodImpl((MethodImplOptions) 256 /*0x0100*/)]
  private quaternion OptimizedLookTangentRotation(
    JobSplineData data,
    float3 tangent,
    SplinePoint point)
  {
    if (data.followRotation != (byte) 1 || (double) math.lengthsq(tangent) < 9.99999905104687E-09)
      return quaternion.identity;
    Vector3 x1 = data.toWorldMatrix.MultiplyVector((Vector3) tangent);
    float x2 = math.lengthsq((float3) x1);
    if ((double) x2 < 9.99999905104687E-09)
      return quaternion.identity;
    float num1 = math.rsqrt(x2);
    Vector3 forward = x1 * num1;
    float3 v = new float3(0.0f, 0.0f, 1f);
    float3 float3 = math.mul((quaternion) point.rotation, v);
    float x3 = math.lengthsq(float3);
    if ((double) x3 < 9.99999905104687E-09)
    {
      float3 = new float3(0.0f, 1f, 0.0f);
    }
    else
    {
      float num2 = math.rsqrt(x3);
      float3 *= num2;
    }
    return SplineFollowJob.FastLookRotation((float3) forward, float3);
  }

  [MethodImpl((MethodImplOptions) 256 /*0x0100*/)]
  private static quaternion FastLookRotation(float3 forward, float3 up)
  {
    float3 x1 = math.cross(up, forward);
    float x2 = math.lengthsq(x1);
    float3 y1 = (double) x2 >= 9.99999905104687E-09 ? x1 * math.rsqrt(x2) : math.normalize((double) math.abs(forward.y) < 0.89999997615814209 ? math.cross(new float3(0.0f, 1f, 0.0f), forward) : math.cross(new float3(1f, 0.0f, 0.0f), forward));
    up = math.cross(forward, y1);
    float x3 = y1.x;
    float x4 = up.x;
    float x5 = forward.x;
    float y2 = y1.y;
    float y3 = up.y;
    float y4 = forward.y;
    float z1 = y1.z;
    float z2 = up.z;
    float z3 = forward.z;
    float num1 = x3 + y3 + z3;
    if ((double) num1 > 0.0)
    {
      float num2 = math.sqrt(num1 + 1f) * 2f;
      float num3 = 1f / num2;
      return new quaternion((z2 - y4) * num3, (x5 - z1) * num3, (y2 - x4) * num3, 0.25f * num2);
    }
    if ((double) x3 > (double) y3 && (double) x3 > (double) z3)
    {
      float num4 = math.sqrt(1f + x3 - y3 - z3) * 2f;
      float num5 = 1f / num4;
      return new quaternion(0.25f * num4, (x4 + y2) * num5, (x5 + z1) * num5, (z2 - y4) * num5);
    }
    if ((double) y3 > (double) z3)
    {
      float num6 = math.sqrt(1f + y3 - x3 - z3) * 2f;
      float num7 = 1f / num6;
      return new quaternion((x4 + y2) * num7, 0.25f * num6, (y4 + z2) * num7, (x5 - z1) * num7);
    }
    float num8 = math.sqrt(1f + z3 - x3 - y3) * 2f;
    float num9 = 1f / num8;
    return new quaternion((x5 + z1) * num9, (y4 + z2) * num9, 0.25f * num8, (y2 - x4) * num9);
  }

  [MethodImpl((MethodImplOptions) 256 /*0x0100*/)]
  private bool OptimizedTrackMove(
    float3 curPos,
    quaternion curQua,
    SplineSectionPoint lastSection,
    float3 targetPos,
    JobSplineData data,
    float deltaTimeScaled,
    out float3 finalPos,
    out quaternion finalQua)
  {
    float3 x1 = targetPos - curPos;
    float x2 = math.lengthsq(x1);
    if ((double) x2 < 9.9999997473787516E-05)
    {
      finalPos = targetPos;
      finalQua = curQua;
      return true;
    }
    float num1 = math.sqrt(x2);
    float3 float3_1 = x1 / num1;
    float3 x3 = math.mul(curQua, new float3(0.0f, 0.0f, 1f));
    float num2 = math.length(x3);
    if ((double) num2 < 9.9999997473787516E-05)
    {
      x3 = new float3(0.0f, 0.0f, 1f);
      num2 = 1f;
    }
    float3 x4 = x3 / num2;
    float num3 = math.acos(math.clamp(math.dot(x4, float3_1), -1f, 1f)) * 57.29578f / math.max(0.1f, data.RotationSpeed);
    float3 float3_2;
    if ((double) num3 < 0.0099999997764825821)
    {
      finalQua = quaternion.LookRotation(float3_1, new float3(0.0f, 1f, 0.0f));
      float3_2 = float3_1;
    }
    else
    {
      float s = math.min(1f, deltaTimeScaled / num3);
      float3 forward = math.normalize(math.lerp(x4, float3_1, s));
      finalQua = quaternion.LookRotation(forward, new float3(0.0f, 1f, 0.0f));
      float3_2 = forward;
    }
    float num4 = data.moveSpeed * deltaTimeScaled;
    float3 float3_3 = float3_2 * num4;
    finalPos = curPos + float3_3;
    if (!math.all(math.isfinite(finalPos)))
      finalPos = curPos;
    return true;
  }

  [MethodImpl((MethodImplOptions) 256 /*0x0100*/)]
  private void OptimizedSlideMove(
    float3 curPos,
    quaternion curQua,
    SplineSectionPoint lastSection,
    JobSplineData data,
    float curveValue,
    float deltaTimeScaled,
    out float3 finalPos,
    out quaternion finalQua)
  {
    float num1 = 1f + curveValue;
    float num2 = data.moveSpeed * num1 * deltaTimeScaled;
    Vector3 vector = lastSection.tangent * num2;
    Vector3 vector3 = data.toWorldMatrix.MultiplyVector(vector);
    finalPos = curPos + (float3) vector3;
    finalQua = this.OptimizedLookTangentRotation(data, (float3) lastSection.tangent, lastSection.sectionPoint);
  }

  [MethodImpl((MethodImplOptions) 256 /*0x0100*/)]
  private void OptimizedForwardSliderMove(
    float3 curPos,
    quaternion curQua,
    SplineSectionPoint lastSection,
    JobSplineData data,
    float curveValue,
    float deltaTimeScaled,
    out float3 finalPos,
    out quaternion finalQua)
  {
    float num1 = 1f + curveValue;
    float num2 = data.moveSpeed * num1 * deltaTimeScaled;
    float3 x = math.mul(curQua, new float3(0.0f, 0.0f, 1f));
    float num3 = math.length(x);
    if ((double) num3 < 9.9999997473787516E-05)
    {
      x = new float3(0.0f, 0.0f, 1f);
      num3 = 1f;
    }
    float3 float3 = x / num3 * num2;
    finalPos = curPos + float3;
    if (!math.all(math.isfinite(finalPos)))
      finalPos = curPos;
    finalQua = curQua;
  }

  [MethodImpl((MethodImplOptions) 256 /*0x0100*/)]
  private static SplinePoint OptimizedCalcPositionByDistance(
    NativeArray<SplineSectionPoint> sectionPoints,
    float distance,
    byte splineClosed,
    out float3 tangent,
    out int index)
  {
    int num1 = sectionPoints.Length - 1;
    float distanceFromStart = sectionPoints[num1].distanceFromStart;
    int num2 = splineClosed == (byte) 1 ? 1 : 0;
    float num3 = 0.0f;
    if (num2 != 0)
    {
      distance -= math.floor(distance / distanceFromStart) * distanceFromStart;
    }
    else
    {
      double num4 = (double) math.clamp(distance, 0.0f, distanceFromStart);
      num3 = math.max(distance - distanceFromStart, 0.0f);
      distance = (float) num4;
    }
    float num5 = (double) distanceFromStart > 9.9999997473787516E-05 ? 1f / distanceFromStart : 0.0f;
    double num6;
    int index1 = math.clamp((int) (num6 = (double) math.clamp(distance * num5 * (float) num1, 0.0f, (float) num1)), 0, num1 - 1);
    int index2 = math.min(index1 + 1, num1);
    double num7 = (double) index1;
    float num8 = (float) (num6 - num7);
    index = index1;
    if (index1 == num1)
    {
      SplineSectionPoint splineSectionPoint = sectionPoints[num1];
      tangent = (float3) splineSectionPoint.tangent;
      return splineSectionPoint.sectionPoint;
    }
    SplineSectionPoint splineSectionPoint1 = sectionPoints[index1];
    SplineSectionPoint splineSectionPoint2 = sectionPoints[index2];
    SplinePoint splinePoint = new SplinePoint()
    {
      position = (Vector3) math.lerp((float3) splineSectionPoint1.sectionPoint.position, (float3) splineSectionPoint2.sectionPoint.position, num8),
      rotation = (Quaternion) math.slerp((quaternion) splineSectionPoint1.sectionPoint.rotation, (quaternion) splineSectionPoint2.sectionPoint.rotation, num8),
      scale = (Vector3) math.lerp((float3) splineSectionPoint1.sectionPoint.scale, (float3) splineSectionPoint2.sectionPoint.scale, num8)
    };
    tangent = math.lerp((float3) splineSectionPoint1.tangent, (float3) splineSectionPoint2.tangent, num8);
    if ((double) num3 > 9.9999997473787516E-05)
      splinePoint.position += (Vector3) (tangent * num3);
    return splinePoint;
  }

  public void Execute(int index)
  {
    JobSplineData data = this.splineDatas[index];
    NativeArrayIndex nativeArrayIndex;
    if (!this.SectionsIndexMap.TryGetValue(data.jobSplineId, out nativeArrayIndex))
      return;
    int startIndex = nativeArrayIndex.startIndex;
    int length = nativeArrayIndex.length;
    float3 curPos = this.positions[index];
    quaternion curQua = this.rotations[index];
    float deltaTimeScaled = this.deltaTime * data.TimeScale;
    SplineSectionPoint lastSection = this.AllSectionPoints[startIndex + length - 1];
    float distanceFromStart = lastSection.distanceFromStart;
    NativeArray<SplineSectionPoint> subArray = this.AllSectionPoints.GetSubArray(startIndex, length);
    Keyframe keyframe;
    NativeParallelMultiHashMapIterator<int> multiHashMapIterator;
    bool firstValue = this.SplineAnimationCurveFramesmap.TryGetFirstValue(data.uid, out keyframe, out multiHashMapIterator);
    float3 finalPos = curPos;
    quaternion finalQua = curQua;
    bool shouldTrackOnSlider = data.TrackMoveOnSlider == (byte) 1;
    bool shouldTrackOnMove = data.TrackMoveOnSplineMove == (byte) 1;
    bool isSliding = data.sliding == (byte) 1;
    bool isForwardSliding = data.forwardSliding == (byte) 1;
    switch (data.moveMode)
    {
      case SplineMoveMode.BySpeed:
        this.ProcessSpeedBasedMovement(ref data, firstValue, distanceFromStart, deltaTimeScaled, subArray, lastSection, curPos, curQua, shouldTrackOnSlider, shouldTrackOnMove, isSliding, isForwardSliding, out finalPos, out finalQua);
        break;
      case SplineMoveMode.ByTime:
        this.ProcessTimeBasedMovement(ref data, firstValue, distanceFromStart, deltaTimeScaled, subArray, lastSection, curPos, curQua, shouldTrackOnSlider, shouldTrackOnMove, isSliding, isForwardSliding, out finalPos, out finalQua);
        break;
    }
    this.splineDatas[index] = (data);
    this.positions[index] = (finalPos);
    if (data.followRotation != (byte) 1)
      this.rotations[index] = (curQua);
    else
      this.rotations[index] = (finalQua);
    this.SplineTargetPos[index] = (new SplineRaycastData()
    {
      followRot = data.followRotation,
      uid = data.uid,
      qua = (Quaternion) finalQua,
      finalPos = (Vector3) finalPos,
      startPos = (Vector3) curPos,
      useHitPos = data.ignoreHitPos == (byte) 1 ? (byte) 0 : (byte) 1,
      impactLayers = (int) data.impactLayers
    });
  }
}
