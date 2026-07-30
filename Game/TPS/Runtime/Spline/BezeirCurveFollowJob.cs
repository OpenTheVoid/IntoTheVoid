// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.BezeirCurveFollowJob
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Burst;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Jobs;

#nullable disable
namespace TPS.RunTime.Spline;

[BurstCompile]
public struct BezeirCurveFollowJob : IJobParallelForTransform
{
  public float timeScale;
  public float deltaTime;
  public NativeArray<BezeirCurveData> bezeirCurveDatas;
  [ReadOnly]
  public NativeArray<Vector3> pointsDatas;
  [ReadOnly]
  public NativeArray<long> fac;
  [ReadOnly]
  public NativeParallelHashMap<int, NativeArrayIndex> bezeirCurveSectionsIndexMap;
  [WriteOnly]
  public NativeArray<SplineRaycastData> SplineTargetPos;

  public void Execute(int index, TransformAccess transform)
  {
    BezeirCurveData bezeirCurveData = this.bezeirCurveDatas[index];
    NativeArray<Vector3> subArray = this.pointsDatas.GetSubArray(this.bezeirCurveSectionsIndexMap[bezeirCurveData.uid].startIndex, this.bezeirCurveSectionsIndexMap[bezeirCurveData.uid].length);
    bezeirCurveData.t = Mathf.Clamp(bezeirCurveData.t + bezeirCurveData.velocity * this.deltaTime * this.timeScale, 0.0f, 1f);
    Vector3 vector3 = BezeirCurve.JobSafe_BezeirCurveCalculate(this.fac, subArray, bezeirCurveData.t);
    Vector3 forward = vector3 - transform.position;
    this.SplineTargetPos[index] = (new SplineRaycastData()
    {
      uid = bezeirCurveData.uid,
      followRot = bezeirCurveData.lookAtMoveDir,
      qua = Quaternion.LookRotation(forward, Vector3.up),
      finalPos = vector3,
      startPos = transform.position,
      impactLayers = bezeirCurveData.impactLayers,
      velocity = bezeirCurveData.velocity * forward,
      radius = bezeirCurveData.impactRadius
    });
    this.bezeirCurveDatas[index] = (bezeirCurveData);
  }
}
