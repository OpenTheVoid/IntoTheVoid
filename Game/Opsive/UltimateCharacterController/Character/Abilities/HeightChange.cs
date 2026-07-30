// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.HeightChange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[AllowDuplicateTypes]
[DefaultInputName("Crouch")]
[DefaultState("Crouch")]
[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultStopType(Ability.AbilityStopType.ButtonToggle)]
[DefaultAbilityIndex(3)]
[DefaultAbilityIntData(1)]
public class HeightChange : Ability
{
  [Tooltip("Is the ability a concurrent ability?")]
  [SerializeField]
  protected bool m_ConcurrentAbility = true;
  [Tooltip("Specifies the value to set the Height Animator parameter value to.")]
  [SerializeField]
  protected int m_Height = 1;
  [Tooltip("The amount to adjust the height of the CapsuleCollider by when active. This is only used if the character does not have an animator.")]
  [SerializeField]
  protected float m_CapsuleColliderHeightAdjustment = -0.4f;
  [Tooltip("Can the SpeedChange ability run while the HeightChange ability is active?")]
  [SerializeField]
  protected bool m_AllowSpeedChange;
  private Vector3[] m_StartColliderCenter;
  private float[] m_CapsuleColliderHeight;
  private Vector3[] m_CapsuleColliderPosition;
  private Quaternion[] m_CapsuleColliderRotation;
  private Collider[] m_OverlapColliders = new Collider[1];

  public bool ConcurrentAbility
  {
    get => this.m_ConcurrentAbility;
    set => this.m_ConcurrentAbility = value;
  }

  public float CapsuleColliderHeightAdjustment
  {
    get => this.m_CapsuleColliderHeightAdjustment;
    set => this.m_CapsuleColliderHeightAdjustment = value;
  }

  public bool AllowSpeedChange
  {
    get => this.m_AllowSpeedChange;
    set => this.m_AllowSpeedChange = value;
  }

  public override bool IsConcurrent => this.m_ConcurrentAbility;

  public int Height
  {
    get => this.m_Height;
    set => this.m_Height = value;
  }

  public override void Awake()
  {
    base.Awake();
    this.m_StartColliderCenter = new Vector3[this.m_CharacterLocomotion.Colliders.Length];
    this.m_CapsuleColliderHeight = new float[this.m_CharacterLocomotion.Colliders.Length];
    this.m_CapsuleColliderPosition = new Vector3[this.m_CharacterLocomotion.Colliders.Length];
    this.m_CapsuleColliderRotation = new Quaternion[this.m_CharacterLocomotion.Colliders.Length];
    int newSize = 0;
    for (int index = 0; index < this.m_CharacterLocomotion.Colliders.Length; ++index)
    {
      if (this.m_CharacterLocomotion.Colliders[index] is CapsuleCollider)
        ++newSize;
    }
    if (newSize == this.m_CapsuleColliderHeight.Length)
      return;
    Array.Resize<float>(ref this.m_CapsuleColliderHeight, newSize);
    Array.Resize<Vector3>(ref this.m_CapsuleColliderPosition, newSize);
    Array.Resize<Quaternion>(ref this.m_CapsuleColliderRotation, newSize);
  }

  public override bool CanStartAbility()
  {
    return base.CanStartAbility() && (UnityEngine.Object) this.m_CharacterLocomotion != (UnityEngine.Object) null && this.m_CharacterLocomotion.Grounded;
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    if (this.m_CharacterLocomotion.ColliderCount > this.m_CapsuleColliderHeight.Length)
    {
      Array.Resize<float>(ref this.m_CapsuleColliderHeight, this.m_CharacterLocomotion.ColliderCount);
      Array.Resize<Vector3>(ref this.m_CapsuleColliderPosition, this.m_CharacterLocomotion.ColliderCount);
      Array.Resize<Quaternion>(ref this.m_CapsuleColliderRotation, this.m_CharacterLocomotion.ColliderCount);
      Array.Resize<Vector3>(ref this.m_StartColliderCenter, this.m_CharacterLocomotion.ColliderCount);
    }
    int index1 = 0;
    for (int index2 = 0; index2 < this.m_CharacterLocomotion.ColliderCount; ++index2)
    {
      if (this.m_CharacterLocomotion.Colliders[index2] is CapsuleCollider)
      {
        CapsuleCollider collider = this.m_CharacterLocomotion.Colliders[index2] as CapsuleCollider;
        this.m_CapsuleColliderHeight[index1] = collider.height;
        this.m_CapsuleColliderPosition[index1] = this.m_Transform.InverseTransformPoint(collider.transform.position);
        this.m_CapsuleColliderRotation[index1] = MathUtility.InverseTransformQuaternion(this.m_Transform.rotation, collider.transform.rotation);
        this.m_StartColliderCenter[index2] = collider.center;
        ++index1;
      }
      else
        this.m_StartColliderCenter[index2] = (this.m_CharacterLocomotion.Colliders[index2] as SphereCollider).center;
    }
    if (this.m_Height != -1)
      this.SetHeightParameter(this.m_Height);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<float>((object) this.m_GameObject, "OnHeightChangeAdjustHeight", this.m_CapsuleColliderHeightAdjustment);
  }

  public override bool CanStopAbility()
  {
    if (!this.m_CharacterLocomotion.UsingHorizontalCollisionDetection || !this.m_CharacterLocomotion.DetectVerticalCollisions)
      return true;
    this.m_CharacterLocomotion.EnableColliderCollisionLayer(false);
    bool flag = false;
    int index1 = 0;
    for (int index2 = 0; index2 < this.m_CharacterLocomotion.ColliderCount; ++index2)
    {
      if (this.m_CharacterLocomotion.Colliders[index2] is CapsuleCollider)
      {
        CapsuleCollider collider = this.m_CharacterLocomotion.Colliders[index2] as CapsuleCollider;
        float num = MathUtility.ColliderRadiusMultiplier((Collider) collider);
        Vector3 firstEndCap;
        Vector3 secondEndCap;
        MathUtility.CapsuleColliderEndCaps(this.m_CapsuleColliderHeight[index1] * MathUtility.CapsuleColliderHeightMultiplier(collider), (collider.radius - this.m_CharacterLocomotion.ColliderSpacing) * num, Vector3.Scale(this.m_StartColliderCenter[index2], collider.transform.lossyScale), MathUtility.CapsuleColliderDirection(collider), this.m_Transform.TransformPoint(this.m_CapsuleColliderPosition[index1]), MathUtility.TransformQuaternion(this.m_Transform.rotation, this.m_CapsuleColliderRotation[index1]), out firstEndCap, out secondEndCap);
        if (Physics.OverlapCapsuleNonAlloc(firstEndCap, secondEndCap, (collider.radius - this.m_CharacterLocomotion.ColliderSpacing) * num, this.m_OverlapColliders, (int) this.m_CharacterLayerManager.SolidObjectLayers, QueryTriggerInteraction.Ignore) > 0)
        {
          flag = true;
          break;
        }
        ++index1;
      }
      else
      {
        SphereCollider collider = this.m_CharacterLocomotion.Colliders[index2] as SphereCollider;
        if (Physics.OverlapSphereNonAlloc(collider.transform.TransformPoint(collider.center), (collider.radius - this.m_CharacterLocomotion.ColliderSpacing) * MathUtility.ColliderRadiusMultiplier((Collider) collider), this.m_OverlapColliders, (int) this.m_CharacterLayerManager.SolidObjectLayers, QueryTriggerInteraction.Ignore) > 0)
        {
          flag = true;
          break;
        }
      }
    }
    this.m_CharacterLocomotion.EnableColliderCollisionLayer(true);
    return !flag && base.CanStopAbility();
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    return startingAbility is StoredInputAbilityBase;
  }

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    return !this.m_AllowSpeedChange && activeAbility is SpeedChange;
  }

  protected override void AbilityStopped(bool force) => this.AbilityStopped(force, true);

  protected void AbilityStopped(bool force, bool resetCapsuleColliderHeight)
  {
    base.AbilityStopped(force);
    if (this.m_Height != -1)
      this.SetHeightParameter(0);
    if (!resetCapsuleColliderHeight)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<float>((object) this.m_GameObject, "OnHeightChangeAdjustHeight", -this.m_CapsuleColliderHeightAdjustment);
  }
}
