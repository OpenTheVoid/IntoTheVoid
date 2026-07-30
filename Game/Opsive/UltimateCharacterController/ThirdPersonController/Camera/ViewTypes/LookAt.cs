// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes.LookAt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Camera;
using Opsive.UltimateCharacterController.Camera.ViewTypes;
using Opsive.UltimateCharacterController.Motion;
using Opsive.UltimateCharacterController.Utility;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;

public class LookAt : ViewType
{
  [Tooltip("The object to look at. If null then the character's transform will be used.")]
  [SerializeField]
  protected Transform m_Target;
  [Tooltip("The offset relative to the target.")]
  [SerializeField]
  protected Vector3 m_Offset = new Vector3(0.0f, 3f, -2f);
  [Tooltip("The minimum distance away from the target that the camera should move towards.")]
  [SerializeField]
  protected float m_MinLookDistance = 1f;
  [Tooltip("The maximum distance away from the target that the camera should move towards.")]
  [SerializeField]
  protected float m_MaxLookDistance = 5f;
  [Tooltip("The speed at which the camera should move.")]
  [SerializeField]
  protected float m_MoveSpeed = 10f;
  [Tooltip("The radius of the camera's collision sphere to prevent it from clipping with other objects.")]
  [SerializeField]
  protected float m_CollisionRadius = 0.05f;
  [Tooltip("The speed at which the view type should rotate towards the target rotation.")]
  [Range(0.0f, 1f)]
  [SerializeField]
  protected float m_RotationalLerpSpeed = 0.9f;
  [Tooltip("The spring used for applying a rotation to the camera.")]
  [SerializeField]
  protected Spring m_RotationSpring = new Spring();
  private Vector3 m_PrevRotationSpringValue;
  private Vector3 m_PrevRotationSpringVelocity;
  private RaycastHit m_RaycastHit;

  public Transform Target
  {
    get => this.m_Target;
    set => this.m_Target = value;
  }

  public Vector3 Offset
  {
    get => this.m_Offset;
    set => this.m_Offset = value;
  }

  public float MinLookDistance
  {
    get => this.m_MinLookDistance;
    set => this.m_MinLookDistance = value;
  }

  public float MaxLookDistance
  {
    get => this.m_MaxLookDistance;
    set => this.m_MaxLookDistance = value;
  }

  public float MoveSpeed
  {
    get => this.m_MoveSpeed;
    set => this.m_MoveSpeed = value;
  }

  public float CollisionRadius
  {
    get => this.m_CollisionRadius;
    set => this.m_CollisionRadius = value;
  }

  public float RotationalLerpSpeed
  {
    get => this.m_RotationalLerpSpeed;
    set => this.m_RotationalLerpSpeed = value;
  }

  public Spring RotationSpring
  {
    get => this.m_RotationSpring;
    set
    {
      this.m_RotationSpring = value;
      if (this.m_RotationSpring == null)
        return;
      this.m_RotationSpring.Initialize(true, true);
    }
  }

  public override Quaternion CharacterRotation => this.m_CharacterTransform.rotation;

  public override bool FirstPersonPerspective
  {
    get
    {
      return (Object) this.m_CharacterLocomotion != (Object) null && this.m_CharacterLocomotion.FirstPersonPerspective;
    }
  }

  public override float LookDirectionDistance => this.m_Offset.magnitude;

  public override float Pitch => 0.0f;

  public override float Yaw => 0.0f;

  public override void Initialize(Opsive.UltimateCharacterController.Camera.CameraController cameraController)
  {
    base.Initialize(cameraController);
    this.m_RotationSpring.Initialize(true, true);
  }

  public override void AttachCharacter(GameObject character)
  {
    base.AttachCharacter(character);
    if (!((Object) this.m_Target == (Object) null))
      return;
    this.m_Target = this.m_CharacterTransform;
  }

  public override Quaternion Rotate(
    float horizontalMovement,
    float verticalMovement,
    bool immediateUpdate)
  {
    Quaternion quaternion = Quaternion.LookRotation((this.m_Target.position - this.m_Transform.position).normalized, -this.m_CharacterLocomotion.GravityDirection);
    if (!immediateUpdate)
      quaternion = Quaternion.Slerp(this.m_Transform.rotation, quaternion, this.m_RotationalLerpSpeed);
    return MathUtility.TransformQuaternion(this.m_CameraController.Anchor.rotation, Quaternion.Euler(MathUtility.InverseTransformQuaternion(this.m_CameraController.Anchor.rotation, quaternion).eulerAngles + this.m_RotationSpring.Value));
  }

  public override Vector3 Move(bool immediateUpdate)
  {
    Vector3 target = MathUtility.TransformPoint(this.m_Target.position, this.m_CharacterTransform.rotation, this.m_Offset);
    float magnitude = (this.m_Target.position - this.m_Transform.position).magnitude;
    Vector3 vector3_1 = (double) magnitude <= (double) this.m_MaxLookDistance ? ((double) magnitude >= (double) this.m_MinLookDistance ? this.m_Transform.position : Vector3.MoveTowards(this.m_Transform.position, target - (this.m_Target.position - this.m_Transform.position) * (this.m_MaxLookDistance - magnitude), immediateUpdate ? this.m_MaxLookDistance - magnitude : Time.deltaTime * this.m_MoveSpeed)) : Vector3.MoveTowards(this.m_Transform.position, target, immediateUpdate ? magnitude - this.m_MaxLookDistance * 0.8f : Time.deltaTime * this.m_MoveSpeed);
    bool collisionLayerEnabled = this.m_CharacterLocomotion.CollisionLayerEnabled;
    this.m_CharacterLocomotion.EnableColliderCollisionLayer(false);
    Vector3 vector3_2 = vector3_1 - this.m_Target.position;
    if (Physics.SphereCast(this.m_Target.position, this.m_CollisionRadius, vector3_2.normalized, out this.m_RaycastHit, Mathf.Max(vector3_2.magnitude - this.m_MinLookDistance, 0.01f), this.m_CharacterLayerManager.IgnoreInvisibleCharacterWaterLayers, QueryTriggerInteraction.Ignore))
      vector3_1 = this.m_RaycastHit.point + this.m_RaycastHit.normal * this.m_CollisionRadius;
    this.m_CharacterLocomotion.EnableColliderCollisionLayer(collisionLayerEnabled);
    return vector3_1;
  }

  public override Vector3 LookDirection(bool characterLookDirection)
  {
    return this.m_CharacterTransform.forward;
  }

  public override Vector3 LookDirection(
    Vector3 lookPosition,
    bool characterLookDirection,
    int layerMask,
    bool useRecoil)
  {
    return this.m_CharacterTransform.forward;
  }

  public override void AddRotationalForce(Vector3 force) => this.m_RotationSpring.AddForce(force);

  public override void StateWillChange()
  {
    this.m_PrevRotationSpringValue = this.m_RotationSpring.Value;
    this.m_PrevRotationSpringVelocity = this.m_RotationSpring.Velocity;
  }

  public override void StateChange()
  {
    this.m_RotationSpring.Value = this.m_PrevRotationSpringValue;
    this.m_RotationSpring.Velocity = this.m_PrevRotationSpringVelocity;
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    this.m_RotationSpring.Destroy();
  }
}
