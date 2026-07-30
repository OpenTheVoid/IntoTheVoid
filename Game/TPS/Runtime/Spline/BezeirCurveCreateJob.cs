// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.BezeirCurveCreateJob
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

#nullable disable
namespace TPS.RunTime.Spline;

[BurstCompile]
public struct BezeirCurveCreateJob : IJobParallelFor
{
  [ReadOnly]
  public NativeArray<BezeirCurveCreateData> bezeirCurveCreateDatas;
  [WriteOnly]
  public NativeArray<BezeirCurveData> bezeirCurveDatas;

  public void Execute(int index)
  {
    BezeirCurveCreateData bezeirCurveCreateData = this.bezeirCurveCreateDatas[index];
    this.bezeirCurveDatas[index] = (new BezeirCurveData()
    {
      uid = bezeirCurveCreateData.uid,
      t = 0.0f,
      velocity = bezeirCurveCreateData.startVelocity,
      lookAtMoveDir = bezeirCurveCreateData.lookAtMoveDir,
      impactLayers = bezeirCurveCreateData.impactLayers,
      impactRadius = bezeirCurveCreateData.impactRadius
    });
  }
}
