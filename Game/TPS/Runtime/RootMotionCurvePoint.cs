// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.RootMotionCurvePoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class RootMotionCurvePoint
{
  public BGCurvePoint.ControlTypeEnum ControlType;
  public Vector3 Position;
  public Vector3 ControlFirstLocal;
  public Vector3 ControlSecondLocal;
}
