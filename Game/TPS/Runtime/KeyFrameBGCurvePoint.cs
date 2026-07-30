// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.KeyFrameBGCurvePoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class KeyFrameBGCurvePoint
{
  public int Frame;
  public RootMotionCurvePoint Point;

  public KeyFrameBGCurvePoint(int frame, Vector3 position)
  {
    this.Frame = frame;
    this.Point = new RootMotionCurvePoint();
    this.Point.Position = position;
  }
}
