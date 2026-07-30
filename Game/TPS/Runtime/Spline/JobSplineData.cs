// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.JobSplineData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime.Spline;

public struct JobSplineData
{
  public int uid { get; set; }

  public int splineID { get; set; }

  public int splineLevelIndex { get; set; }

  public int jobSplineId => this.splineID * 1000 + this.splineLevelIndex;

  public Vector3 targetPosition { get; set; }

  public SplineMoveMode moveMode { get; set; }

  public float moveSpeed { get; set; }

  public float movedValue { get; set; }

  public byte sliding { get; set; }

  public byte forwardSliding { get; set; }

  public byte reachTarget { get; set; }

  public byte splineClosed { get; set; }

  public Matrix4x4 toWorldMatrix { get; set; }

  public Vector3 TrackTargetPos { get; set; }

  public float TrackDelay { get; set; }

  public float RotationSpeed { get; set; }

  public byte TrackMoveOnSlider { get; set; }

  public byte TrackMoveOnSplineMove { get; set; }

  public byte StopTrackMove { get; set; }

  public byte StopCondition { get; set; }

  public float finishTime { get; set; }

  public LayerMask impactLayers { get; set; }

  public byte ignoreHitPos { get; set; }

  public byte followRotation { get; set; }

  public byte timeScaleByGlobal { get; set; }

  public float TimeScale { get; set; }

  public byte exitForever { get; set; }

  public byte hasExitForever { get; set; }
}
