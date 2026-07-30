// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.RotateData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public struct RotateData
{
  public PointConfig pointConfig;
  public BeUnit target;
  public int duration;
  public AnimationCurve mControlCurve;
  public Vector3 startOffset;
  public Vector3 rangeOffset;
  public Vector3 axis;
  public float angle;
}
