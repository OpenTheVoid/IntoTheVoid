// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.BezeirCurveCollideJob
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Burst;
using Unity.Collections;
using UnityEngine.Jobs;

#nullable disable
namespace TPS.RunTime.Spline;

[BurstCompile]
public struct BezeirCurveCollideJob : IJobParallelForTransform
{
  public NativeArray<SplineRaycastData> SplineTargetPos;

  public void Execute(int index, TransformAccess transform)
  {
    SplineRaycastData splineRaycastData = this.SplineTargetPos[index];
    if (splineRaycastData.isHit != (byte) 1)
      return;
    this.SplineTargetPos[index] = (splineRaycastData);
  }
}
