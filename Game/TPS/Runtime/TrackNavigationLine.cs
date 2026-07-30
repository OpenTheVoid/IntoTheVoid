// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TrackNavigationLine
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[RequireComponent(typeof (LineRenderer))]
public class TrackNavigationLine : CommonNavigationLine
{
  [Header("Track Property")]
  public float checkOffsetTime = 1f;
  public int OffsetDis = 8;
  [Header("Target Follow")]
  public float targetMoveThreshold = 0.5f;
  public float targetCheckInterval = 0.3f;
  private CoroutineHandle offsetCheckTimer;
  private BeUnit _followTarget;
  private Vector3 _lastTargetPos = Vector3.positiveInfinity;
  private float _nextTargetCheckTime;

  public void ApplyVisualParams(NavigationVisualParams visualParams)
  {
    if ((UnityEngine.Object) this.line == (UnityEngine.Object) null || (UnityEngine.Object) this.line.material == (UnityEngine.Object) null)
      return;
    this.line.material.SetColor("_Color", visualParams.Color);
  }

  protected override void OnDestroy()
  {
    base.OnDestroy();
    Timing.KillCoroutines(this.offsetCheckTimer);
  }

  public override void StartDrawLine(Vector3 targetPos)
  {
    this._lastTargetPos = targetPos;
    base.StartDrawLine(targetPos);
    Timing.KillCoroutines(this.offsetCheckTimer);
    if (this.autoRefresh)
      return;
    this.offsetCheckTimer = Timing.CallPeriodicallyUpdate(this.checkOffsetTime, new Action(this.FixOffset), true);
  }

  public override void ExitDrawLine()
  {
    base.ExitDrawLine();
    Timing.KillCoroutines(this.offsetCheckTimer);
    this.SetTargetUnit((BeUnit) null);
  }

  private void FixOffset()
  {
    if (!this.CheckCharacterOffset())
      return;
    this.RefreshLine();
  }

  public bool CheckCharacterOffset()
  {
    if (!this.line.enabled)
      return false;
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    if (character == null || (UnityEngine.Object) character.beObject == (UnityEngine.Object) null)
      return false;
    Vector3 position1 = character.beObject.transform.position;
    for (int index = 0; index < this.line.positionCount; ++index)
    {
      Vector3 position2 = this.line.GetPosition(index);
      if ((double) Vector3.Distance(position1, position2) <= (double) this.OffsetDis)
        return false;
    }
    return true;
  }

  public void SetTargetUnit(BeUnit targetUnit)
  {
    this._followTarget = targetUnit;
    this._lastTargetPos = this.GetTargetPosition(targetUnit);
    if (this._lastTargetPos != Vector3.positiveInfinity)
      this._targetPos = this._lastTargetPos;
    this._nextTargetCheckTime = 0.0f;
  }

  protected override void Update()
  {
    if (this.TryUpdateTargetPosition())
      this.RefreshLine();
    base.Update();
  }

  private bool TryUpdateTargetPosition()
  {
    if (this._followTarget == null || (double) this.targetCheckInterval > 0.0 && (double) Time.time < (double) this._nextTargetCheckTime)
      return false;
    if ((double) this.targetCheckInterval > 0.0)
      this._nextTargetCheckTime = Time.time + this.targetCheckInterval;
    Transform transform = this._followTarget.beObject?.transform;
    if ((UnityEngine.Object) transform == (UnityEngine.Object) null)
      return false;
    Vector3 position = transform.position;
    if (this._lastTargetPos != Vector3.positiveInfinity && (double) this.targetMoveThreshold > 0.0)
    {
      float num = this.targetMoveThreshold * this.targetMoveThreshold;
      if ((double) (position - this._lastTargetPos).sqrMagnitude < (double) num)
        return false;
    }
    this._lastTargetPos = position;
    this._targetPos = position;
    return true;
  }

  private Vector3 GetTargetPosition(BeUnit unit)
  {
    Transform transform = unit?.beObject?.transform;
    return !((UnityEngine.Object) transform == (UnityEngine.Object) null) ? transform.position : Vector3.positiveInfinity;
  }
}
