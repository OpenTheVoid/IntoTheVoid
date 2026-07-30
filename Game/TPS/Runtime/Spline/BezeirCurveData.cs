// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.BezeirCurveData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Spline;

public struct BezeirCurveData
{
  public int uid;
  public float t;
  public float velocity;
  public byte lookAtMoveDir;
  public int impactLayers;
  public float impactRadius;
}
