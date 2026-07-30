// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Movement.AIMovementState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Movement;

public class AIMovementState : IDisposable
{
  public BeAIUnit beAIUnit;
  public BeAIObject beAIObject;
  public int currentPriority;
  public float startTime;
  public int allFrame;
  public MoveData currentRequest;
  public CoroutineHandle timer;
  public bool hadChange;
  public Vector3 direction;
  public bool fromFalter;
  public bool inMove;
  public float oldEndReachedDistance;
  public bool hasAddIgnoredCollider;
  public float[] cachedFrameDis;
  public float[] cachedCurveVal;
  public Coroutine movementCoroutine;
  public Vector3[] framePositions;
  public RaycastHit[] raycastHits;
  public Vector3 physicsVelocity;
  public bool isCompositeMovement;
  public MoveData secondaryRequest;

  public AIMovementState()
  {
    this.framePositions = new Vector3[64 /*0x40*/];
    this.raycastHits = new RaycastHit[16 /*0x10*/];
  }

  public void Reset()
  {
    this.beAIUnit = (BeAIUnit) null;
    this.beAIObject = (BeAIObject) null;
    this.currentPriority = 0;
    this.inMove = false;
    this.hadChange = false;
    this.hasAddIgnoredCollider = false;
    this.fromFalter = false;
    this.direction = Vector3.zero;
    this.startTime = 0.0f;
    this.oldEndReachedDistance = 0.0f;
    this.currentRequest = new MoveData();
    this.movementCoroutine = (Coroutine) null;
    if (this.timer.IsValid)
    {
      Timing.KillCoroutines(this.timer);
      this.timer = new CoroutineHandle();
    }
    if (this.cachedFrameDis != null)
    {
      IArrayPool<float>.Release(this.cachedFrameDis);
      this.cachedFrameDis = (float[]) null;
    }
    if (this.cachedCurveVal != null)
    {
      IArrayPool<float>.Release(this.cachedCurveVal);
      this.cachedCurveVal = (float[]) null;
    }
    this.isCompositeMovement = false;
    this.secondaryRequest = new MoveData();
  }

  public void Dispose()
  {
    if (this.movementCoroutine != null)
    {
      if (this.beAIUnit != null && (UnityEngine.Object) this.beAIUnit.beObject.gameObject != (UnityEngine.Object) null)
        this.beAIUnit.beObject.StopCoroutine(this.movementCoroutine);
      this.movementCoroutine = (Coroutine) null;
    }
    if (this.timer.IsValid)
    {
      Timing.KillCoroutines(this.timer);
      this.timer = new CoroutineHandle();
    }
    if (this.cachedFrameDis != null)
    {
      IArrayPool<float>.Release(this.cachedFrameDis);
      this.cachedFrameDis = (float[]) null;
    }
    if (this.cachedCurveVal != null)
    {
      IArrayPool<float>.Release(this.cachedCurveVal);
      this.cachedCurveVal = (float[]) null;
    }
    if (this.framePositions != null)
      Array.Clear((Array) this.framePositions, 0, this.framePositions.Length);
    if (this.raycastHits == null)
      return;
    Array.Clear((Array) this.raycastHits, 0, this.raycastHits.Length);
  }
}
