// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.SpherecastCommands
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Spline;

[BurstCompile]
public struct SpherecastCommands : IJobParallelFor
{
  [ReadOnly]
  public NativeArray<SplineRaycastData> SplineTargetPos;
  [WriteOnly]
  public NativeArray<SpherecastCommand> Raycasts;

  public void Execute(int i)
  {
    SplineRaycastData splineRaycastData = this.SplineTargetPos[i];
    Vector3 startPos = splineRaycastData.startPos;
    Vector3 x = splineRaycastData.finalPos - startPos;
    float distance = math.length((float3) x);
    if ((double) distance < 9.9999997473787516E-05)
    {
      this.Raycasts[i] = new SpherecastCommand(startPos, splineRaycastData.radius, Vector3.forward, 0.0001f, (splineRaycastData.impactLayers));
    }
    else
    {
      Vector3 direction = x / distance;
      this.Raycasts[i] = new SpherecastCommand(startPos, splineRaycastData.radius, direction, distance, (splineRaycastData.impactLayers));
    }
  }
}
