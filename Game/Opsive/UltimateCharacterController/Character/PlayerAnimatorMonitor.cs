// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.PlayerAnimatorMonitor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character;

public class PlayerAnimatorMonitor : AnimatorMonitor
{
  private WheelPoseController _wheelPoseController;
  private float BrakeTimer;
  private float BrakeCD = 0.2f;

  public void SetBrakeCd(float _brakCd) => this.BrakeCD = _brakCd;

  protected override void Awake()
  {
    this._wheelPoseController = this.gameObject.SafeAddComponent<WheelPoseController>();
    base.Awake();
  }

  protected override void _OnAddAnimatorState(AnimatorMonitor.AnimatorState state)
  {
    this._wheelPoseController?.Stop();
  }

  public override float MoveSpdMult
  {
    get => this.moveSpdMult * this.TimeScale;
    set => this.moveSpdMult = FormulaCalculate.GetSpdMult(value);
  }

  public override float RunSpdMult
  {
    get => this.runSpdMult * this.TimeScale;
    set => this.runSpdMult = FormulaCalculate.GetSpdMult(value);
  }

  public override bool SetMovingParameter(bool value)
  {
    if (value)
    {
      int num = this.AddAnimatorState(AnimatorMonitor.AnimatorState.InMoving) ? 1 : 0;
      if (num != 0)
      {
        this.BrakeTimer = Time.unscaledTime;
        this.SetInMoveStart(true);
      }
      this.SetInBrake(false);
      this.SetDashBrake(false);
      return num != 0;
    }
    bool flag = this.HasFlag(AnimatorMonitor.AnimatorState.InMoving) && !this.HasFlag(AnimatorMonitor.AnimatorState.InCombat) && !this.HasFlag(AnimatorMonitor.AnimatorState.InJump);
    if (flag && !this.HasStatus(BlockModify.LockFly))
      flag = !this.HasFlag(AnimatorMonitor.AnimatorState.InFall);
    if (flag)
    {
      if ((double) Time.unscaledTime - (double) this.BrakeTimer > (double) this.BrakeCD)
        this.SetInBrake(true);
      else
        this.SetInBrake(true, 1);
    }
    if (this.HasFlag(AnimatorMonitor.AnimatorState.InCombat))
      this.SetInMoveStart(false);
    return this.RemoveAnimatorState(AnimatorMonitor.AnimatorState.InMoving);
  }

  public override bool SetInRunning(bool running)
  {
    int num = running ? (this._AddAnimatorState(AnimatorMonitor.AnimatorState.InRunning) ? 1 : 0) : (this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.InRunning) ? 1 : 0);
    if ((num & (running ? 1 : 0)) != 0)
    {
      if (this.HasFlag(AnimatorMonitor.AnimatorState.InCombat))
        return num != 0;
      if (this.BeUnit == null)
        return num != 0;
      if (!((Object) this.BeUnit.beObject != (Object) null))
        return num != 0;
      ((CharacterUnit) this.BeUnit).beObject.SetBodyTiltWeight(true);
      return num != 0;
    }
    if (this.BeUnit == null)
      return num != 0;
    if (!((Object) this.BeUnit.beObject != (Object) null))
      return num != 0;
    ((CharacterUnit) this.BeUnit).beObject.SetBodyTiltWeight(false);
    return num != 0;
  }
}
