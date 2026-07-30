// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.IntegratePhysics
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Spline;

[BurstCompile]
internal struct IntegratePhysics : IJobParallelFor
{
  public NativeArray<SplineRaycastData> rayCastsData;
  [ReadOnly]
  public NativeArray<RaycastHit> Hits;

  public void Execute(int i)
  {
    SplineRaycastData splineRaycastData = this.rayCastsData[i];
    if ((double) this.Hits[i].normal.sqrMagnitude > 9.9999997473787516E-05)
    {
      splineRaycastData.isHit = (byte) 1;
      splineRaycastData.raycastHit = this.Hits[i];
    }
    else
      splineRaycastData.isHit = (byte) 0;
    this.rayCastsData[i] = (splineRaycastData);
  }
}
