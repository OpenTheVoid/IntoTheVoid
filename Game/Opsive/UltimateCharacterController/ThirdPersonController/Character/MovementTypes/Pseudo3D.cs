// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes.Pseudo3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.MovementTypes;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.Motion;
using Opsive.UltimateCharacterController.Utility;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes;

public class Pseudo3D : MovementType
{
  [Tooltip("Can the character move along the depth axis (the z axis relative to the camera)?")]
  [SerializeField]
  protected bool m_AllowDepthMovement;
  [Tooltip("Should the character look in the direction of the movement?")]
  [SerializeField]
  protected bool m_LookInMoveDirection;
  [Tooltip("A small buffer used to prevent the character from quickly switching directions when the mouse is near the character's origin.")]
  [SerializeField]
  protected float m_LookRotateBuffer = 0.2f;
  [Tooltip("The path that the character should orient towards. If null then the character will be oriented towards the look source direction.")]
  [SerializeField]
  protected Path m_Path;
  private PlayerInput m_PlayerInput;
  private UnityEngine.Camera m_Camera;
  private Plane m_HitPlane;
  private int m_PathIndex;
  private bool m_InitialOrientation = true;

  public bool AllowDepthMovement
  {
    get => this.m_AllowDepthMovement;
    set => this.m_AllowDepthMovement = value;
  }

  public bool LookInMoveDirection
  {
    get => this.m_LookInMoveDirection;
    set => this.m_LookInMoveDirection = value;
  }

  public float LookRotateBuffer
  {
    get => this.m_LookRotateBuffer;
    set => this.m_LookRotateBuffer = value;
  }

  public Path Path
  {
    get => this.m_Path;
    set => this.m_Path = value;
  }

  public override bool FirstPersonPerspective => false;

  public override void Initialize(UltimateCharacterLocomotion characterLocomotion)
  {
    base.Initialize(characterLocomotion);
    this.m_PlayerInput = GameObjectExtensions.GetCachedComponent<PlayerInput>(characterLocomotion.gameObject);
  }

  protected override void OnAttachLookSource(ILookSource lookSource)
  {
    base.OnAttachLookSource(lookSource);
    if (lookSource != null)
    {
      this.m_Camera             = GameObjectExtensions.GetCachedComponent<UnityEngine.Camera>(lookSource.GameObject);
      this.m_InitialOrientation = false;
    }
    else
      this.m_Camera = (UnityEngine.Camera) null;
  }

  public override float GetDeltaYawRotation(
    float characterHorizontalMovement,
    float characterForwardMovement,
    float cameraHorizontalMovement,
    float cameraVerticalMovement)
  {
    if (this.m_LookInMoveDirection)
    {
      if ((double) characterHorizontalMovement != 0.0 || (this.m_AllowDepthMovement ? (double) characterForwardMovement : 0.0) != 0.0)
      {
        Vector3 zero = Vector3.zero;
        zero.Set(characterHorizontalMovement, 0.0f, this.m_AllowDepthMovement ? characterForwardMovement : 0.0f);
        return MathUtility.ClampInnerAngle(MathUtility.InverseTransformQuaternion(this.m_Transform.rotation, !((Object) this.m_Path != (Object) null) ? Quaternion.LookRotation(this.m_LookSource.Transform.rotation * zero.normalized) : Quaternion.LookRotation(Quaternion.LookRotation(Vector3.Cross(this.m_Path.GetTangent(this.m_Transform.position, ref this.m_PathIndex), this.m_CharacterLocomotion.Up)) * zero.normalized)).eulerAngles.y);
      }
    }
    else if (this.m_PlayerInput.IsCursorVisible())
    {
      Vector3 inPoint = this.m_Transform.position + this.m_CharacterLocomotion.Up * this.m_CharacterLocomotion.Height / 2f;
      this.m_HitPlane.SetNormalAndPosition(this.m_Transform.TransformDirection(this.m_Transform.InverseTransformDirection(!((Object) this.m_Path != (Object) null) ? this.m_LookSource.Transform.forward : Vector3.Cross(this.m_Path.GetTangent(this.m_Transform.position, ref this.m_PathIndex), this.m_CharacterLocomotion.Up)) with
      {
        y = 0.0f
      }), inPoint);
      Ray ray = this.m_Camera.ScreenPointToRay((Vector3) this.m_PlayerInput.GetMousePosition());
      float enter;
      if (this.m_HitPlane.Raycast(ray, out enter))
      {
        Vector3 position = this.m_Transform.InverseTransformPoint(ray.GetPoint(enter)) with
        {
          y = 0.0f
        };
        if ((double) position.magnitude > (double) this.m_LookRotateBuffer * (double) Mathf.Max(1f, this.m_CharacterLocomotion.LocomotionVelocity.magnitude) || this.m_InitialOrientation)
        {
          position.y = this.m_CharacterLocomotion.Height / 2f;
          return MathUtility.ClampInnerAngle(MathUtility.InverseTransformQuaternion(this.m_Transform.rotation, Quaternion.LookRotation((this.m_Transform.TransformPoint(position) - inPoint).normalized, this.m_CharacterLocomotion.Up)).eulerAngles.y);
        }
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
        return MathUtility.ClampInnerAngle(MathUtility.InverseTransformQuaternion(this.m_Transform.rotation, Quaternion.LookRotation(zero.normalized, this.m_CharacterLocomotion.Up)).eulerAngles.y);
    }
    return 0.0f;
  }

  public override Vector2 GetInputVector(Vector2 inputVector, AnimatorMonitor monitor)
  {
    Quaternion rotation = this.m_Transform.rotation;
    if (this.m_LookSource != null)
    {
      Vector3 eulerAngles = MathUtility.InverseTransformQuaternion(this.m_LookSource.Transform.rotation, Quaternion.LookRotation(Vector3.forward, this.m_CharacterLocomotion.Up)).eulerAngles;
      eulerAngles.x = eulerAngles.z = 0.0f;
      rotation *= MathUtility.TransformQuaternion(Quaternion.Euler(eulerAngles), Quaternion.LookRotation(Vector3.forward, this.m_CharacterLocomotion.Up));
    }
    Vector3 zero = Vector3.zero;
    zero.Set(inputVector.x, 0.0f, this.m_AllowDepthMovement ? inputVector.y : 0.0f);
    Vector3 vector3 = Quaternion.Inverse(rotation) * zero;
    float num = Mathf.Max(Mathf.Abs(inputVector.x), Mathf.Abs(inputVector.y));
    inputVector.x = vector3.x;
    inputVector.y = vector3.z;
    inputVector = inputVector.normalized * num;
    return inputVector;
  }

  public override bool UseIndependentLook(bool characterLookDirection)
  {
    return base.UseIndependentLook(characterLookDirection) || !characterLookDirection || this.m_PlayerInput.IsControllerConnected();
  }
}
