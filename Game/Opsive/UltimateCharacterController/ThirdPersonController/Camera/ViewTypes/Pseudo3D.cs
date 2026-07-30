// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes.Pseudo3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Camera.ViewTypes;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;

[RecommendedMovementType(typeof (Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes.Pseudo3D))]
[RecommendedMovementType(typeof (FourLegged))]
public class Pseudo3D : ViewType
{
  [Tooltip("The distance that the character should look ahead.")]
  [SerializeField]
  protected float m_LookDirectionDistance = 100f;
  [Tooltip("The forward axis that the camera should adjust towards.")]
  [SerializeField]
  protected Vector3 m_ForwardAxis = -Vector3.forward;
  [Tooltip("The distance to position the camera away from the anchor.")]
  [SerializeField]
  protected float m_ViewDistance = 10f;
  [Tooltip("The camera will readjust the position/rotation if the character moves outside of this vertical dead zone.")]
  [SerializeField]
  protected float m_VerticalDeadZone = 1f;
  [Tooltip("The amount of smoothing to apply to the movement. Can be zero.")]
  [SerializeField]
  protected float m_MoveSmoothing = 0.1f;
  [Tooltip("The amount of smoothing to apply to the rotation. Can be zero.")]
  [SerializeField]
  protected float m_RotationSmoothing = 0.1f;
  [Tooltip("Should the look direction account for depth offsets? This is only used when the mouse is visible.")]
  [SerializeField]
  protected bool m_DepthLookDirection;
  private UnityEngine.Camera m_Camera;
  private PlayerInput m_PlayerInput;
  private Plane m_HitPlane;
  private RaycastHit m_RaycastHit;
  private Vector3 m_LookDirection;
  private Vector3 m_SmoothPositionVelocity;
  private float m_LookDistance;
  private float m_CharacterStartPosition;
  private int m_PathIndex;

  public Vector3 ForwardAxis
  {
    get => this.m_ForwardAxis;
    set => this.m_ForwardAxis = value;
  }

  public float ViewDistance
  {
    get => this.m_ViewDistance;
    set => this.m_ViewDistance = value;
  }

  public float MoveSmoothing
  {
    get => this.m_MoveSmoothing;
    set => this.m_MoveSmoothing = value;
  }

  public float RotationSmoothing
  {
    get => this.m_RotationSmoothing;
    set => this.m_RotationSmoothing = value;
  }

  public bool DepthLookDirection
  {
    get => this.m_DepthLookDirection;
    set => this.m_DepthLookDirection = value;
  }

  public override float Pitch => 0.0f;

  public override float Yaw => 0.0f;

  public override Quaternion CharacterRotation => this.m_CharacterTransform.rotation;

  public override bool FirstPersonPerspective => false;

  public override float LookDirectionDistance => this.m_LookDistance;

  public override void Awake()
  {
    base.Awake();
    this.m_Camera = GameObjectExtensions.GetCachedComponent<UnityEngine.Camera>(this.m_CameraController.gameObject);
    this.m_LookDistance = this.m_LookDirectionDistance;
  }

  public override void AttachCharacter(GameObject character)
  {
    base.AttachCharacter(character);
    if ((Object) this.m_Character == (Object) null)
    {
      this.m_PlayerInput = (PlayerInput) null;
    }
    else
    {
      this.m_PlayerInput = GameObjectExtensions.GetCachedComponent<PlayerInput>(this.m_Character);
      this.m_LookDirection = this.m_CharacterTransform.forward;
    }
  }

  public override void ChangeViewType(
    bool activate,
    float pitch,
    float yaw,
    Quaternion characterRotation)
  {
    if (!activate)
      return;
    this.m_CharacterStartPosition = this.m_CharacterTransform.InverseTransformPoint(Vector3.zero).y;
  }

  public override void Reset(Quaternion characterRotation)
  {
    this.m_SmoothPositionVelocity = Vector3.zero;
  }

  public override Quaternion Rotate(
    float horizontalMovement,
    float verticalMovement,
    bool immediateUpdate)
  {
    Quaternion b = !(this.m_CharacterLocomotion.ActiveMovementType is Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes.Pseudo3D activeMovementType) || !((Object) activeMovementType.Path != (Object) null) ? Quaternion.LookRotation(this.m_ForwardAxis) : Quaternion.LookRotation(Vector3.Cross(activeMovementType.Path.GetTangent(this.GetAnchorPosition(), ref this.m_PathIndex), this.m_CharacterLocomotion.Up)) * Quaternion.LookRotation(this.m_ForwardAxis);
    return !immediateUpdate ? Quaternion.Slerp(this.m_Transform.rotation, b, this.m_RotationSmoothing) : b;
  }

  public override Vector3 Move(bool immediateUpdate)
  {
    float f = this.m_CharacterStartPosition - this.m_CharacterTransform.InverseTransformPoint(Vector3.zero).y;
    float num = (double) Mathf.Abs(f) >= (double) this.m_VerticalDeadZone ? -this.m_VerticalDeadZone * Mathf.Sign(f) : -f;
    Vector3 target = this.GetAnchorPosition() + this.m_CharacterTransform.up * num - this.m_Transform.forward * this.m_ViewDistance;
    return !immediateUpdate ? Vector3.SmoothDamp(this.m_Transform.position, target, ref this.m_SmoothPositionVelocity, this.m_MoveSmoothing) : target;
  }

  public override Vector3 LookPosition() => this.m_CharacterTransform.position;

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
    if (this.m_PlayerInput.IsCursorVisible())
    {
      Ray ray = this.m_Camera.ScreenPointToRay((Vector3) this.m_PlayerInput.GetMousePosition());
      bool flag1 = true;
      bool flag2 = false;
      Vector3 vector3 = Vector3.zero;
      Vector3 lhs = this.m_LookDirection;
      if (this.m_DepthLookDirection && Physics.Raycast(ray, out this.m_RaycastHit, this.m_LookDirectionDistance, layerMask, QueryTriggerInteraction.Ignore))
      {
        lhs = this.m_RaycastHit.point - lookPosition;
        flag1 = false;
        flag2 = true;
      }
      if (flag1)
      {
        this.m_HitPlane.SetNormalAndPosition(this.m_CharacterTransform.TransformDirection(this.m_CharacterTransform.InverseTransformDirection(this.m_Transform.forward) with
        {
          y = 0.0f
        }), lookPosition);
        float enter;
        if (this.m_HitPlane.Raycast(ray, out enter))
        {
          vector3 = ray.GetPoint(enter);
          lhs = vector3 - lookPosition;
          flag2 = true;
        }
      }
      if (flag2 && (characterLookDirection || (double) (this.m_CharacterTransform.position - vector3).sqrMagnitude >= (double) (this.m_CharacterTransform.position - lookPosition).sqrMagnitude * 1.5 && (double) Vector3.Dot(lhs, this.m_CharacterTransform.forward) >= 0.0))
      {
        this.m_LookDistance = lhs.magnitude;
        this.m_LookDirection = lhs.normalized;
      }
    }
    else
    {
      Vector3 zero = Vector3.zero with
      {
        x = this.m_PlayerInput.GetAxis(this.m_PlayerInput.HorizontalLookInputName),
        y = this.m_PlayerInput.GetAxis(this.m_PlayerInput.VerticalLookInputName)
      };
      if ((double) zero.sqrMagnitude > 0.10000000149011612)
        this.m_LookDirection = Quaternion.LookRotation(zero.normalized, this.m_CharacterLocomotion.Up) * Vector3.forward;
    }
    return this.m_LookDirection;
  }
}
