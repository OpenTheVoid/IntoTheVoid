// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes.TopDown
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Camera.ViewTypes;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes;
using Opsive.UltimateCharacterController.Utility;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;

[RecommendedMovementType(typeof (Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes.TopDown))]
[RecommendedMovementType(typeof (FourLegged))]
public class TopDown : ViewType
{
  [Tooltip("The distance that the character should look ahead.")]
  [SerializeField]
  protected float m_LookDirectionDistance = 100f;
  [Tooltip("The forward axis that the camera should adjust towards.")]
  [SerializeField]
  protected Vector3 m_ForwardAxis = -Vector3.forward;
  [Tooltip("The up axis that the camera should adjust towards.")]
  [SerializeField]
  protected Vector3 m_UpAxis = Vector3.up;
  [Tooltip("The speed at which the camera rotates to face the character.")]
  [SerializeField]
  protected float m_RotationSpeed = 1.5f;
  [Tooltip("The minimum pitch angle (in degrees).")]
  [SerializeField]
  protected float m_MinPitchLimit = 70f;
  [Tooltip("The maximum pitch angle (in degrees).")]
  [SerializeField]
  protected float m_MaxPitchLimit = 89f;
  [Tooltip("The radius of the camera's collision sphere to prevent it from clipping with other objects.")]
  [SerializeField]
  protected float m_CollisionRadius = 0.05f;
  [Tooltip("The distance to position the camera away from the anchor.")]
  [SerializeField]
  protected float m_ViewDistance = 10f;
  [Tooltip("The number of degrees to adjust if the anchor is obstructed by an object.")]
  [SerializeField]
  protected float m_ViewStep = 2f;
  [Tooltip("The amount of smoothing to apply to the movement. Can be zero.")]
  [SerializeField]
  protected float m_MoveSmoothing = 0.1f;
  [Tooltip("Should the look direction account for vertical offsets? This is only used when the mouse is visible.")]
  [SerializeField]
  protected bool m_VerticalLookDirection;
  private Ray m_Ray;
  private UnityEngine.Camera m_Camera;
  private PlayerInput m_PlayerInput;
  private Plane m_HitPlane;
  private RaycastHit m_RaycastHit;
  private ObjectFader m_ObjectFader;
  private Vector3 m_LookDirection;
  private Vector3 m_SmoothPositionVelocity;
  private float m_LookDistance;

  public Vector3 UpAxis
  {
    get => this.m_UpAxis;
    set => this.m_UpAxis = value;
  }

  public float RotationSpeed
  {
    get => this.m_RotationSpeed;
    set => this.m_RotationSpeed = value;
  }

  public float MinPitchLimit
  {
    get => this.m_MinPitchLimit;
    set => this.m_MinPitchLimit = value;
  }

  public float MaxPitchLimit
  {
    get => this.m_MaxPitchLimit;
    set => this.m_MaxPitchLimit = value;
  }

  public float CollisionRadius
  {
    get => this.m_CollisionRadius;
    set => this.m_CollisionRadius = value;
  }

  public float ViewDistance
  {
    get => this.m_ViewDistance;
    set => this.m_ViewDistance = value;
  }

  public float ViewStep
  {
    get => this.m_ViewStep;
    set => this.m_ViewStep = value;
  }

  public float MoveSmoothing
  {
    get => this.m_MoveSmoothing;
    set => this.m_MoveSmoothing = value;
  }

  public bool VerticalLookDirection
  {
    get => this.m_VerticalLookDirection;
    set => this.m_VerticalLookDirection = value;
  }

  public override float Pitch => 0.0f;

  public override float Yaw => 0.0f;

  public override Quaternion CharacterRotation => this.m_CharacterTransform.rotation;

  public override bool FirstPersonPerspective => false;

  public override float LookDirectionDistance => this.m_LookDistance;

  public override bool RotatePriority => false;

  public override void Awake()
  {
    base.Awake();
    this.m_Camera = GameObjectExtensions.GetCachedComponent<UnityEngine.Camera>(this.m_CameraController.gameObject);
    this.m_ObjectFader = this.m_CameraController.gameObject.GetComponent<ObjectFader>();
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
    this.m_Ray.direction = this.GetAnchorPosition() - this.m_Transform.position;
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
    Quaternion b = Quaternion.LookRotation(-this.m_Ray.direction, this.m_CharacterLocomotion.AlignToGravity ? this.m_CharacterLocomotion.Up : this.m_UpAxis);
    return !immediateUpdate ? Quaternion.Slerp(this.m_Transform.rotation, b, this.m_RotationSpeed * this.m_CharacterLocomotion.TimeScale * Time.timeScale * Time.deltaTime) : b;
  }

  public override Vector3 Move(bool immediateUpdate)
  {
    this.m_Ray.origin = this.GetAnchorPosition();
    Quaternion worldRotation = Quaternion.LookRotation(-this.m_ForwardAxis, this.m_UpAxis);
    Vector3 vector3_1 = this.m_CharacterLocomotion.AlignToGravity ? this.m_CharacterLocomotion.Up : this.m_UpAxis;
    this.m_Ray.direction = MathUtility.TransformQuaternion(worldRotation, Quaternion.Euler(90f - this.m_MinPitchLimit, 0.0f, 0.0f)) * vector3_1;
    string[] strArray = new string[5];
    Vector3 vector3_2 = worldRotation.eulerAngles;
    strArray[0] = vector3_2.ToString();
    strArray[1] = " ";
    vector3_2 = this.m_Ray.direction;
    strArray[2] = vector3_2.ToString();
    strArray[3] = " ";
    vector3_2 = this.m_CharacterLocomotion.Up;
    strArray[4] = vector3_2.ToString();
    Debug.Log((object) string.Concat(strArray));
    this.m_CharacterLocomotion.EnableColliderCollisionLayer(false);
    float num = 0.0f;
    while (Physics.SphereCast(this.m_Ray, this.m_CollisionRadius, out this.m_RaycastHit, this.m_ViewDistance, this.m_CharacterLayerManager.IgnoreInvisibleCharacterWaterLayers, QueryTriggerInteraction.Ignore))
    {
      if ((Object) this.m_ObjectFader != (Object) null)
      {
        bool flag = true;
        foreach (Renderer cachedComponent in GameObjectExtensions.GetCachedComponents<Renderer>(this.m_RaycastHit.collider.gameObject))
        {
          foreach (Material material in cachedComponent.materials)
          {
            if (!this.m_ObjectFader.CanMaterialFade(material))
            {
              flag = false;
              break;
            }
          }
          if (!flag)
            break;
        }
        if (flag)
          break;
      }
      if ((double) this.m_MinPitchLimit + (double) num >= (double) this.m_MaxPitchLimit)
      {
        this.m_Ray.direction = MathUtility.TransformQuaternion(worldRotation, Quaternion.Euler(90f - this.m_MaxPitchLimit, 0.0f, 0.0f)) * vector3_1;
        break;
      }
      num += this.m_ViewStep;
      this.m_Ray.direction = MathUtility.TransformQuaternion(worldRotation, Quaternion.Euler(90f - this.m_MinPitchLimit - num, 0.0f, 0.0f)) * vector3_1;
    }
    this.m_CharacterLocomotion.EnableColliderCollisionLayer(true);
    Vector3 target = this.m_Ray.origin + this.m_Ray.direction * this.m_ViewDistance;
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
      if (this.m_VerticalLookDirection && Physics.Raycast(ray, out this.m_RaycastHit, this.m_LookDirectionDistance, layerMask, QueryTriggerInteraction.Ignore))
      {
        lhs = this.m_RaycastHit.point - lookPosition;
        vector3 = this.m_RaycastHit.point;
        flag1 = false;
        flag2 = true;
      }
      if (flag1)
      {
        this.m_HitPlane.SetNormalAndPosition(this.m_CharacterTransform.up, lookPosition);
        float enter;
        if (this.m_HitPlane.Raycast(ray, out enter))
        {
          vector3 = ray.GetPoint(enter);
          lhs = (vector3 - lookPosition).normalized;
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
        z = this.m_PlayerInput.GetAxis(this.m_PlayerInput.VerticalLookInputName)
      };
      if ((double) zero.sqrMagnitude > 0.10000000149011612)
        this.m_LookDirection = Quaternion.LookRotation(zero.normalized, this.m_CharacterLocomotion.Up) * Vector3.forward;
    }
    return this.m_LookDirection;
  }
}
