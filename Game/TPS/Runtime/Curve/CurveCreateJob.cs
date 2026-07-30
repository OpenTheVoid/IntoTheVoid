// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Curve.CurveCreateJob
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Collections;
using Unity.Jobs;

#nullable disable
namespace TPS.RunTime.Curve;

public struct CurveCreateJob : IJobParallelFor
{
  [WriteOnly]
  public NativeArray<CurveTRS> Curves;
  [ReadOnly]
  public NativeList<CurveCreateData> CreateDatas;

  public void Execute(int index)
  {
    CurveTRS curveTrs = new CurveTRS();
    CurveCreateData createData = this.CreateDatas[index];
    this.Curves[index] = curveTrs;
  }
}
