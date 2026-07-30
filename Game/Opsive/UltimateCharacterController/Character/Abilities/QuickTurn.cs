// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.QuickTurn
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStopType(Ability.AbilityStopType.Automatic)]
[DefaultAbilityIndex(8)]
public class QuickTurn : StoredInputAbilityBase
{
  [Tooltip("The minimum value of the input vector required for the ability to start.")]
  [SerializeField]
  protected float m_MinInputSqrMagnitude = 0.1f;
  [Tooltip("The value which differentiates between a walk and a run.")]
  [SerializeField]
  protected float m_SpeedChangeThreshold = 1f;
  private Vector2 m_AverageInput;
  private float m_StateIndex;
  private bool m_EventStop;

  public float SpeedChangeThreshold
  {
    get => this.m_SpeedChangeThreshold;
    set => this.m_SpeedChangeThreshold = value;
  }

  public float MinInputSqrMagnitude
  {
    get => this.m_MinInputSqrMagnitude;
    set => this.m_MinInputSqrMagnitude = value;
  }

  protected override bool UseRawInput => true;

  protected override bool RequireInput => true;

  public override float AbilityFloatData => this.m_StateIndex;

  public override void Awake()
  {
    base.Awake();
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorQuickTurnComplete", new Action(this.OnQuickTurnComplete));
  }

  public override bool CanStartAbility()
  {
    if (!base.CanStartAbility() || (double) this.m_CharacterLocomotion.RawInputVector.sqrMagnitude < (double) this.m_MinInputSqrMagnitude)
      return false;
    this.m_AverageInput = Vector2.zero;
    for (int index = 0; index < this.m_InputCount; ++index)
      this.m_AverageInput += this.m_Inputs[index];
    this.m_AverageInput /= (float) this.m_InputCount;
    return ((double) this.m_CharacterLocomotion.RawInputVector.x != 0.0 && (double) this.m_AverageInput.x != 0.0 && (double) Mathf.Sign(this.m_AverageInput.x) != (double) Mathf.Sign(this.m_CharacterLocomotion.RawInputVector.x) || (double) this.m_CharacterLocomotion.RawInputVector.y != 0.0 && (double) this.m_AverageInput.y != 0.0 && (double) Mathf.Sign(this.m_AverageInput.y) != (double) Mathf.Sign(this.m_CharacterLocomotion.RawInputVector.y)) && (double) Vector2.Dot(this.m_CharacterLocomotion.RawInputVector, this.m_AverageInput) <= -0.5;
  }

  protected override void AbilityStarted()
  {
    this.m_StateIndex = (double) Mathf.Abs(this.m_AverageInput.x) > (double) this.m_SpeedChangeThreshold || (double) Mathf.Abs(this.m_AverageInput.y) > (double) this.m_SpeedChangeThreshold ? 1f : 0.0f;
    this.m_EventStop = false;
    this.m_CharacterLocomotion.ForceRootMotionRotation = true;
    base.AbilityStarted();
  }

  private void OnQuickTurnComplete() => this.m_EventStop = true;

  public override bool CanStopAbility() => this.m_EventStop || !this.m_CharacterLocomotion.Moving;

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    this.m_CharacterLocomotion.ForceRootMotionRotation = false;
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorQuickTurnComplete", new Action(this.OnQuickTurnComplete));
  }
}
