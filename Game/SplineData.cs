// Decompiled with JetBrains decompiler
// Type: SplineData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using Sirenix.Serialization;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class SplineData
{
  public int mId;
  public string mName;
  [HideInInspector]
  public BGCurvePoint[] mPoints;
  [OdinSerialize]
  public Dictionary<int, PointData[]> mPointsDataLookUpTable;

  public void InitializeRuntimeData()
  {
  }
}
