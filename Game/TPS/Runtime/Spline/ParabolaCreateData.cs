// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.ParabolaCreateData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime.Spline;

public struct ParabolaCreateData
{
  public int uid;
  public Vector3 startPosition;
  public Vector3 endPosition;
  public float initialAngle;
  public float gravity;
  public float speedMulti;
  public byte lookAtMoveDir;
  public byte IsReflect;
  public float BaseSpeedMult;
  public byte FixedSpeed;
  public byte SetStartVelocity;
  public byte fireIgnoreGravity;
  public float StartVelocity;
  public float ReflectDamp;
  public int impactLayers;
  public float radius;
  public float stopVelocity;
  public float baseSpeed;
  public Vector3 windDirection;
  public byte applyWind;
}
