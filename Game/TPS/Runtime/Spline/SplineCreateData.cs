// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.SplineCreateData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime.Spline;

public struct SplineCreateData
{
  public int uid;
  public int splineID;
  public int splineLevelIndex;
  public Vector3 targetPosition;
  public float rotationZAxis;
  public float targetAnchorRatio;
  public SplineMoveMode moveMode;
  public float finishTime;
  public byte followRotation;
  public byte splineClosed;
  public byte sliding;
  public byte forwardSliding;
  public byte TrackMoveOnSplineMove;
  public byte TrackMoveOnSlider;
  public byte StopTrackMove;
  public float TrackDelay;
  public float RotationSpeed;
  public LayerMask LayerMask;

  public int jobSplineId => this.splineID * 1000 + this.splineLevelIndex;

  public float moveSpeed { get; set; }

  public byte ignoreHitPos { get; set; }

  public byte timeScaleByGlobal { get; set; }

  public byte exitForever { get; set; }
}
