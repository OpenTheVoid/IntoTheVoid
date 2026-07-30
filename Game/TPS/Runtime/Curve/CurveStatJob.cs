// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Curve.CurveStatJob
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Collections;
using Unity.Jobs;

#nullable disable
namespace TPS.RunTime.Curve;

public struct CurveStatJob : IJob
{
  public NativeArray<CurveTRS> Curves;
  public byte allClosed;

  public void Execute()
  {
    int length = this.Curves.Length;
    int num = 0;
    for (int index = 0; index < length; ++index)
    {
      if (this.Curves[index].Closed == (byte) 1)
        ++num;
    }
    this.allClosed = num >= length ? (byte) 1 : (byte) 0;
  }
}
