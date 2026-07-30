// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.ParabolaData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime.Spline;

public struct ParabolaData
{
  public int uid;
  public Vector3 velocity;
  public float gravity;
  public float speedMulti;
  public byte lookAtMoveDir;
  public int impactLayers;
  public byte IsReflect;
  public float ReflectDamp;
  public float radius;
  public float stopVelocity;
  public Vector3 windDirection;
  public byte applyWind;
  public float baseSpeed;
}
