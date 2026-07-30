// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.CapsuleColliderPositioner
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character;

public class CapsuleColliderPositioner : StateBehavior
{
  [Tooltip("Should the positioner rotate the collider to match the targets?")]
  [SerializeField]
  protected bool m_RotateCollider;
  [Tooltip("If Rotate Collider is enabled, should the collider be rotated based on the end caps? If false the collider will be rotated based on the specified bone.")]
  [SerializeField]
  protected bool m_EndCapRotation = true;
  [Tooltip("Specifies the bone that the collider should rotate with if not using End Cap Rotation.")]
  [SerializeField]
  protected Transform m_RotationBone;
  [Tooltip("An offset to apply to the rotation bone.")]
  [SerializeField]
  protected Vector3 m_RotationBoneOffset;
  [Tooltip("Should the positioner adjust the height of the collider?")]
  [SerializeField]
  protected bool m_AdjustHeight = true;
  [Tooltip("A reference to the target that is near the first end cap.")]
  [SerializeField]
  protected Transform m_FirstEndCapTarget;
  [Tooltip("A reference to the target that is near the second end cap.")]
  [SerializeField]
  protected Transform m_SecondEndCapTarget;
  [Tooltip("The padding on top of the second end cap target.")]
  [SerializeField]
  protected float m_SecondEndCapPadding;
  [Tooltip("Specifies the bone that the collider should positioned to if not using Adjust Height.")]
  [SerializeField]
  protected Transform m_PositionBone;
  [Tooltip("The overridden height if the height is not being adjusted. Set to -1 to disable.")]
  [SerializeField]
  protected float m_HeightOverride = -1f;
  [Tooltip("The offset to apply to the collider's center position.")]
  [SerializeField]
  protected Vector3 m_CenterOffset;
  private Transform m_Transform;
  private CapsuleCollider m_CapsuleCollider;
  private UltimateCharacterLocomotion m_CharacterLocomotion;
  private GameObject m_CharacterGameObject;
  private Transform m_CharacterTransform;
  private CharacterLayerManager m_CharacterLayerManager;
  private Collider[] m_OverlapColliders;
  private Vector3 m_FirstEndCapOffset;
  private Vector3 m_SecondEndCapOffset;
  private Vector3 m_FirstEndCapLocalPosition;
  private Quaternion m_PrevLocalRotation;
  private ScheduledEventBase m_ColliderOffsetEvent;

  public bool RotateCollider
  {
    get => this.m_RotateCollider;
    set
    {
      if (this.m_RotateCollider == value)
        return;
      if (value)
      {
        this.m_PrevLocalRotation = this.m_Transform.localRotation;
        this.UpdateRotationHeight();
      }
      else
        this.m_Transform.localRotation = this.m_PrevLocalRotation;
      this.m_RotateCollider = value;
    }
  }

  public bool EndCapRotation
  {
    get => this.m_EndCapRotation;
    set => this.m_EndCapRotation = value;
  }

  [@NonSerialized]
  public Transform RotationBone
  {
    get => this.m_RotationBone;
    set => this.m_RotationBone = value;
  }

  public Vector3 RotationBoneOffset
  {
    get => this.m_RotationBoneOffset;
    set => this.m_RotationBoneOffset = value;
  }

  public bool AdjustHeight
  {
    get => this.m_AdjustHeight;
    set
    {
      if (this.m_AdjustHeight == value)
        return;
      this.m_AdjustHeight = value;
      if (!this.m_AdjustHeight)
        return;
      this.m_Transform.localPosition = Vector3.zero;
      this.UpdateRotationHeight();
    }
  }

  [@NonSerialized]
  public Transform FirstEndCapTarget
  {
    get => this.m_FirstEndCapTarget;
    set => this.m_FirstEndCapTarget = value;
  }

  [@NonSerialized]
  public Transform SecondEndCapTarget
  {
    get => this.m_SecondEndCapTarget;
    set
    {
      this.m_SecondEndCapTarget = value;
      this.Initialize();
    }
  }

  [@NonSerialized]
  public float SecondEndCapPadding
  {
    get => this.m_SecondEndCapPadding;
    set => this.m_SecondEndCapPadding = value;
  }

  [@NonSerialized]
  public Transform PositionBone
  {
    get => this.m_PositionBone;
    set => this.m_PositionBone = value;
  }

  public float HeightOverride
  {
    get => this.m_HeightOverride;
    set => this.m_HeightOverride = value;
  }

  public Vector3 CenterOffset
  {
    get => this.m_CenterOffset;
    set
    {
      if (this.m_ColliderOffsetEvent != null)
      {
        SchedulerBase.Cancel(this.m_ColliderOffsetEvent);
        this.m_ColliderOffsetEvent = (ScheduledEventBase) null;
      }
      this.AdjustCenterOffset(value);
    }
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_Transform = this.transform;
    this.m_CapsuleCollider = this.GetComponent<CapsuleCollider>();
    if (this.m_CapsuleCollider.direction != 1)
    {
      Debug.LogError((object) "Error: The CapsuleColliderPositioner only works with capsule colliders that are in the Y-axis direction.");
      this.enabled = false;
    }
    else
    {
      this.m_CharacterLocomotion = GameObjectExtensions.GetCachedParentComponent<UltimateCharacterLocomotion>(this.gameObject);
      if ((UnityEngine.Object) this.m_CharacterLocomotion == (UnityEngine.Object) null)
        return;
      this.m_CharacterGameObject = this.m_CharacterLocomotion.gameObject;
      this.m_CharacterTransform = this.m_CharacterLocomotion.transform;
      this.m_CharacterLayerManager = GameObjectExtensions.GetCachedParentComponent<CharacterLayerManager>(this.gameObject);
      this.m_OverlapColliders = new Collider[1];
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_CharacterGameObject, "OnAnimatorSnapped", new Action(this.AnimatorSnapped));
      Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_CharacterGameObject, "OnCharacterImmediateTransformChange", new Action<bool>(this.OnImmediateTransformChange));
      Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3, Vector3, GameObject>((object) this.m_CharacterGameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_CharacterGameObject, "OnRespawn", new Action(this.OnRespawn));
      this.Initialize();
    }
  }

  private void AnimatorSnapped()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_CharacterGameObject, "OnAnimatorSnapped", new Action(this.AnimatorSnapped));
    this.Initialize();
  }

  private void Initialize()
  {
    if (!Application.isPlaying || (UnityEngine.Object) this.m_FirstEndCapTarget == (UnityEngine.Object) null && (UnityEngine.Object) this.m_SecondEndCapTarget == (UnityEngine.Object) null)
      return;
    if ((UnityEngine.Object) this.m_SecondEndCapTarget == (UnityEngine.Object) null)
    {
      this.m_SecondEndCapTarget = new GameObject("EndCap").transform;
      this.m_SecondEndCapTarget.SetParentOrigin(this.m_Transform);
      this.m_SecondEndCapTarget.localPosition = this.m_SecondEndCapTarget.localPosition with
      {
        y = this.m_CapsuleCollider.height
      };
      Opsive.Shared.Events.EventHandler.RegisterEvent<float>((object) this.m_CharacterGameObject, "OnHeightChangeAdjustHeight", new Action<float>(this.AdjustCapsuleColliderHeight));
    }
    Vector3 firstEndCap;
    Vector3 secondEndCap;
    MathUtility.CapsuleColliderEndCaps(this.m_CapsuleCollider, this.m_Transform.position, this.m_Transform.rotation, out firstEndCap, out secondEndCap);
    Vector3 vector3 = this.m_FirstEndCapTarget.position - firstEndCap;
    double sqrMagnitude1 = (double) vector3.sqrMagnitude;
    vector3 = this.m_SecondEndCapTarget.position - firstEndCap;
    double sqrMagnitude2 = (double) vector3.sqrMagnitude;
    if (sqrMagnitude1 > sqrMagnitude2)
    {
      Transform firstEndCapTarget = this.m_FirstEndCapTarget;
      this.m_FirstEndCapTarget = this.m_SecondEndCapTarget;
      this.m_SecondEndCapTarget = firstEndCapTarget;
    }
    this.m_Transform.position = this.m_FirstEndCapTarget.position;
    this.m_FirstEndCapLocalPosition = this.m_FirstEndCapTarget.localPosition;
    this.m_FirstEndCapOffset = this.m_Transform.InverseTransformDirection(this.m_FirstEndCapTarget.position - firstEndCap);
    this.m_SecondEndCapOffset = this.m_Transform.InverseTransformDirection(this.m_SecondEndCapTarget.position - secondEndCap) - this.m_CharacterTransform.up * this.m_SecondEndCapPadding;
  }

  private void FixedUpdate() => this.UpdateRotationHeight();

  public void UpdateRotationHeight()
  {
    if ((UnityEngine.Object) this.m_CharacterLocomotion == (UnityEngine.Object) null)
      return;
    this.m_CharacterLocomotion.EnableColliderCollisionLayer(false);
    if (this.m_FirstEndCapTarget.localPosition != this.m_FirstEndCapLocalPosition)
    {
      this.m_Transform.position = this.m_FirstEndCapTarget.position;
      this.m_FirstEndCapLocalPosition = this.m_FirstEndCapTarget.localPosition;
    }
    if (this.m_RotateCollider)
    {
      if (this.m_EndCapRotation)
      {
        Vector3 vector3 = this.m_SecondEndCapTarget.position - this.m_FirstEndCapTarget.position;
        this.m_Transform.rotation = Quaternion.LookRotation(Vector3.Cross(this.m_CharacterTransform.forward, vector3.normalized), vector3.normalized);
      }
      else
        this.m_Transform.rotation = this.m_RotationBone.rotation * Quaternion.Euler(this.m_RotationBoneOffset);
    }
    if (this.m_AdjustHeight)
    {
      Vector3 firstEndCap;
      Vector3 secondEndCap;
      MathUtility.CapsuleColliderEndCaps(this.m_CapsuleCollider, this.m_Transform.position, this.m_Transform.rotation, out firstEndCap, out secondEndCap);
      Vector3 vector3_1 = this.m_Transform.InverseTransformDirection(this.m_FirstEndCapTarget.position - firstEndCap);
      Vector3 vector3_2 = this.m_Transform.InverseTransformDirection(this.m_SecondEndCapTarget.position - secondEndCap);
      Vector3 vector3_3 = this.m_SecondEndCapOffset - this.m_FirstEndCapOffset;
      Vector3 vector3_4 = vector3_1;
      Vector3 vector3_5 = vector3_2 - vector3_4 - vector3_3;
      float num1 = MathUtility.CapsuleColliderHeightMultiplier(this.m_CapsuleCollider);
      float num2 = this.m_CapsuleCollider.height + vector3_5.y / num1;
      if ((double) num2 >= (double) this.m_CapsuleCollider.radius * 2.0 && ((double) vector3_5.y < 0.0 || !this.m_CharacterLocomotion.UsingVerticalCollisionDetection || Physics.OverlapCapsuleNonAlloc(firstEndCap, secondEndCap + this.m_CharacterLocomotion.Up * vector3_5.y, this.m_CapsuleCollider.radius * MathUtility.ColliderRadiusMultiplier((Collider) this.m_CapsuleCollider), this.m_OverlapColliders, (int) this.m_CharacterLayerManager.SolidObjectLayers, QueryTriggerInteraction.Ignore) == 0))
      {
        this.m_CapsuleCollider.height = num2;
        Vector3 center = this.m_CapsuleCollider.center;
        center.y += vector3_5.y / (num1 * 2f);
        this.m_CapsuleCollider.center = center;
      }
    }
    else
    {
      if ((UnityEngine.Object) this.m_PositionBone != (UnityEngine.Object) null)
        this.m_Transform.position = MathUtility.TransformPoint(this.m_PositionBone.position, this.m_Transform.rotation, -this.m_CapsuleCollider.center);
      if ((double) this.m_HeightOverride != -1.0)
      {
        this.m_CapsuleCollider.height = this.m_HeightOverride;
        this.m_CapsuleCollider.center = this.m_CapsuleCollider.center with
        {
          y = this.m_CapsuleCollider.height / 2f + this.m_CenterOffset.y
        };
      }
    }
    this.m_CharacterLocomotion.EnableColliderCollisionLayer(true);
  }

  private void AdjustCapsuleColliderHeight(float amount)
  {
    this.m_SecondEndCapTarget.localPosition = this.m_SecondEndCapTarget.localPosition with
    {
      y = this.m_CapsuleCollider.height + amount
    };
  }

  private void AdjustCenterOffset(Vector3 targetOffset)
  {
    Vector3 vector3 = targetOffset - this.m_CenterOffset;
    this.m_CapsuleCollider.center += vector3;
    this.m_CapsuleCollider.height += vector3.y / 2f;
    if (!this.m_CharacterLocomotion.UsingHorizontalCollisionDetection)
    {
      this.m_CenterOffset = targetOffset;
    }
    else
    {
      bool collisionLayerEnabled = this.m_CharacterLocomotion.CollisionLayerEnabled;
      this.m_CharacterLocomotion.EnableColliderCollisionLayer(false);
      Vector3 firstEndCap;
      Vector3 secondEndCap;
      MathUtility.CapsuleColliderEndCaps(this.m_CapsuleCollider, this.m_Transform.position, this.m_Transform.rotation, out firstEndCap, out secondEndCap);
      if (Physics.OverlapCapsuleNonAlloc(firstEndCap, secondEndCap, this.m_CapsuleCollider.radius * MathUtility.ColliderRadiusMultiplier((Collider) this.m_CapsuleCollider), this.m_OverlapColliders, (int) this.m_CharacterLayerManager.SolidObjectLayers, QueryTriggerInteraction.Ignore) > 0)
      {
        this.m_CapsuleCollider.center -= vector3;
        this.m_CapsuleCollider.height -= vector3.y / 2f;
        this.m_ColliderOffsetEvent = SchedulerBase.Schedule<Vector3>(Time.fixedDeltaTime, new Action<Vector3>(this.AdjustCenterOffset), targetOffset);
      }
      else
        this.m_CenterOffset = targetOffset;
      this.m_CharacterLocomotion.EnableColliderCollisionLayer(collisionLayerEnabled);
    }
  }

  private void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
  {
    this.enabled = false;
  }

  private void OnRespawn() => this.enabled = true;

  private void OnImmediateTransformChange(bool snapAnimator)
  {
    if (!this.enabled)
      return;
    this.UpdateRotationHeight();
  }

  private void OnDestroy()
  {
    SchedulerBase.Cancel(this.m_ColliderOffsetEvent);
    if ((UnityEngine.Object) this.m_CharacterLocomotion == (UnityEngine.Object) null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_CharacterGameObject, "OnAnimatorSnapped", new Action(this.AnimatorSnapped));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<float>((object) this.m_CharacterGameObject, "OnHeightChangeAdjustHeight", new Action<float>(this.AdjustCapsuleColliderHeight));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_CharacterGameObject, "OnCharacterImmediateTransformChange", new Action<bool>(this.OnImmediateTransformChange));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>((object) this.m_CharacterGameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_CharacterGameObject, "OnRespawn", new Action(this.OnRespawn));
  }
}
