// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.JobSystem.TargetJobResult
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.JobSystem;

[Serializable]
public struct TargetJobResult
{
  public RaycastHit hitInfo;
  public float3 colliderPosition;
  public float distance;
  public int layer;
  public float followPriority;
  public float lockPriority;
  public float attackPriority;
  public bool isBlock;
  public bool isLockTarget;
  public bool isAimTarget;
  public bool isOutOfRangeTarget;
  public bool isFollowTarget;
  public bool isRaycastTarget;
  public bool isValid;
  public bool beUnitIsValid;
  public bool beUnitIsCharaCamp;
  public bool hasAimLockTriggerMark;
  public bool hasHurtBox;
}
