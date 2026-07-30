// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.AddOns.Agility.DashEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Utility;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.AddOns.Agility;

[DefaultStartType(Ability.AbilityStartType.Manual)]
[DefaultStopType(Ability.AbilityStopType.Manual)]
[DefaultAllowPositionalInput(false)]
[DefaultAllowRotationalInput(false)]
public class DashEx : Ability
{
  private float m_DashTime;
  private float startDashTime;
  private Vector3 m_DashForce = Vector3.zero;
  private LayerMask m_StopLayer;
  private bool m_Hit;
  private RaycastHit m_RaycastHit;
  private Vector3 m_SlopDir;
  private CharacterUnit m_Character;
  private float m_OldMaxStepHeight;
  private LayerMask m_OldColliderLayerMask;
  private float m_OldExternalForceDamping;
  private bool m_SetRotation;
  private bool m_ContinuedSetRotation;
  private bool m_ignoreLayer;
  private BeUnit m_LookTarget;
  private bool _playStopAnim;
  private int upDataFrame;

  public override void OnBeObjectInit()
  {
    base.OnBeObjectInit();
    this.m_Character = this.m_characterObject.beUnit;
  }

  public void SetupDirectionDash(
    float dashSec,
    Vector3 direction,
    bool setRotation,
    LayerMask stopLayer,
    bool ignoreLayer,
    bool ignoreLocalMove,
    bool continuedSetRotation = false,
    bool playStopAnim = true,
    BeUnit lookTarget = null)
  {
    this.m_DashTime = dashSec / this.m_CharacterLocomotion.TimeScale;
    this.startDashTime = Time.unscaledTime;
    this.upDataFrame = 0;
    this._playStopAnim = playStopAnim;
    if ((double) Time.deltaTime == 0.0)
      return;
    this.m_DashForce = direction / (dashSec * TimeUtility.FramerateDeltaTime / Time.deltaTime);
    this.m_SetRotation = setRotation;
    this.m_ContinuedSetRotation = continuedSetRotation;
    this.m_StopLayer = stopLayer;
    this.m_LookTarget = lookTarget;
    this.m_ignoreLayer = ignoreLayer;
    this.m_CharacterLocomotion.IgnoreLocalMove = ignoreLocalMove;
  }

  public override bool IsConcurrent => true;

  public override bool CanStartAbility()
  {
    if (!base.CanStartAbility())
      return false;
    this.RaycastHitCheckSlop(this.m_DashForce);
    return true;
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.m_AnimatorMonitor.SetDashInCombatOrNot(true);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_Character, "GameEventStartDash", this.m_ignoreLayer);
    this.m_OldColliderLayerMask = this.m_CharacterLocomotion.ColliderLayerMask;
    this.m_OldExternalForceDamping = this.m_CharacterLocomotion.ExternalForceDamping;
    this.m_CharacterLocomotion.GravityAmount = 0.0f;
    this.m_CharacterLocomotion.ColliderLayerMask = this.m_StopLayer;
    this.m_CharacterLocomotion.ExternalForceDamping = 0.0f;
    this.m_CharacterLocomotion.UseGravity = false;
    this.m_characterObject.ClearExternalForceAirDamping();
    if (this.m_ignoreLayer)
      this.m_CharacterLayerManager.RemoveSolidObjectLayers((LayerMask) (1 << LayerManager.Enemy));
    if (this.m_SetRotation)
    {
      if (this.m_LookTarget != null && (Object) this.m_LookTarget.beObject != (Object) null)
        this.m_AnimatorMonitor.SetRotationType(AnimatorMonitor.MonitorRotationType.FixedDir, (this.m_LookTarget.beObject.transform.position - this.m_CharacterLocomotion.transform.position).WithY(0.0f));
      else
        this.m_AnimatorMonitor.SetRotationType(AnimatorMonitor.MonitorRotationType.FixedDir, this.m_DashForce.WithY(0.0f));
    }
    this.m_CharacterLocomotion.AddForce(this.m_DashForce * this.m_CharacterLocomotion.TimeScale, 0, false, false);
  }

  protected override void AbilityStopped(bool force)
  {
    if (this._playStopAnim)
      this.m_characterObject.AnimatorMonitor.SetDashBrake(true);
    base.AbilityStopped(force);
    this.m_DashForce = Vector3.zero;
    this.m_Character.RemoveState(StateFlag.BlockInputMove);
    this.m_CharacterLocomotion.AddForce(-this.m_CharacterLocomotion.ExternalForce, 0, false, false);
    this.m_characterObject.ReSetExternalForceAirDamping();
    this.m_CharacterLocomotion.UseGravity = true;
    this.m_CharacterLocomotion.ColliderLayerMask = this.m_OldColliderLayerMask;
    this.m_CharacterLocomotion.ExternalForceDamping = this.m_OldExternalForceDamping;
    this.m_CharacterLocomotion.IgnoreLocalMove = false;
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    switch (startingAbility)
    {
      case Jump _:
      case StoredInputAbilityBase _:
      case ItemAbility _:
      case SpeedChange _:
        return true;
      default:
        return startingAbility is FocusState;
    }
  }

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    switch (activeAbility)
    {
      case Jump _:
        return true;
      case DashRun _:
        return true;
      default:
        return base.ShouldStopActiveAbility(activeAbility);
    }
  }

  public override void Update()
  {
    if ((double) Time.unscaledTime - (double) this.startDashTime >= (double) this.m_DashTime && this.upDataFrame > 1)
    {
      this.StopAbility();
    }
    else
    {
      ++this.upDataFrame;
      this.RaycastHitCheckSlop(this.m_CharacterLocomotion.ExternalForce);
      if (this.m_Hit && (double) Vector3.Angle(this.m_CharacterLocomotion.Up, this.m_RaycastHit.normal) > (double) this.m_CharacterLocomotion.SlopeLimit)
        this.StopAbility();
      if (!this.m_ContinuedSetRotation)
        return;
      if (this.m_LookTarget != null && (Object) this.m_LookTarget.beObject != (Object) null)
        this.m_AnimatorMonitor.SetRotationType(AnimatorMonitor.MonitorRotationType.FixedDir, (this.m_LookTarget.beObject.transform.position - this.m_CharacterLocomotion.transform.position).WithY(0.0f));
      else
        this.m_AnimatorMonitor.SetRotationType(AnimatorMonitor.MonitorRotationType.FixedDir, this.m_DashForce.WithY(0.0f));
    }
  }

  public override void UpdatePosition() => this.m_CharacterLocomotion.UseGravity = false;

  private void RaycastHitCheckSlop(Vector3 direction)
  {
    this.m_SlopDir = Vector3.zero;
    direction *= 2f;
    this.m_Hit = this.m_CharacterLocomotion.SingleCast(direction, Vector3.zero, (int) this.m_StopLayer, ref this.m_RaycastHit);
    if (!this.m_Hit)
      return;
    if (!LinqExtensions.IsNullOrEmpty<Collider>((IList<Collider>) this.m_CharacterLocomotion.IgnoredColliders))
    {
      foreach (Object ignoredCollider in this.m_CharacterLocomotion.IgnoredColliders)
      {
        if (ignoredCollider == (Object) this.m_RaycastHit.collider)
        {
          this.m_Hit = false;
          return;
        }
      }
    }
    this.m_SlopDir = Quaternion.AngleAxis(90f, Vector3.Cross(this.m_RaycastHit.normal, direction)) * this.m_RaycastHit.normal;
  }
}
