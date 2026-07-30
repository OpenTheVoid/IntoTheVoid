// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.AddOns.Agility.LedgeStrafe
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.AddOns.Agility;

[DefaultAbilityIndex(106)]
[DefaultDetectHorizontalCollisions(Ability.AbilityBoolOverride.False)]
[DefaultUseRootMotionPosition(Ability.AbilityBoolOverride.True)]
[DefaultStopType(Ability.AbilityStopType.ButtonDown)]
[DefaultInputName("Jump")]
[DefaultEquippedSlots(0)]
public class LedgeStrafe : DetectGroundAbilityBase
{
  [Tooltip("The distance to detect a wall before the ability can start.")]
  [SerializeField]
  protected float m_DetectWallDistance = 0.5f;
  [Tooltip("The distance to check to the left and right of the initial wall position to determine if location is a valid starting position.")]
  [SerializeField]
  protected float m_HorizontalStartOffset = 0.2f;
  [Tooltip("The distance that the character should stand away from the wall.")]
  [SerializeField]
  protected float m_WallOffset = 0.15f;
  [Tooltip("The distance away from the wall that the gap exists.")]
  [SerializeField]
  protected float m_GapOffset = 1f;
  [Tooltip("The radius of the cast when determining if a gap exists and the ability is determining if it can start.")]
  [SerializeField]
  protected float m_CanStartGapOffsetCastRadius = 0.4f;
  [Tooltip("The radius of the cast when determining if a gap exists and the ability is active.")]
  [SerializeField]
  protected float m_ActiveGapOffsetCastRadius = 0.1f;
  [Tooltip("The speed that the character should move towards the wall when starting.")]
  [SerializeField]
  protected float m_StartMoveTowardsWallSpeed = 0.05f;
  [Tooltip("The amount of force to apply when the ability stops from input or the jump ability. This will push the character away from the wall.")]
  [SerializeField]
  protected float m_StopForce = 0.1f;
  [Tooltip("The number of frames to apply the force in when the ability stops from input or the jump ability. This will push the character away from the wall.")]
  [SerializeField]
  protected int m_StopForceFrames = 10;
  private ILookSource m_LookSource;
  private bool m_InPosition;
  private bool m_InRotation;
  private RaycastHit m_WallRaycastResult;
  private RaycastHit m_RaycastHit;
  private int m_StopFrame = -1;

  public float DetectWallDistance
  {
    get => this.m_DetectWallDistance;
    set => this.m_DetectWallDistance = value;
  }

  public float HorizontalStartOffset
  {
    get => this.m_HorizontalStartOffset;
    set => this.m_HorizontalStartOffset = value;
  }

  public float WallOffset
  {
    get => this.m_WallOffset;
    set => this.m_WallOffset = value;
  }

  public float GapOffset
  {
    get => this.m_GapOffset;
    set => this.m_GapOffset = value;
  }

  public float CanStartGapOffsetCastRadius
  {
    get => this.m_CanStartGapOffsetCastRadius;
    set => this.m_CanStartGapOffsetCastRadius = value;
  }

  public float ActiveGapOffsetCastRadius
  {
    get => this.m_ActiveGapOffsetCastRadius;
    set => this.m_ActiveGapOffsetCastRadius = value;
  }

  public float StartMoveTowardsWallSpeed
  {
    get => this.m_StartMoveTowardsWallSpeed;
    set => this.m_StartMoveTowardsWallSpeed = value;
  }

  public float StopForce
  {
    get => this.m_StopForce;
    set => this.m_StopForce = value;
  }

  public int StopForceFrames
  {
    get => this.m_StopForceFrames;
    set => this.m_StopForceFrames = value;
  }

  public override bool ImmediateStartItemVerifier => true;

  public override void Awake()
  {
    base.Awake();
    Opsive.Shared.Events.EventHandler.RegisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Ability, bool>((object) this.m_GameObject, "OnCharacterAbilityActive", new Action<Ability, bool>(this.OnAbilityActive));
  }

  private void OnAttachLookSource(ILookSource lookSource) => this.m_LookSource = lookSource;

  public override bool CanStartAbility()
  {
    if (this.m_StopFrame + 2 >= Time.frameCount || this.m_CharacterLocomotion.IsAbilityTypeActive<Jump>() || this.m_CharacterLocomotion.IsAbilityTypeActive<Fall>() || !base.CanStartAbility())
      return false;
    bool flag1 = false;
    for (int index = 0; index < 4; ++index)
    {
      RaycastHit hitInfo;
      if (this.m_CharacterLocomotion.SingleCast(this.m_Transform.rotation * Quaternion.AngleAxis((float) (index * 90), this.m_CharacterLocomotion.Up) * Vector3.forward * this.m_DetectWallDistance, this.m_CharacterLocomotion.Up * this.m_CharacterLocomotion.Height / 4f, this.m_CharacterLayerManager.IgnoreInvisibleCharacterLayers, ref this.m_WallRaycastResult) && (!Physics.Raycast(MathUtility.TransformPoint(this.m_WallRaycastResult.point, Quaternion.LookRotation(this.m_WallRaycastResult.normal, this.m_CharacterLocomotion.Up), new Vector3(0.0f, 0.0f, this.m_WallOffset / 2f)), -this.m_CharacterLocomotion.Up, out hitInfo, float.PositiveInfinity, this.m_CharacterLayerManager.IgnoreInvisibleCharacterLayers, QueryTriggerInteraction.Ignore) || !((UnityEngine.Object) hitInfo.collider != (UnityEngine.Object) this.m_GroundCollider)))
      {
        RaycastHit raycastHit1;
        bool flag2 = this.GroundObjectOffsetExists(-this.m_HorizontalStartOffset, out raycastHit1);
        RaycastHit raycastHit2;
        bool flag3 = this.GroundObjectOffsetExists(this.m_HorizontalStartOffset, out raycastHit2);
        if (flag2 && !flag3)
          this.m_WallRaycastResult = raycastHit1;
        else if (!flag2 & flag3)
          this.m_WallRaycastResult = raycastHit2;
        flag1 = true;
        break;
      }
    }
    return flag1 && this.IsNearLedgeGap();
  }

  private bool GroundObjectOffsetExists(float horizontalOffset, out RaycastHit raycastHit)
  {
    RaycastHit hitInfo;
    return Physics.Raycast(MathUtility.TransformPoint(this.m_WallRaycastResult.point, Quaternion.LookRotation(this.m_WallRaycastResult.normal, this.m_CharacterLocomotion.Up), new Vector3(horizontalOffset, 0.0f, this.m_DetectWallDistance / 2f)), -this.m_WallRaycastResult.normal, out raycastHit, this.m_DetectWallDistance, this.m_CharacterLayerManager.IgnoreInvisibleCharacterLayers, QueryTriggerInteraction.Ignore) && Physics.Raycast(MathUtility.TransformPoint(raycastHit.point, Quaternion.LookRotation(raycastHit.normal, this.m_CharacterLocomotion.Up), new Vector3(0.0f, 0.0f, this.m_WallOffset / 2f)), -this.m_CharacterLocomotion.Up, out hitInfo, float.PositiveInfinity, this.m_CharacterLayerManager.IgnoreInvisibleCharacterLayers, QueryTriggerInteraction.Ignore) && (UnityEngine.Object) hitInfo.collider == (UnityEngine.Object) this.m_GroundCollider;
  }

  private bool IsNearLedgeGap()
  {
    return !Physics.SphereCast(MathUtility.TransformPoint(this.m_WallRaycastResult.point, Quaternion.LookRotation(this.m_WallRaycastResult.normal, this.m_CharacterLocomotion.Up), Vector3.forward * this.m_GapOffset), this.IsActive ? this.m_ActiveGapOffsetCastRadius : this.m_CanStartGapOffsetCastRadius, -this.m_CharacterLocomotion.Up, out RaycastHit _, this.m_CharacterLocomotion.Height, this.m_CharacterLayerManager.IgnoreInvisibleCharacterLayers, QueryTriggerInteraction.Ignore);
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    return startingAbility is Slide || startingAbility is SpeedChange;
  }

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    return activeAbility is Slide || activeAbility is SpeedChange;
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.m_InPosition = this.m_InRotation = false;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterForceIndependentLook", true);
  }

  public override void Update()
  {
    if (!this.m_InPosition || !this.m_InRotation)
      return;
    Vector3 position = this.m_Transform.InverseTransformPoint(this.m_WallRaycastResult.point);
    position.x = position.z = 0.0f;
    if (!Physics.Raycast(this.m_Transform.TransformPoint(position) + this.m_WallRaycastResult.normal * this.m_DetectWallDistance / 2f, -this.m_WallRaycastResult.normal, out this.m_RaycastHit, this.m_DetectWallDistance, 1 << this.m_WallRaycastResult.collider.gameObject.layer, QueryTriggerInteraction.Ignore))
    {
      this.StopAbility();
    }
    else
    {
      if (this.m_RaycastHit.normal != this.m_CharacterLocomotion.Up)
        this.m_WallRaycastResult = this.m_RaycastHit;
      if (!this.IsNearLedgeGap())
        this.StopAbility();
      else
        base.Update();
    }
  }

  public override void UpdateAnimator()
  {
    base.UpdateAnimator();
    Vector2 rawInputVector = this.m_CharacterLocomotion.RawInputVector;
    if (this.m_CharacterLocomotion.FirstPersonPerspective)
    {
      rawInputVector.x *= -1f;
    }
    else
    {
      if ((double) Mathf.Abs(rawInputVector.y) > 0.0)
        rawInputVector.x = rawInputVector.y * ((double) Vector3.Dot(this.m_LookSource.LookDirection(true), this.m_Transform.right) < 0.0 ? 1f : -1f);
      rawInputVector.y = 0.0f;
    }
    this.m_CharacterLocomotion.InputVector = rawInputVector;
  }

  public override void UpdateRotation()
  {
    Vector3 vector3 = this.m_Transform.InverseTransformDirection(Vector3.ProjectOnPlane(this.m_WallRaycastResult.normal, this.m_CharacterLocomotion.Up).normalized) with
    {
      y = 0.0f
    };
    this.m_CharacterLocomotion.DeltaRotation = this.m_CharacterLocomotion.DeltaRotation with
    {
      y = MathUtility.ClampInnerAngle(Quaternion.LookRotation(vector3.normalized, this.m_CharacterLocomotion.Up).eulerAngles.y)
    };
    if (this.m_InRotation || (double) Mathf.Abs(this.m_CharacterLocomotion.DeltaRotation.sqrMagnitude) >= 1.0 / 1000.0)
      return;
    this.m_InRotation = true;
  }

  public override void UpdatePosition()
  {
    if (this.m_InPosition)
      return;
    Vector3 vector3_1 = this.m_Transform.position + this.m_CharacterLocomotion.MoveDirection;
    Quaternion rotation = Quaternion.LookRotation(this.m_WallRaycastResult.normal, this.m_CharacterLocomotion.Up);
    Vector3 vector3_2 = MathUtility.TransformPoint(this.m_Transform.TransformPoint(this.m_Transform.InverseTransformPoint(MathUtility.TransformPoint(this.m_WallRaycastResult.point, rotation, Vector3.forward * this.m_WallOffset)) with
    {
      y = 0.0f
    }), rotation, Vector3.forward * this.m_WallOffset);
    this.m_CharacterLocomotion.MoveDirection = Vector3.MoveTowards(Vector3.zero, vector3_2 - vector3_1, this.m_StartMoveTowardsWallSpeed * this.m_CharacterLocomotion.TimeScale * Time.timeScale);
    if ((double) (vector3_2 - vector3_1).magnitude >= (double) this.m_CharacterLocomotion.ColliderSpacing)
      return;
    this.m_InPosition = true;
  }

  public override void ApplyPosition()
  {
    if (!this.m_InPosition)
      return;
    Vector3 direction = this.m_Transform.InverseTransformDirection(this.m_CharacterLocomotion.MoveDirection);
    Vector3 position = MathUtility.TransformPoint(this.m_WallRaycastResult.point, Quaternion.LookRotation(this.m_WallRaycastResult.normal, this.m_CharacterLocomotion.Up), Vector3.forward * this.m_WallOffset);
    direction.z = MathUtility.InverseTransformPoint(this.m_Transform.position + this.m_CharacterLocomotion.MoveDirection, this.m_Transform.rotation, position).z;
    this.m_CharacterLocomotion.MoveDirection = this.m_Transform.TransformDirection(direction);
  }

  public override bool CanStopAbility() => this.m_InPosition && this.m_InRotation;

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    this.m_StopFrame = Time.frameCount;
    if (this.InputIndex != -1)
      this.m_CharacterLocomotion.AddForce(this.m_WallRaycastResult.normal * this.m_StopForce, this.m_StopForceFrames, false, true);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterForceIndependentLook", false);
  }

  private void OnAbilityActive(Ability ability, bool active)
  {
    if (!active || this.m_StopFrame != Time.frameCount || !(ability is Jump))
      return;
    (ability as Jump).ForceImmediateJump = true;
    this.m_CharacterLocomotion.AddForce(this.m_Transform.forward * this.m_StopForce, this.m_StopForceFrames, false, true);
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Ability, bool>((object) this.m_GameObject, "OnCharacterAbilityActive", new Action<Ability, bool>(this.OnAbilityActive));
  }
}
