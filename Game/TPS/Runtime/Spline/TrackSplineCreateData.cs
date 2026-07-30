// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.TrackSplineCreateData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime.Spline;

public struct TrackSplineCreateData
{
  public int uid;
  public float offsetDistance;
  public int rotateSpeed;
  public Vector3 speed;
  public byte sliding;
  public byte reachTarget;
  public float searchRange;
  public Vector3 targetPosition;
  public LayerMask impactLayers;
  public Vector3 forwardNormal;
  public byte splineClosed;
  public Vector3 finalPos;
}
