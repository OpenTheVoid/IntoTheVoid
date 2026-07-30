// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.SplineSectionCalculateJob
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
public struct SplineSectionCalculateJob : IJobParallelFor
{
  [WriteOnly]
  public NativeArray<SplineSectionPoint> SectionPoints;
  public float RatioPerSection;
  [ReadOnly]
  public NativeArray<SplinePoint> Points;
  public SplineMode Mode;
  public UnityEngine.Space SplineSpace;
  public Matrix4x4 localToWorldMatrix;
  public bool ClosedSpline;

  public void Execute(int index)
  {
    float t = math.min(1f, this.RatioPerSection * (float) (index + 1));
    this.SectionPoints[index] = (new SplineSectionPoint()
    {
      sectionPoint = TPS.RunTime.Spline.Spline.JobSafe_GetPoint(this.Points, this.Mode, this.SplineSpace, this.localToWorldMatrix, this.ClosedSpline, t),
      tangent = TPS.RunTime.Spline.Spline.JobSafe_GetForward(this.Points, this.Mode, this.SplineSpace, this.localToWorldMatrix, this.ClosedSpline, t)
    });
  }
}
