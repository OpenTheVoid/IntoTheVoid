// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Slide
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStopType(Ability.AbilityStopType.Automatic)]
public class Slide : Ability
{
  [Tooltip("陡峭度(以度表示)，字符可以在上面滑动Steepness (in degrees) above which the character can slide.")]
  [SerializeField]
  protected float m_MinSlideLimit = 40f;
  [Tooltip("Steepness (in degrees) below which the character can slide.")]
  [SerializeField]
  protected float m_MaxSlideLimit = 89f;
  [Tooltip("Multiplier of the ground's slide value. The slide value is determined by (1 - dynamicFriction) of the ground's physic material.")]
  [SerializeField]
  protected float m_Multiplier = 0.4f;
  [Tooltip("The maximum speed that the character can slide.")]
  [SerializeField]
  protected float m_MaxSlideSpeed = 1f;
  [Tooltip("Optionally specifies the up direction that should override the character's up direction.")]
  [SerializeField]
  protected Vector3 m_OverrideUpDirection;
  private float m_SlideSpeed;

  public float MinSlideLimit
  {
    get => this.m_MinSlideLimit;
    set => this.m_MinSlideLimit = value;
  }

  public float MaxSlideLimit
  {
    get => this.m_MaxSlideLimit;
    set => this.m_MaxSlideLimit = value;
  }

  public float Multiplier
  {
    get => this.m_Multiplier;
    set => this.m_Multiplier = value;
  }

  public float MaxSlideSpeed
  {
    get => this.m_MaxSlideSpeed;
    set => this.m_MaxSlideSpeed = value;
  }

  public Vector3 OverrideUpDirection
  {
    get => this.m_OverrideUpDirection;
    set => this.m_OverrideUpDirection = value;
  }

  public override bool IsConcurrent => true;

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.m_AnimatorMonitor.SetFall(true);
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    this.m_AnimatorMonitor.SetFall(false);
  }

  public override void Awake()
  {
    base.Awake();
    this.m_Multiplier = 0.75f;
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnCharacterGrounded", new Action<bool>(this.OnGrounded));
  }

  public override bool CanStartAbility() => base.CanStartAbility() && this.CanSlide();

  private bool CanSlide()
  {
    if (!this.m_CharacterLocomotion.Grounded)
      return false;
    float num = Vector3.Angle(this.m_CharacterLocomotion.Up, this.m_CharacterLocomotion.GroundRaycastHit.normal);
    if ((double) num < (double) this.m_MinSlideLimit + (double) this.m_CharacterLocomotion.SlopeLimitSpacing || (double) num > (double) this.m_MaxSlideLimit)
      return false;
    if (this.m_CharacterLocomotion.Moving)
    {
      Vector3 vector3 = this.m_Transform.TransformPoint(this.m_Transform.InverseTransformPoint(this.m_CharacterLocomotion.GroundRaycastHit.point) with
      {
        y = 0.0f
      }) - this.m_Transform.position;
      if (this.m_CharacterLocomotion.OverlapCount(vector3.normalized * (vector3.magnitude + this.m_CharacterLocomotion.Radius) + this.m_CharacterLocomotion.PlatformMovement + this.m_CharacterLocomotion.Up * (this.m_CharacterLocomotion.MaxStepHeight - this.m_CharacterLocomotion.ColliderSpacing)) == 0)
        return false;
    }
    return true;
  }

  public override void UpdatePosition()
  {
    base.UpdatePosition();
    Vector3 normal = this.m_CharacterLocomotion.GroundRaycastHit.normal;
    Vector3 planeNormal1 = (double) this.m_OverrideUpDirection.sqrMagnitude > 0.0 ? this.m_OverrideUpDirection : this.m_CharacterLocomotion.Up;
    Vector3 vector = Vector3.Cross(Vector3.Cross(normal, -planeNormal1), normal);
    Vector3 vector3_1 = Vector3.ProjectOnPlane(this.m_CharacterLocomotion.MotorThrottle, planeNormal1);
    Vector3 planeNormal2 = planeNormal1;
    Vector3 vector3_2 = Vector3.ProjectOnPlane(vector, planeNormal2);
    float num = Vector3.Dot(vector3_1.normalized, vector3_2.normalized);
    if ((double) num >= 0.0)
      return;
    UltimateCharacterLocomotion characterLocomotion = this.m_CharacterLocomotion;
    characterLocomotion.MotorThrottle = characterLocomotion.MotorThrottle * (1f + num);
  }

  public override void LateUpdate()
  {
    RaycastHit groundRaycastHit = this.m_CharacterLocomotion.GroundRaycastHit;
    float b = (1f - groundRaycastHit.collider.material.dynamicFriction) * this.m_Multiplier;
    Vector3 to = (double) this.m_OverrideUpDirection.sqrMagnitude > 0.0 ? this.m_OverrideUpDirection : this.m_CharacterLocomotion.Up;
    float num = Vector3.Angle(groundRaycastHit.normal, to);
    if ((double) num < (double) this.m_CharacterLocomotion.SlopeLimit)
      this.m_SlideSpeed = Mathf.Max(this.m_SlideSpeed, b);
    else
      this.m_SlideSpeed += b * (num / this.m_MinSlideLimit);
    this.m_SlideSpeed = Mathf.Min(this.m_SlideSpeed, this.m_MaxSlideSpeed);
    Vector3 vector3 = this.m_CharacterLocomotion.ExternalForce + this.m_CharacterLocomotion.MotorThrottle - this.m_CharacterLocomotion.GravityAmount * this.m_CharacterLocomotion.GravityDirection;
    if ((double) this.m_SlideSpeed <= 0.0 || (double) vector3.y >= 0.10000000149011612)
      return;
    this.AddForce(Vector3.Cross(Vector3.Cross(groundRaycastHit.normal, -to), groundRaycastHit.normal).normalized * this.m_SlideSpeed * this.m_CharacterLocomotion.TimeScale * Time.timeScale * Time.deltaTime, 1, false, true);
  }

  public override void UpdateAnimator() => this.m_AnimatorMonitor.SetFall(true);

  public override bool CanStopAbility() => !this.CanSlide();

  private void OnGrounded(bool grounded)
  {
    if (grounded)
    {
      if (this.CanSlide())
        return;
      this.m_SlideSpeed = 0.0f;
    }
    else
      this.StopAbility();
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnCharacterGrounded", new Action<bool>(this.OnGrounded));
  }
}
