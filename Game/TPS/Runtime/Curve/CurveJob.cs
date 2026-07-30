// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Curve.CurveJob
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Collections;
using UnityEngine.Jobs;

#nullable disable
namespace TPS.RunTime.Curve;

public struct CurveJob : IJobParallelForTransform
{
  public NativeArray<CurveTRS> Curves;
  [ReadOnly]
  public TransformAccessArray Transforms;

  public void Execute(int index, TransformAccess transform)
  {
    this.Curves[index].Update(transform);
    this.Curves[index].Curve.Update();
  }
}
