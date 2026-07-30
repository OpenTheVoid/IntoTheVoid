// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.QuickStart
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStopType(Ability.AbilityStopType.Automatic)]
[DefaultAbilityIndex(6)]
public class QuickStart : StoredInputAbilityBase
{
  [Tooltip("The value which differentiates between a walk and a run.")]
  [SerializeField]
  protected float m_SpeedChangeThreshold = 1f;
  private bool m_CanStart;
  private int m_StartIndex;
  private bool m_EventStop;

  public float SpeedChangeThreshold
  {
    get => this.m_SpeedChangeThreshold;
    set => this.m_SpeedChangeThreshold = value;
  }

  protected override bool UseRawInput => true;

  protected override bool RequireInput => false;

  public override int AbilityIntData => this.m_StartIndex;

  public override void Awake()
  {
    base.Awake();
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorStartMovementComplete", new Action(this.OnStartComplete));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnCharacterMoving", new Action<bool>(this.OnMoving));
  }

  private void OnMoving(bool moving)
  {
    if (moving)
      return;
    this.m_CanStart = true;
  }

  public override bool CanStartAbility()
  {
    if (!base.CanStartAbility() || (double) this.m_CharacterLocomotion.InputVector.sqrMagnitude == 0.0)
      return false;
    if (this.m_InputCount > 0)
      this.m_CanStart = false;
    return this.m_CanStart;
  }

  protected override void AbilityStarted()
  {
    Vector2 inputVector = this.m_CharacterLocomotion.InputVector;
    this.m_StartIndex = 0;
    if ((double) inputVector.x > (double) this.m_SpeedChangeThreshold && (double) inputVector.y > (double) this.m_SpeedChangeThreshold)
      this.m_StartIndex = 11;
    else if ((double) inputVector.x > 0.0 && (double) inputVector.y > 0.0)
      this.m_StartIndex = 3;
    else if ((double) inputVector.x < -(double) this.m_SpeedChangeThreshold && (double) inputVector.y > (double) this.m_SpeedChangeThreshold)
      this.m_StartIndex = 10;
    else if ((double) inputVector.x < 0.0 && (double) inputVector.y > 0.0)
      this.m_StartIndex = 2;
    else if ((double) inputVector.x < -(double) this.m_SpeedChangeThreshold && (double) inputVector.y < -(double) this.m_SpeedChangeThreshold)
      this.m_StartIndex = 15;
    else if ((double) inputVector.x < 0.0 && (double) inputVector.y < 0.0)
      this.m_StartIndex = 7;
    else if ((double) inputVector.x > (double) this.m_SpeedChangeThreshold && (double) inputVector.y < -(double) this.m_SpeedChangeThreshold)
      this.m_StartIndex = 16 /*0x10*/;
    else if ((double) inputVector.x > 0.0 && (double) inputVector.y < 0.0)
      this.m_StartIndex = 8;
    else if ((double) inputVector.y > (double) this.m_SpeedChangeThreshold)
      this.m_StartIndex = 9;
    else if ((double) inputVector.y > 0.0)
      this.m_StartIndex = 1;
    else if ((double) inputVector.y < -(double) this.m_SpeedChangeThreshold)
      this.m_StartIndex = 14;
    else if ((double) inputVector.y < 0.0)
      this.m_StartIndex = 6;
    else if ((double) inputVector.x > (double) this.m_SpeedChangeThreshold)
      this.m_StartIndex = 13;
    else if ((double) inputVector.x > 0.0)
      this.m_StartIndex = 5;
    else if ((double) inputVector.x < -(double) this.m_SpeedChangeThreshold)
      this.m_StartIndex = 12;
    else if ((double) inputVector.x < 0.0)
      this.m_StartIndex = 4;
    this.m_EventStop = false;
    this.m_CanStart = false;
    base.AbilityStarted();
  }

  public override bool CanStopAbility()
  {
    return this.m_EventStop || (double) this.m_CharacterLocomotion.RawInputVector.sqrMagnitude == 0.0;
  }

  private void OnStartComplete() => this.m_EventStop = true;

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorStartMovementComplete", new Action(this.OnStartComplete));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnCharacterMoving", new Action<bool>(this.OnMoving));
  }

  private enum StartIndex
  {
    None,
    WalkForward,
    WalkForwardTurnLeft,
    WalkForwardTurnRight,
    WalkStrafeLeft,
    WalkStrafeRight,
    WalkBackward,
    WalkBackwardTurnLeft,
    WalkBackwardTurnRight,
    RunForward,
    RunForwardTurnLeft,
    RunForwardTurnRight,
    RunStrafeLeft,
    RunStrafeRight,
    RunBackward,
    RunBackwardTurnLeft,
    RunBackwardTurnRight,
  }
}
