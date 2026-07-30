// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.AddOns.Agility.Vault
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Objects.CharacterAssist;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.AddOns.Agility;

[DefaultAbilityIndex(105)]
[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultAllowRotationalInput(false)]
[DefaultInputName("Jump")]
[DefaultUseRootMotionPosition(Ability.AbilityBoolOverride.True)]
[DefaultUseLookDirection(false)]
public class Vault : DetectObjectAbilityBase
{
  [Tooltip("Adds to the vault object's offset.z value to allow the ability to play sooner when the character is running versus walking. The x value represents the character's z velocity while the y represents the amount to add the Ability Start Location's depth offset value by.")]
  [SerializeField]
  protected AnimationCurve m_StartLocationDepthOffset = new AnimationCurve(new Keyframe[3]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(4f, 0.35f),
    new Keyframe(8f, 0.45f)
  });
  private float m_StartVelocity = -1f;
  private MoveTowardsLocation[] m_StartLocations;

  public AnimationCurve StartLocationDepthMultiplier
  {
    get => this.m_StartLocationDepthOffset;
    set => this.m_StartLocationDepthOffset = value;
  }

  public override float AbilityFloatData => this.m_StartVelocity;

  public override void Awake()
  {
    base.Awake();
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorVaultHorizontalMovement", new Action(this.OnVaultHorizontalMovement));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorVaultComplete", new Action(this.OnComplete));
  }

  public override bool CanStartAbility()
  {
    return this.m_CharacterLocomotion.Grounded && base.CanStartAbility();
  }

  public override bool AbilityWillStart()
  {
    if ((double) this.m_StartVelocity != -1.0)
      return true;
    this.m_StartVelocity = this.m_CharacterLocomotion.LocalLocomotionVelocity.z;
    return base.AbilityWillStart();
  }

  public override MoveTowardsLocation[] GetMoveTowardsLocations()
  {
    this.m_StartLocations = this.m_DetectedObject.GetComponentsInChildren<MoveTowardsLocation>();
    if (this.m_StartLocations != null && this.m_StartLocations.Length != 0)
    {
      for (int index = 0; index < this.m_StartLocations.Length; ++index)
      {
        Vector3 offset = this.m_StartLocations[index].Offset with
        {
          z = this.m_StartLocations[index].StartOffset.z + this.m_StartLocationDepthOffset.Evaluate(Mathf.Min(this.m_CharacterLocomotion.LocalLocomotionVelocity.z, (this.m_DetectedObject.transform.position - this.m_Transform.position).magnitude))
        };
        this.m_StartLocations[index].Offset = offset;
      }
    }
    return this.m_StartLocations;
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    return startingAbility is ItemAbility;
  }

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    return activeAbility is ItemAbility;
  }

  private void OnVaultHorizontalMovement()
  {
    this.m_CharacterLocomotion.AllowHorizontalCollisionDetection = false;
  }

  public override void Update()
  {
  }

  private void OnComplete()
  {
    this.m_CharacterLocomotion.AllowHorizontalCollisionDetection = true;
    this.StopAbility();
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    if (this.m_StartLocations != null && this.m_StartLocations.Length != 0)
    {
      for (int index = 0; index < this.m_StartLocations.Length; ++index)
      {
        Vector3 offset = this.m_StartLocations[index].Offset with
        {
          z = this.m_StartLocations[index].StartOffset.z
        };
        this.m_StartLocations[index].Offset = offset;
      }
    }
    this.m_StartVelocity = -1f;
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorVaultHorizontalMovement", new Action(this.OnVaultHorizontalMovement));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorVaultComplete", new Action(this.OnComplete));
  }
}
