// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.ParabolaCollideJob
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
public struct ParabolaCollideJob : IJobParallelForTransform
{
  public NativeArray<ParabolaData> parabolaDatas;
  public NativeArray<RaycastHit> Hits;
  public NativeArray<SplineRaycastData> SplineTargetPos;

  public void Execute(int index, TransformAccess transform)
  {
    ParabolaData parabolaData = this.parabolaDatas[index];
    RaycastHit raycastHit = this.Hits[index];
    SplineRaycastData splineRaycastData = this.SplineTargetPos[index];
    if (splineRaycastData.isHit != (byte) 1)
      return;
    if (parabolaData.IsReflect == (byte) 1)
    {
      float3 y = math.normalize((float3) raycastHit.normal);
      float3 velocity = (float3) parabolaData.velocity;
      float num1 = math.length(velocity);
      float3 x = (velocity - 2f * math.dot(math.normalize(velocity), y) * y * num1) * parabolaData.ReflectDamp;
      if ((double) math.length(x) > 1.0 / 1000.0)
        x = math.normalize(x) * (num1 * parabolaData.ReflectDamp);
      parabolaData.velocity = (Vector3) x;
      float num2 = parabolaData.radius * 1.1f;
      splineRaycastData.finalPos = raycastHit.point + (Vector3) (y * num2);
      this.parabolaDatas[index] = (parabolaData);
    }
    this.SplineTargetPos[index] = (splineRaycastData);
  }
}
