// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes.TopDown
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.MovementTypes;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.Utility;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes;

public class TopDown : MovementType
{
  [Tooltip("Should the character move relative to the camera's direction?")]
  [SerializeField]
  protected bool m_RelativeCameraMovement = true;
  [Tooltip("Should the character look in the direction of the movement?")]
  [SerializeField]
  protected bool m_LookInMoveDirection;
  private PlayerInput m_PlayerInput;
  private UnityEngine.Camera m_Camera;
  private Plane m_HitPlane;

  public bool RelativeCameraMovement
  {
    get => this.m_RelativeCameraMovement;
    set => this.m_RelativeCameraMovement = value;
  }

  public bool LookInMoveDirection
  {
    get => this.m_LookInMoveDirection;
    set => this.m_LookInMoveDirection = value;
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
      this.m_Camera = GameObjectExtensions.GetCachedComponent<UnityEngine.Camera>(lookSource.GameObject);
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
      if ((double) characterHorizontalMovement != 0.0 || (double) characterForwardMovement != 0.0)
      {
        Vector3 zero = Vector3.zero;
        zero.Set(characterHorizontalMovement, 0.0f, characterForwardMovement);
        return MathUtility.ClampInnerAngle(MathUtility.InverseTransformQuaternion(this.m_Transform.rotation, Quaternion.LookRotation(this.m_LookSource.Transform.rotation * zero.normalized)).eulerAngles.y);
      }
    }
    else if (this.m_PlayerInput.IsCursorVisible())
    {
      Ray ray = this.m_Camera.ScreenPointToRay((Vector3) this.m_PlayerInput.GetMousePosition());
      Vector3 inPoint = this.m_Transform.position + this.m_CharacterLocomotion.Up * this.m_CharacterLocomotion.Height / 2f;
      this.m_HitPlane.SetNormalAndPosition(this.m_CharacterLocomotion.Up, inPoint);
      float enter;
      if (this.m_HitPlane.Raycast(ray, out enter))
        return MathUtility.ClampInnerAngle(MathUtility.InverseTransformQuaternion(this.m_Transform.rotation, Quaternion.LookRotation((ray.GetPoint(enter) - inPoint).normalized, this.m_CharacterLocomotion.Up)).eulerAngles.y);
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
    if (!this.m_RelativeCameraMovement)
      return inputVector;
    Quaternion rotation = this.m_Transform.rotation;
    if (this.m_LookSource != null)
    {
      Vector3 eulerAngles = MathUtility.InverseTransformQuaternion(this.m_LookSource.Transform.rotation, Quaternion.LookRotation(Vector3.forward, this.m_CharacterLocomotion.Up)).eulerAngles;
      eulerAngles.x = eulerAngles.z = 0.0f;
      rotation *= MathUtility.TransformQuaternion(Quaternion.Euler(eulerAngles), Quaternion.LookRotation(Vector3.forward, this.m_CharacterLocomotion.Up));
    }
    Vector3 vector3 = Vector3.zero;
    vector3.Set(inputVector.x, 0.0f, inputVector.y);
    vector3 = Quaternion.Inverse(rotation) * vector3;
    float num = Mathf.Max(Mathf.Abs(inputVector.x), Mathf.Abs(inputVector.y));
    inputVector.x = vector3.x;
    inputVector.y = vector3.z;
    inputVector = inputVector.normalized * num;
    return inputVector;
  }

  public override bool UseIndependentLook(bool characterLookDirection)
  {
    if (!this.m_LookInMoveDirection)
      base.UseIndependentLook(characterLookDirection);
    return !characterLookDirection || this.m_PlayerInput.IsControllerConnected();
  }
}
