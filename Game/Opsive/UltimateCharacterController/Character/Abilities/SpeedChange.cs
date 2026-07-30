// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.SpeedChange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Utility;
using System;
using TPS.RunTime;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[AllowDuplicateTypes]
[DefaultInputName("Change Speeds")]
[DefaultStartType(Ability.AbilityStartType.ButtonDownContinuous)]
[DefaultStopType(Ability.AbilityStopType.ButtonUp)]
public class SpeedChange : Ability
{
  [Tooltip("当能力激活时，速度倍增器The speed multiplier when the ability is active.")]
  [SerializeField]
  protected float m_SpeedChangeMultiplier = 2f;
  [Tooltip("SpeedChangeMultiplier可以改变InputVector值的最小值The minimum value the SpeedChangeMultiplier can change the InputVector value to.")]
  [SerializeField]
  protected float m_MinSpeedChangeValue = -2f;
  [Tooltip("SpeedChangeMultiplier可以改变InputVector的最大值The maximum value the SpeedChangeMultiplier can change the InputVector to.")]
  [SerializeField]
  protected float m_MaxSpeedChangeValue = 2f;
  [Tooltip("Specifies the value to set the Speed Animator parameter to.")]
  [SerializeField]
  protected float m_SpeedParameter = 1f;
  [Tooltip("Does the ability require movement in order to stay active?")]
  [SerializeField]
  protected bool m_RequireMovement = true;
  [Tooltip("上升速度和夹角得转化比值")]
  [SerializeField]
  protected float m_YMovement = 0.7f;
  private ILookSource m_LookSource;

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

  public override bool IsConcurrent => true;

  public override void Initialize(GameObject gameObject)
  {
    base.Initialize(gameObject);
    this.m_LookSource = this.m_CharacterLocomotion.LookSource;
    Opsive.Shared.Events.EventHandler.RegisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
    this.m_CharacterLayerManager.AddInvisibleLayers((LayerMask) (1 << LayerManager.Enemy | 1 << LayerManager.FollowArea));
  }

  public override bool CanStartAbility()
  {
    if (!base.CanStartAbility())
      return false;
    return !this.m_RequireMovement || this.m_CharacterLocomotion.Moving;
  }

  protected override bool ShouldCheckInput() => false;

  public override void Update()
  {
    base.Update();
    float moveSpd = this.GetMoveSpd();
    this.UpdateMoveSpd(moveSpd);
    this.CalInputVector(moveSpd);
    this.CalRawInputVector(moveSpd);
  }

  private void UpdateMoveSpd(float moveSpd)
  {
    this.m_AnimatorMonitor.MoveSpdMult = moveSpd;
    this.m_AnimatorMonitor.RunSpdMult = moveSpd;
    this.MaxSpeedChangeValue = moveSpd;
    this.MinSpeedChangeValue = -moveSpd;
    this.SpeedChangeMultiplier = moveSpd;
  }

  private void CalRawInputVector(float moveSpd)
  {
    Vector3 rawInputVector = (Vector3) this.m_CharacterLocomotion.RawInputVector;
    if (this.m_characterObject.beUnit.HasState(StateFlag.BlockInputMove))
    {
      this.m_CharacterLocomotion.RawInputVector = Vector2.zero;
    }
    else
    {
      rawInputVector.x = Mathf.Clamp(rawInputVector.x * this.m_SpeedChangeMultiplier, -moveSpd, moveSpd);
      rawInputVector.y = Mathf.Clamp(rawInputVector.y * this.m_SpeedChangeMultiplier, -moveSpd, moveSpd);
      this.m_CharacterLocomotion.RawInputVector = (Vector2) rawInputVector;
    }
  }

  private void CalInputVector(float moveSpd)
  {
    Vector3 inputVector = (Vector3) this.m_CharacterLocomotion.InputVector;
    if (this.m_characterObject.beUnit.HasState(StateFlag.BlockInputMove))
    {
      this.m_CharacterLocomotion.InputVector = Vector2.zero;
    }
    else
    {
      inputVector.x = Mathf.Clamp(inputVector.x * this.m_SpeedChangeMultiplier, -moveSpd, moveSpd);
      inputVector.y = Mathf.Clamp(inputVector.y * this.m_SpeedChangeMultiplier, -moveSpd, moveSpd);
      this.m_CharacterLocomotion.InputVector = (Vector2) inputVector;
    }
  }

  private float GetMoveSpd()
  {
    float attrValue = this.m_characterObject.beUnit.GetAttrValue(AttributeType.MoveSpd, AttributeStateType.Final, false);
    float moveSpd;
    if (LevelManager.InCity)
    {
      moveSpd = this.m_characterObject.beUnit.GetAttrValue(AttributeType.OutsideMoveSpd, AttributeStateType.Final, false);
    }
    else
    {
      if (this.m_AnimatorMonitor.HasFlag(AnimatorMonitor.AnimatorState.IsFocus))
        attrValue *= 1f + this.m_characterObject.beUnit.GetAttrValue(AttributeType.FocusSpdChange, AttributeStateType.Final, false);
      moveSpd = !this.m_AnimatorMonitor.HasFlag(AnimatorMonitor.AnimatorState.InCombat) ? attrValue * (1f + this.m_characterObject.beUnit.GetAttrValue(AttributeType.RunSpdChange, AttributeStateType.Final, false)) : attrValue * (1f + this.m_characterObject.beUnit.GetAttrValue(AttributeType.MoveSpdChange, AttributeStateType.Final, false));
    }
    return moveSpd;
  }

  public override bool CanStopAbility() => base.CanStopAbility();

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, int, bool>("UISetButtonActive", (BeUnit) this.m_characterObject.beUnit, Singleton<SkillManager>.GetInstance().GetSkillIDIndexByIndex(SkillIndex.Skill_A4), true);
  }

  private void OnAttachLookSource(ILookSource lookSource) => this.m_LookSource = lookSource;

  public override void UpdateRotation()
  {
    switch (this.m_AnimatorMonitor.GetRotationType())
    {
      case AnimatorMonitor.MonitorRotationType.Aim:
        this.AimRotation();
        break;
      case AnimatorMonitor.MonitorRotationType.FixedDir:
        this.LookDir();
        this.m_AnimatorMonitor.SetRotationType(AnimatorMonitor.MonitorRotationType.Free);
        break;
      case AnimatorMonitor.MonitorRotationType.ContinueFixedDir:
        this.LookDir();
        break;
      case AnimatorMonitor.MonitorRotationType.Fly:
        this.FlyRotation();
        break;
    }
  }

  private void LookDir()
  {
    Vector3 lookDirection = this.m_AnimatorMonitor.GetLookDirection();
    if (lookDirection == Vector3.zero)
      return;
    this.m_CharacterLocomotion.SetRotation(Quaternion.LookRotation(lookDirection, Vector3.up), false, false);
  }

  public override void UpdatePosition()
  {
    if (this.m_AnimatorMonitor.HasStatus(BlockModify.LockFly))
    {
      this.m_AnimatorMonitor.m_LayerState = AnimatorMonitor.LayerState.Rider;
      this.m_CharacterLocomotion.GravityAmount = 0.0f;
      this.m_CharacterLocomotion.AbilityMotor = MathUtility.InverseTransformDirection(this.m_LookSource.LookDirection(this.m_LookSource.LookPosition(), true, this.m_CharacterLayerManager.IgnoreInvisibleCharacterLayers, false), this.m_Transform.rotation * Quaternion.Euler(this.m_CharacterLocomotion.DeltaRotation)).WithX(0.0f).WithZ(0.0f) * this.m_YMovement * this.m_CharacterLocomotion.RawInputVector.y * 0.1f;
    }
    if (this.m_CharacterLocomotion.Grounded && (double) this.m_CharacterLocomotion.AbilityMotor.y < 0.0)
      this.m_CharacterLocomotion.AbilityMotor = this.m_CharacterLocomotion.AbilityMotor.WithY(0.0f);
    base.UpdatePosition();
  }

  private void AimRotation()
  {
    if ((UnityEngine.Object) this.m_CharacterLocomotion == (UnityEngine.Object) null || (UnityEngine.Object) this.m_CharacterLocomotion.gameObject == (UnityEngine.Object) null || !this.m_CharacterLocomotion.gameObject.activeSelf || this.m_CharacterLocomotion.ActiveMovementType.UseIndependentLook(true))
      return;
    if (this.m_LookSource == null)
    {
      this.m_LookSource = this.m_CharacterLocomotion.LookSource;
    }
    else
    {
      Vector3 direction = this.m_LookSource.LookDirection(this.m_LookSource.LookPosition(), true, this.m_CharacterLayerManager.IgnoreInvisibleCharacterLayers, false);
      Quaternion rotation1 = this.m_Transform.rotation * Quaternion.Euler(this.m_CharacterLocomotion.DeltaRotation);
      Quaternion rotation2 = rotation1;
      Quaternion quaternion = Quaternion.LookRotation(MathUtility.TransformDirection(MathUtility.InverseTransformDirection(direction, rotation2) with
      {
        y = 0.0f
      }, rotation1), rotation1 * Vector3.up);
      this.m_CharacterLocomotion.DeltaRotation = (Quaternion.Inverse(this.m_Transform.rotation) * quaternion).eulerAngles;
      this.m_CharacterLocomotion.SkipSmoothRotationImmediate();
    }
  }

  private void FlyRotation()
  {
    if ((UnityEngine.Object) this.m_CharacterLocomotion == (UnityEngine.Object) null || (UnityEngine.Object) this.m_CharacterLocomotion.gameObject == (UnityEngine.Object) null || !this.m_CharacterLocomotion.gameObject.activeSelf || this.m_CharacterLocomotion.ActiveMovementType.UseIndependentLook(true))
      return;
    if (this.m_LookSource == null)
    {
      this.m_LookSource = this.m_CharacterLocomotion.LookSource;
    }
    else
    {
      Vector3 direction = this.m_LookSource.LookDirection(this.m_LookSource.LookPosition(), true, this.m_CharacterLayerManager.IgnoreInvisibleCharacterLayers, false);
      Quaternion rotation1 = this.m_Transform.rotation * Quaternion.Euler(this.m_CharacterLocomotion.DeltaRotation);
      Quaternion rotation2 = rotation1;
      Quaternion quaternion = Quaternion.LookRotation(MathUtility.TransformDirection(MathUtility.InverseTransformDirection(direction, rotation2) with
      {
        y = 0.0f
      }, rotation1), rotation1 * Vector3.up);
      this.m_CharacterLocomotion.DeltaRotation = (Quaternion.Inverse(this.m_Transform.rotation) * quaternion).eulerAngles;
    }
  }
}
