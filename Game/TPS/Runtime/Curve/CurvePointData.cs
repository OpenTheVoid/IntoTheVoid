// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Curve.CurvePointData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime.Curve;

public struct CurvePointData
{
  public Vector3 positionLocal;
  public ControlTypeEnum controlType;
  public Vector3 controlFirstLocal;
  public Vector3 controlSecondLocal;
}
