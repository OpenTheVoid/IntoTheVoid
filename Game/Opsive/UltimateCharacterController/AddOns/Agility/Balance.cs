// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.AddOns.Agility.Balance
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Utility;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.AddOns.Agility;

[DefaultAbilityIndex(107)]
[DefaultUseRootMotionPosition(Ability.AbilityBoolOverride.True)]
public class Balance : DetectGroundAbilityBase
{
  [Tooltip("A (0-1) value indicating how much influence the character should rotate towards the balance direction. Set to 1 to always face the balance direction.")]
  [Range(0.0f, 1f)]
  [SerializeField]
  protected float m_ForceDirectionInfluence;

  public float ForceDirectionInfluence
  {
    get => this.m_ForceDirectionInfluence;
    set => this.m_ForceDirectionInfluence = value;
  }

  public override bool ImmediateStartItemVerifier => true;

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterForceIndependentLook", true);
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    return startingAbility is SpeedChange || startingAbility is HeightChange;
  }

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    return activeAbility is SpeedChange || activeAbility is HeightChange;
  }

  public override void UpdateAnimator()
  {
    base.UpdateAnimator();
    this.m_CharacterLocomotion.InputVector = this.m_CharacterLocomotion.RawInputVector;
  }

  public override void UpdateRotation()
  {
    float num = Vector3.SignedAngle(this.m_Transform.forward, this.m_GroundTransform.forward, this.m_CharacterLocomotion.Up);
    if ((double) Mathf.Abs(num) > 90.0)
      num = 180f + num;
    float b = Mathf.Lerp(0.0f, MathUtility.ClampInnerAngle(num), this.m_CharacterLocomotion.MotorRotationSpeed * Time.deltaTime);
    Vector3 deltaRotation = this.m_CharacterLocomotion.DeltaRotation;
    deltaRotation.y = Mathf.Lerp(deltaRotation.y, b, this.m_ForceDirectionInfluence);
    this.m_CharacterLocomotion.DeltaRotation = deltaRotation;
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterForceIndependentLook", false);
  }
}
