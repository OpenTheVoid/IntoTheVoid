// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Curve.CurveCreateData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime.Curve;

public struct CurveCreateData
{
  public Vector3 entityPosition;
  public Vector3 targetPosition;
  public int uid;
  public byte moveObject;
  public byte rotateObject;
  public float speed;
  public float rotateZ;
  public float targetAnchor;
  public float scaleXY;
}
