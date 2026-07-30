// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Camera.ViewTypes.ViewType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.Utility;
using UnityEngine;
using UnityEngine.Scripting;

#nullable disable
namespace Opsive.UltimateCharacterController.Camera.ViewTypes;

[Preserve]
public abstract class ViewType : StateObject
{
  protected Opsive.UltimateCharacterController.Camera.CameraController m_CameraController;
  protected Transform m_Transform;
  protected GameObject m_GameObject;
  protected GameObject m_Character;
  protected Transform m_CharacterTransform;
  protected UltimateCharacterLocomotion m_CharacterLocomotion;
  protected CharacterLayerManager m_CharacterLayerManager;
  private Vector3 CachePosition;
  private Vector3 curVelocity;
  protected Vector3 m_AnchorPositionOffset;
  protected float m_AnchorPositionSmoothTime = 0.01f;

  public abstract bool FirstPersonPerspective { get; }

  public abstract float Pitch { get; }

  public abstract float Yaw { get; }

  public bool UseCachePosition { get; set; }

  public abstract Quaternion CharacterRotation { get; }

  public abstract float LookDirectionDistance { get; }

  public virtual bool RotatePriority => true;

  public virtual GameObject GameObject => this.m_GameObject;

  public virtual Transform Transform => this.m_Transform;

  public virtual GameObject CameraGameObject => this.m_GameObject;

  public virtual Transform CameraTransform => this.m_Transform;

  public virtual void Initialize(Opsive.UltimateCharacterController.Camera.CameraController cameraController)
  {
    this.Initialize(cameraController.gameObject);
    this.m_CameraController = cameraController;
    this.m_Transform = cameraController.transform;
    this.m_GameObject = cameraController.gameObject;
  }

  public virtual void Awake()
  {
  }

  public virtual void AttachCharacter(GameObject character)
  {
    this.m_Character = character;
    if ((Object) this.m_Character == (Object) null)
    {
      this.m_CharacterTransform = (Transform) null;
      this.m_CharacterLocomotion = (UltimateCharacterLocomotion) null;
      this.m_CharacterLayerManager = (CharacterLayerManager) null;
    }
    else
    {
      this.m_CharacterTransform = character.transform;
      this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(character);
      this.m_CharacterLayerManager = GameObjectExtensions.GetCachedComponent<CharacterLayerManager>(character);
    }
  }

  public virtual void Reset(Quaternion characterRotation)
  {
  }

  public virtual void SetCrossHairs(Transform crosshairs)
  {
  }

  public virtual Quaternion GetCrossHairsDeltaRotation() => Quaternion.identity;

  public virtual Quaternion GetCrossHairDirection(float radius) => Quaternion.identity;

  public virtual void ChangeViewType(
    bool activate,
    float pitch,
    float yaw,
    Quaternion characterRotation)
  {
  }

  public virtual void UpdateFieldOfView(bool immediateUpdate)
  {
  }

  public abstract Quaternion Rotate(
    float horizontalMovement,
    float verticalMovement,
    bool immediateUpdate);

  public abstract Vector3 Move(bool immediateUpdate);

  public virtual Vector3 LookPosition() => this.m_Transform.position;

  public virtual Vector3 LookDirection(bool characterLookDirection) => this.m_Transform.forward;

  public abstract Vector3 LookDirection(
    Vector3 lookPosition,
    bool characterLookDirection,
    int layerMask,
    bool useRecoil);

  public virtual void AddPositionalForce(Vector3 force)
  {
  }

  public virtual void AddRotationalForce(Vector3 force)
  {
  }

  public virtual void AddSecondaryPositionalForce(Vector3 force, float restAccumulation)
  {
  }

  public virtual void AddSecondaryRotationalForce(Vector3 force, float restAccumulation)
  {
  }

  protected Vector3 GetAnchorPosition()
  {
    return (Object) this.m_CameraController == (Object) null || (Object) this.m_Transform == (Object) null || (Object) this.m_CharacterTransform == (Object) null ? Vector3.zero : this._GetAnchorPosition() + ((this.m_CameraController.AnchorOffset.x + this.m_AnchorPositionOffset.x) * this.m_Transform.right + (this.m_CameraController.AnchorOffset.y + this.m_AnchorPositionOffset.y) * this.m_CharacterTransform.up + (this.m_CameraController.AnchorOffset.z + this.m_AnchorPositionOffset.z) * this.m_Transform.forward);
  }

  public float AnchorPositionSmoothTime
  {
    get => this.m_AnchorPositionSmoothTime;
    set => this.m_AnchorPositionSmoothTime = value;
  }

  private Vector3 _GetAnchorPosition()
  {
    if (this.UseCachePosition)
      return this.CachePosition;
    Transform anchor = this.m_CameraController.Anchor;
    this.CachePosition = Vector3.SmoothDamp(this.CachePosition, (bool) (Object) GameObjectExtensions.GetCachedComponent<CharacterLocomotion>(anchor.gameObject) ? anchor.position : anchor.parent.TransformPoint(anchor.localPosition.WithZ(0.0f)), ref this.curVelocity, this.m_AnchorPositionSmoothTime);
    return this.CachePosition;
  }

  protected Vector3 GetAnchorTransformPoint(Vector3 localPosition)
  {
    return MathUtility.TransformPoint(this.m_CameraController.Anchor.position, this.m_CameraController.Anchor.rotation, localPosition);
  }

  public virtual bool CanZoom() => true;

  public virtual void OnDestroy()
  {
  }
}
