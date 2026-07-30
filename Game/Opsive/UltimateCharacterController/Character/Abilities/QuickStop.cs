// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.QuickStop
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStopType(Ability.AbilityStopType.Automatic)]
[DefaultAbilityIndex(7)]
public class QuickStop : StoredInputAbilityBase
{
  [Tooltip("The value which differentiates between a walk and a run.")]
  [SerializeField]
  protected float m_SpeedChangeThreshold = 1f;
  [Tooltip("The threshold which indicates when the character has stopped.")]
  [SerializeField]
  protected float m_StopThreshold = 0.01f;
  [Tooltip("The number of times CanStartAbility must return true before the ability actually starts. Will prevent the ability from starting too soon.")]
  [SerializeField]
  protected int m_RequiredStartSuccessCount = 2;
  private int m_StartSuccessCount;
  private Vector2 m_AverageInput;
  private int m_StopIndex;
  private bool m_EventStop;

  public float SpeedChangeThreshold
  {
    get => this.m_SpeedChangeThreshold;
    set => this.m_SpeedChangeThreshold = value;
  }

  public float StopThreshold
  {
    get => this.m_StopThreshold;
    set => this.m_StopThreshold = value;
  }

  public int RequiredStartSuccessCount
  {
    get => this.m_RequiredStartSuccessCount;
    set => this.m_RequiredStartSuccessCount = value;
  }

  protected override bool UseRawInput => false;

  protected override bool RequireInput => true;

  public override int AbilityIntData => this.m_StopIndex;

  public override void Awake()
  {
    base.Awake();
    this.m_StartSuccessCount = this.m_RequiredStartSuccessCount;
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorStopMovementComplete", new Action(this.OnStopComplete));
  }

  public override bool CanStartAbility()
  {
    if (!base.CanStartAbility())
      return false;
    Vector2 rawInputVector = this.m_CharacterLocomotion.RawInputVector;
    if ((double) Mathf.Abs(rawInputVector.x) > (double) Mathf.Abs(this.m_Inputs[this.m_InputIndex].x) || (double) Mathf.Abs(rawInputVector.y) > (double) Mathf.Abs(this.m_Inputs[this.m_InputIndex].y) || (double) this.m_CharacterLocomotion.RawInputVector.sqrMagnitude > (double) this.m_StopThreshold)
      return false;
    this.m_AverageInput = Vector2.zero;
    for (int index = 0; index < this.m_InputCount; ++index)
      this.m_AverageInput += this.m_Inputs[index];
    this.m_AverageInput /= (float) this.m_InputCount;
    return (double) this.m_AverageInput.sqrMagnitude >= 0.0099999997764825821;
  }

  protected override void AbilityStarted()
  {
    this.m_StopIndex = 0;
    if (this.m_StartSuccessCount == 0)
      this.DeterminStopIndex();
    this.m_EventStop = false;
    base.AbilityStarted();
  }

  private void DeterminStopIndex()
  {
    if ((double) this.m_AverageInput.x > (double) this.m_SpeedChangeThreshold && (double) this.m_AverageInput.y > (double) this.m_SpeedChangeThreshold)
      this.m_StopIndex = 11;
    else if ((double) this.m_AverageInput.x > 0.0 && (double) this.m_AverageInput.y > 0.0)
      this.m_StopIndex = 3;
    else if ((double) this.m_AverageInput.x < -(double) this.m_SpeedChangeThreshold && (double) this.m_AverageInput.y > (double) this.m_SpeedChangeThreshold)
      this.m_StopIndex = 10;
    else if ((double) this.m_AverageInput.x < 0.0 && (double) this.m_AverageInput.y > 0.0)
      this.m_StopIndex = 2;
    else if ((double) this.m_AverageInput.x < -(double) this.m_SpeedChangeThreshold && (double) this.m_AverageInput.y < -(double) this.m_SpeedChangeThreshold)
      this.m_StopIndex = 15;
    else if ((double) this.m_AverageInput.x < 0.0 && (double) this.m_AverageInput.y < 0.0)
      this.m_StopIndex = 7;
    else if ((double) this.m_AverageInput.x > (double) this.m_SpeedChangeThreshold && (double) this.m_AverageInput.y < -(double) this.m_SpeedChangeThreshold)
      this.m_StopIndex = 16 /*0x10*/;
    else if ((double) this.m_AverageInput.x > 0.0 && (double) this.m_AverageInput.y < 0.0)
      this.m_StopIndex = 8;
    else if ((double) this.m_AverageInput.y > (double) this.m_SpeedChangeThreshold)
      this.m_StopIndex = 9;
    else if ((double) this.m_AverageInput.y > 0.0)
      this.m_StopIndex = 1;
    else if ((double) this.m_AverageInput.y < -(double) this.m_SpeedChangeThreshold)
      this.m_StopIndex = 14;
    else if ((double) this.m_AverageInput.y < 0.0)
      this.m_StopIndex = 6;
    else if ((double) this.m_AverageInput.x > (double) this.m_SpeedChangeThreshold)
      this.m_StopIndex = 13;
    else if ((double) this.m_AverageInput.x > 0.0)
      this.m_StopIndex = 5;
    else if ((double) this.m_AverageInput.x < -(double) this.m_SpeedChangeThreshold)
    {
      this.m_StopIndex = 12;
    }
    else
    {
      if ((double) this.m_AverageInput.x >= 0.0)
        return;
      this.m_StopIndex = 4;
    }
  }

  public override void Update()
  {
    base.Update();
    if (this.m_StartSuccessCount <= 0)
      return;
    if (!this.CanStartAbility())
      this.StopAbility();
    --this.m_StartSuccessCount;
    if (this.m_StartSuccessCount != 0)
      return;
    this.DeterminStopIndex();
    this.m_CharacterLocomotion.UpdateAbilityAnimatorParameters();
  }

  public override bool CanStopAbility()
  {
    return this.m_EventStop || (double) this.m_CharacterLocomotion.RawInputVector.sqrMagnitude > 1.0 / 1000.0;
  }

  private void OnStopComplete() => this.m_EventStop = true;

  protected override void AbilityStopped(bool force)
  {
    this.AbilityStopped(force, this.m_StartSuccessCount == 0);
    this.m_StartSuccessCount = this.m_RequiredStartSuccessCount;
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorStopMovementComplete", new Action(this.OnStopComplete));
  }

  private enum StopIndex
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
