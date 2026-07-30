// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Curve.CurveDisposeJob
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Collections;
using Unity.Jobs;

#nullable disable
namespace TPS.RunTime.Curve;

public struct CurveDisposeJob : IJobParallelFor
{
  public NativeArray<CurveTRS> Curves;

  public void Execute(int index) => this.Curves[index].Dispose();
}
