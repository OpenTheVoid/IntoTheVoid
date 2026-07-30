// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Items.InAirMeleeUse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Items.Actions;
using Opsive.UltimateCharacterController.SurfaceSystem;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities.Items;

[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultInputName("Fire1")]
[DefaultItemStateIndex(2)]
[DefaultState("Use")]
[AllowDuplicateTypes]
public class InAirMeleeUse : Use
{
  [Tooltip("The amount of force that should be applied at the start of the ability.")]
  [SerializeField]
  protected Vector3 m_UpwardForce = new Vector3(0.0f, 1f, 0.0f);
  [Tooltip("The number of frames that the upward force is applied in.")]
  [SerializeField]
  protected int m_UpwardForceFrames = 4;
  [Tooltip("The amount of force that should be applied when the character starts to fall.")]
  [SerializeField]
  protected Vector3 m_DownwardForce = new Vector3(0.0f, -15f, 0.0f);
  [Tooltip("The number of frames that the downward force is applied in.")]
  [SerializeField]
  protected int m_DownwardForceFrames = 4;
  [Tooltip("Can the ability stop while the character is still in the air?")]
  [SerializeField]
  protected bool m_AllowInAirStop;
  [Tooltip("The value of the ItemSubstateIndex parameter when the character has becomes grounded after performing the use.")]
  [SerializeField]
  protected int m_OnGroundedSubstateIndex = 11;
  [Tooltip("The impact effect that should be played when the character is grounded.")]
  [SerializeField]
  protected SurfaceImpact m_GroundImpact;
  [Tooltip("The amount of positional force to add to the camera when the character is grounded.")]
  [SerializeField]
  protected MinMaxVector3 m_GroundPositionCameraRecoil;
  [Tooltip("The amount of rotational recoil to add to the camera when the character is grounded.")]
  [SerializeField]
  protected MinMaxVector3 m_GroundRotationCameraRecoil = new MinMaxVector3(new Vector3(-40f, -40f, 0.0f), new Vector3(40f, 40f, 0.0f), new Vector3(20f, 20f, 0.0f));
  private Jump m_JumpAbility;
  private bool m_AppliedDownwardForce;
  private bool m_UseOnGroundedSubstate;

  public Vector3 UpwardForce
  {
    get => this.m_UpwardForce;
    set => this.m_UpwardForce = value;
  }

  public int UpwardForceFrames
  {
    get => this.m_UpwardForceFrames;
    set => this.m_UpwardForceFrames = value;
  }

  public Vector3 DownwardForce
  {
    get => this.m_DownwardForce;
    set => this.m_DownwardForce = value;
  }

  public int DownwardForceFrames
  {
    get => this.m_DownwardForceFrames;
    set => this.m_DownwardForceFrames = value;
  }

  public bool AllowInAirStop
  {
    get => this.m_AllowInAirStop;
    set => this.m_AllowInAirStop = value;
  }

  public MinMaxVector3 GroundPositionCameraRecoil
  {
    get => this.m_GroundPositionCameraRecoil;
    set => this.m_GroundPositionCameraRecoil = value;
  }

  public MinMaxVector3 GroundRotationCameraRecoil
  {
    get => this.m_GroundRotationCameraRecoil;
    set => this.m_GroundRotationCameraRecoil = value;
  }

  public override bool CanReceiveMultipleStarts => false;

  public override void Awake()
  {
    base.Awake();
    this.m_JumpAbility = this.m_CharacterLocomotion.GetAbility<Jump>();
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnCharacterGrounded", new Action<bool>(this.OnGrounded));
  }

  public override bool CanStartAbility()
  {
    if (this.m_CharacterLocomotion.Grounded || !base.CanStartAbility())
      return false;
    bool flag = false;
    if (this.m_SlotID == -1)
    {
      for (int index = 0; index < this.m_UsableItems.Length; ++index)
      {
        if (this.m_UsableItems[index] is MeleeWeapon)
          flag = true;
        else
          this.m_UsableItems[index] = (IUsableItem) null;
      }
    }
    else if (this.m_UsableItems[0] is MeleeWeapon)
      flag = true;
    else
      this.m_UsableItems[0] = (IUsableItem) null;
    return flag;
  }

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    return base.ShouldStopActiveAbility(activeAbility) || activeAbility is Jump || activeAbility is Use;
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    return base.ShouldBlockAbilityStart(startingAbility) || startingAbility is Jump || startingAbility is Use;
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.m_CharacterLocomotion.AddRelativeForce(this.m_UpwardForce, this.m_UpwardForceFrames);
    this.m_AppliedDownwardForce = false;
    this.m_UseOnGroundedSubstate = false;
    for (int index = 0; index < this.m_UsableItems.Length; ++index)
      this.ScheduleCompleteEvent(index, false);
  }

  public override int GetItemSubstateIndex(int slotID)
  {
    return this.m_UseOnGroundedSubstate && (this.m_SlotID == -1 && this.m_UsableItems[slotID] != null || this.m_SlotID != -1 && this.m_UsableItems[0] != null) ? this.m_OnGroundedSubstateIndex : base.GetItemSubstateIndex(slotID);
  }

  public override void LateUpdate()
  {
    base.LateUpdate();
    if (this.m_AppliedDownwardForce || (double) this.m_CharacterLocomotion.LocalVelocity.y >= 0.0)
      return;
    this.m_CharacterLocomotion.AddRelativeForce(this.m_DownwardForce, this.m_DownwardForceFrames);
    this.m_AppliedDownwardForce = true;
  }

  public override bool CanStopAbility()
  {
    return (!this.m_AllowInAirStop && this.m_CharacterLocomotion.Grounded || this.m_JumpAbility != null && this.m_JumpAbility.IsActive) && base.CanStopAbility();
  }

  private void OnGrounded(bool grounded)
  {
    if (!this.IsActive || !grounded)
      return;
    SurfaceManager.SpawnEffect(this.m_CharacterLocomotion.GroundRaycastHit, this.m_GroundImpact, this.m_CharacterLocomotion.GravityDirection, this.m_CharacterLocomotion.TimeScale, this.m_GameObject);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<Vector3, Vector3, float>((object) this.m_GameObject, "OnAddSecondaryCameraForce", this.m_GroundPositionCameraRecoil.RandomValue, this.m_GroundRotationCameraRecoil.RandomValue, 0.0f);
    if (this.CanStopAbility())
    {
      this.StopAbility();
    }
    else
    {
      this.m_UseOnGroundedSubstate = true;
      this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
    }
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnCharacterGrounded", new Action<bool>(this.OnGrounded));
  }
}
