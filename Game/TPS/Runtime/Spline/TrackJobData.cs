// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.TrackJobData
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
public struct TrackJobData : IJobParallelForTransform
{
  public float timer;
  public float timerScale;
  public NativeArray<TrackSplineCreateData> trackSplineData;
  [ReadOnly]
  public NativeParallelMultiHashMap<int, Keyframe> SplineAnimationCurveFramesmap;
  [WriteOnly]
  public NativeArray<SplineRaycastData> SplineTargetPos;
  private static readonly Vector3 s_Forward = Vector3.forward;
  private static readonly Vector3 s_Zero = Vector3.zero;
  private const float kEpsilon = 0.0001f;

  public void Execute(int i, TransformAccess transform)
  {
    TrackSplineCreateData splineCreateData = this.trackSplineData[i];
    if (splineCreateData.splineClosed != (byte) 0 || splineCreateData.targetPosition.IsNaN())
      return;
    Vector3 position = transform.position;
    Vector3 targetPosition = splineCreateData.targetPosition;
    Vector3 x1 = targetPosition - position;
    float x2 = math.lengthsq((float3) x1);
    Vector3 vector3_1 = splineCreateData.forwardNormal;
    Vector3 vector3_2 = (double) x1.sqrMagnitude > 9.9999997473787516E-05 ? (Vector3) math.normalize((float3) x1) : TrackJobData.s_Forward;
    if (splineCreateData.reachTarget == (byte) 1)
    {
      Vector3 vector3_3;
      if (splineCreateData.sliding == (byte) 1)
      {
        float num1 = 0.0f;
        Keyframe keyframe1 = new Keyframe();
        NativeParallelMultiHashMapIterator<int> multiHashMapIterator;
        if (this.SplineAnimationCurveFramesmap.TryGetFirstValue(splineCreateData.uid, out keyframe1, out multiHashMapIterator))
        {
          float ratio = (float) (1.0 - (double) math.sqrt(x2) / (double) math.max(0.0001f, splineCreateData.searchRange));
          Keyframe lastFrame;
          num1 = TPS.RunTime.Spline.Spline.JobSafe_AnimationCurveEvaluate(keyframe1, ratio, out lastFrame);
          Keyframe keyframe2;
          while (this.SplineAnimationCurveFramesmap.TryGetNextValue(out keyframe2, ref multiHashMapIterator))
            num1 = TPS.RunTime.Spline.Spline.JobSafe_AnimationCurveEvaluate(keyframe2, ratio, out lastFrame);
        }
        float num2 = (float) ((double) this.timer * (double) this.timerScale * (1.0 + (double) num1));
        vector3_3 = position + splineCreateData.speed * num2;
      }
      else
        vector3_3 = position;
      splineCreateData.finalPos = vector3_3;
    }
    else
    {
      float num3 = math.length((float3) splineCreateData.speed);
      Vector3 vector3_4 = transform.worldToLocalMatrix.MultiplyVector(num3 * vector3_2);
      if (!vector3_2.IsNaN() && (double) math.lengthsq((float3) (vector3_2 - vector3_1)) > 9.9999997473787516E-05)
      {
        float3 y1 = math.normalize((float3) vector3_2);
        float3 x3 = math.normalize((float3) vector3_1);
        float y2 = math.min(math.acos(math.clamp(math.dot(x3, y1), -1f, 1f)) * 57.29578f, (float) splineCreateData.rotateSpeed);
        float s = math.min(1f, (float) splineCreateData.rotateSpeed * this.timer / math.max(1f / 1000f, y2));
        vector3_1 = (Vector3) math.normalize(math.lerp(x3, y1, s));
      }
      Vector3 vector3_5 = transform.worldToLocalMatrix.MultiplyVector(vector3_1);
      Quaternion quaternion = Quaternion.LookRotation(vector3_5);
      Vector3 vector3_6 = (double) math.lengthsq((float3) vector3_5) <= 9.9999997473787516E-05 ? splineCreateData.speed : transform.localToWorldMatrix.MultiplyVector(quaternion * vector3_4);
      float num4 = math.length((float3) (targetPosition - position));
      float ratio = (float) (1.0 - (double) num4 / (double) math.max(0.0001f, splineCreateData.searchRange));
      float num5 = 0.0f;
      Keyframe keyframe3 = new Keyframe();
      NativeParallelMultiHashMapIterator<int> multiHashMapIterator;
      if (this.SplineAnimationCurveFramesmap.TryGetFirstValue(splineCreateData.uid, out keyframe3, out multiHashMapIterator))
      {
        Keyframe lastFrame;
        num5 = TPS.RunTime.Spline.Spline.JobSafe_AnimationCurveEvaluate(keyframe3, ratio, out lastFrame);
        Keyframe keyframe4;
        while (this.SplineAnimationCurveFramesmap.TryGetNextValue(out keyframe4, ref multiHashMapIterator))
          num5 = TPS.RunTime.Spline.Spline.JobSafe_AnimationCurveEvaluate(keyframe4, ratio, out lastFrame);
      }
      Vector3 vector3_7 = vector3_6 * (this.timer * (1f + num5));
      splineCreateData.speed = vector3_6;
      splineCreateData.reachTarget = (double) num4 < (double) splineCreateData.offsetDistance ? (byte) 1 : (byte) 0;
      splineCreateData.forwardNormal = vector3_1;
      splineCreateData.finalPos = position + vector3_7;
      Vector3 finalPos = splineCreateData.finalPos;
    }
    this.trackSplineData[i] = (splineCreateData);
    this.SplineTargetPos[i] = (new SplineRaycastData()
    {
      uid = splineCreateData.uid,
      fwd = vector3_1,
      finalPos = splineCreateData.finalPos,
      startPos = transform.position,
      impactLayers = (int) splineCreateData.impactLayers
    });
  }
}
