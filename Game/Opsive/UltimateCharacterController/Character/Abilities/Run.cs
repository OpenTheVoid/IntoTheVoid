// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Run
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Utility;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[AllowDuplicateTypes]
[DefaultInputName("Change Speeds")]
[DefaultStartType(Ability.AbilityStartType.ButtonDownContinuous)]
[DefaultStopType(Ability.AbilityStopType.ButtonUp)]
public class Run : Ability
{
  [Tooltip("The speed multiplier when the ability is active.")]
  [SerializeField]
  protected float m_SpeedChangeMultiplier = 2f;
  [Tooltip("The minimum value the SpeedChangeMultiplier can change the InputVector value to.")]
  [SerializeField]
  protected float m_MinSpeedChangeValue = -2f;
  [Tooltip("The maximum value the SpeedChangeMultiplier can change the InputVector to.")]
  [SerializeField]
  protected float m_MaxSpeedChangeValue = 2f;
  [Tooltip("Specifies the value to set the Speed Animator parameter to.")]
  [SerializeField]
  protected float m_SpeedParameter = 1f;
  [Tooltip("Does the ability require movement in order to stay active?")]
  [SerializeField]
  protected bool m_RequireMovement = true;
  [SerializeField]
  protected float m_changetTime;
  private float allTime;

  public float SpeedChangeMultiplier
  {
    get => this.m_SpeedChangeMultiplier;
    set => this.m_SpeedChangeMultiplier = value;
  }

  public float MinSpeedChangeValue
  {
    get => this.m_MinSpeedChangeValue;
    set => this.m_MinSpeedChangeValue = value;
  }

  public float MaxSpeedChangeValue
  {
    get => this.m_MaxSpeedChangeValue;
    set => this.m_MaxSpeedChangeValue = value;
  }

  public float SpeedParameter
  {
    get => this.m_SpeedParameter;
    set => this.m_SpeedParameter = value;
  }

  public bool RequireMovement
  {
    get => this.m_RequireMovement;
    set => this.m_RequireMovement = value;
  }

  public float ChangetTime
  {
    get => this.m_changetTime;
    set => this.m_changetTime = value;
  }

  public override bool IsConcurrent => true;

  public override bool CanStartAbility()
  {
    if (!base.CanStartAbility())
      return false;
    return !this.m_RequireMovement || this.m_CharacterLocomotion.Moving;
  }

  protected override bool ShouldCheckInput() => false;

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.m_SpeedChangeMultiplier = 0.0f;
    if ((double) this.m_SpeedParameter == -1.0)
      return;
    this.SetSpeedParameter(this.m_SpeedParameter);
  }

  public override void Update()
  {
    base.Update();
    if (this.m_RequireMovement && !this.m_CharacterLocomotion.Moving)
    {
      this.StopAbility(true);
    }
    else
    {
      Vector2 vector2 = this.m_CharacterLocomotion.InputVector;
      vector2.x = Mathf.Clamp(vector2.x * this.m_SpeedChangeMultiplier, this.m_MinSpeedChangeValue, this.m_MaxSpeedChangeValue);
      vector2.y = Mathf.Clamp(vector2.y * this.m_SpeedChangeMultiplier, this.m_MinSpeedChangeValue, this.m_MaxSpeedChangeValue);
      this.m_CharacterLocomotion.InputVector = vector2;
      vector2 = this.m_CharacterLocomotion.RawInputVector;
      vector2.x = Mathf.Clamp(vector2.x * this.m_SpeedChangeMultiplier, this.m_MinSpeedChangeValue, this.m_MaxSpeedChangeValue);
      vector2.y = Mathf.Clamp(vector2.y * this.m_SpeedChangeMultiplier, this.m_MinSpeedChangeValue, this.m_MaxSpeedChangeValue);
      this.m_CharacterLocomotion.RawInputVector = vector2;
    }
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_CharacterLocomotion.gameObject, "OnCharacterMoving", this.m_CharacterLocomotion.Moving);
    this.SetSpeedParameter(0.0f);
  }
}
