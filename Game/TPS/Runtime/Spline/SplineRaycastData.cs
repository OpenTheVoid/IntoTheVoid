// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.SplineRaycastData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime.Spline;

public struct SplineRaycastData
{
  public byte followRot;
  public int uid;
  public Vector3 finalPos;
  public Quaternion qua;
  public Vector3 startPos;
  public int impactLayers;
  public byte isHit;
  public RaycastHit raycastHit;
  public byte useHitPos;
  public Vector3 fwd;
  public Vector3 velocity;
  public float radius;
}
