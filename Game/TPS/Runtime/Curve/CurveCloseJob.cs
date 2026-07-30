// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Curve.CurveCloseJob
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Collections;
using Unity.Jobs;

#nullable disable
namespace TPS.RunTime.Curve;

public struct CurveCloseJob : IJobParallelFor
{
  public NativeArray<CurveTRS> Curves;
  [ReadOnly]
  public NativeList<int> UIDs;

  public void Execute(int index)
  {
    CurveTRS curveTrs = this.Curves[index];
    int length = this.UIDs.Length;
    for (int index1 = 0; index1 < length; ++index1)
    {
      if (curveTrs.UID == this.UIDs[index1])
        curveTrs.Closed = (byte) 1;
    }
  }
}
