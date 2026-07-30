// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes.RPG
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Camera.ViewTypes;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;

[RecommendedMovementType(typeof (Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes.RPG))]
[RecommendedMovementType(typeof (FourLegged))]
public class RPG : ThirdPerson
{
  [Tooltip("The dapming of the yaw angle when it snaps back to behind the character as the character moves.")]
  [SerializeField]
  protected float m_YawSnapDamping = 0.1f;
  [Tooltip("Can the camera move freely with the press of the button specified by the free movement input name? ")]
  [SerializeField]
  protected bool m_AllowFreeMovement;
  [Tooltip("The name of the camera free movement input mapping.")]
  [SerializeField]
  protected string m_CameraFreeMovementInputName = "Fire1";
  private ActiveInputEvent m_StartFreeMovementInputEvent;
  private ActiveInputEvent m_StopFreeMovementInputEvent;
  private bool m_FreeMovement;
  private float m_YawOffset;
  private float m_YawSnapVelocity;
  private bool m_CharacterRotate;
  private bool m_RotateWithCharacter;

  public float YawSnapDamping
  {
    get => this.m_YawSnapDamping;
    set => this.m_YawSnapDamping = value;
  }

  public bool AllowFreeMovement
  {
    get => this.m_AllowFreeMovement;
    set => this.m_AllowFreeMovement = value;
  }

  public string CameraFreeMovementInputName
  {
    get => this.m_CameraFreeMovementInputName;
    set => this.m_CameraFreeMovementInputName = value;
  }

  public override void AttachCharacter(GameObject character)
  {
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Ability, bool>((object) this.m_Character, "OnCharacterAbilityActive", new Action<Ability, bool>(this.OnAbilityActive));
    base.AttachCharacter(character);
    if (!((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null))
      return;
    this.m_RotateWithCharacter = false;
    Opsive.Shared.Events.EventHandler.RegisterEvent<Ability, bool>((object) this.m_Character, "OnCharacterAbilityActive", new Action<Ability, bool>(this.OnAbilityActive));
  }

  public override void ChangeViewType(
    bool activate,
    float pitch,
    float yaw,
    Quaternion characterRotation)
  {
    base.ChangeViewType(activate, pitch, yaw, characterRotation);
    if (activate)
    {
      if ((UnityEngine.Object) this.m_Handler != (UnityEngine.Object) null)
      {
        this.m_StartFreeMovementInputEvent = GenericObjectPool.Get<ActiveInputEvent>();
        this.m_StartFreeMovementInputEvent.Initialize(ActiveInputEvent.Type.ButtonDown, this.m_CameraFreeMovementInputName, "OnRPGViewTypeStartFreeMovement");
        this.m_StopFreeMovementInputEvent = GenericObjectPool.Get<ActiveInputEvent>();
        this.m_StopFreeMovementInputEvent.Initialize(ActiveInputEvent.Type.ButtonUp, this.m_CameraFreeMovementInputName, "OnRPGViewTypeStopFreeMovement");
        this.m_Handler.RegisterInputEvent(this.m_StartFreeMovementInputEvent);
      }
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnRPGViewTypeStartFreeMovement", new Action(this.OnStartFreeMovement));
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnRPGViewTypeStopFreeMovement", new Action(this.OnStopFreeMovement));
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Character, "OnRPGMovementTypeStartRotate", new Action(this.OnStartCharacterRotate));
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Character, "OnRPGMovementTypeStopRotate", new Action(this.OnStopCharacterRotate));
    }
    else
    {
      if ((UnityEngine.Object) this.m_Handler != (UnityEngine.Object) null)
      {
        if (this.m_FreeMovement)
          this.m_Handler.UnregisterAbilityInputEvent(this.m_StopFreeMovementInputEvent);
        else
          this.m_Handler.UnregisterAbilityInputEvent(this.m_StartFreeMovementInputEvent);
        GenericObjectPool.Return<ActiveInputEvent>(this.m_StartFreeMovementInputEvent);
        GenericObjectPool.Return<ActiveInputEvent>(this.m_StopFreeMovementInputEvent);
      }
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnRPGViewTypeStartFreeMovement", new Action(this.OnStartFreeMovement));
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnRPGViewTypeStopFreeMovement", new Action(this.OnStopFreeMovement));
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Character, "OnRPGMovementTypeStartRotate", new Action(this.OnStartCharacterRotate));
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Character, "OnRPGMovementTypeStopRotate", new Action(this.OnStopCharacterRotate));
    }
  }

  public override Quaternion Rotate(
    float horizontalMovement,
    float verticalMovement,
    bool immediatePosition)
  {
    if (this.m_RotateWithCharacter)
    {
      this.m_CharacterRotation = this.m_CharacterTransform.rotation;
      horizontalMovement = 0.0f;
    }
    if (this.m_CharacterRotate)
    {
      this.m_Yaw += horizontalMovement * this.m_CharacterLocomotion.TimeScale * Time.timeScale;
    }
    else
    {
      if (this.m_FreeMovement)
        this.m_YawOffset += horizontalMovement * this.m_CharacterLocomotion.TimeScale * Time.timeScale;
      else if (this.m_CharacterLocomotion.Moving)
        this.m_YawOffset = Mathf.SmoothDamp(this.m_YawOffset, 0.0f, ref this.m_YawSnapVelocity, this.m_YawSnapDamping * this.m_CharacterLocomotion.TimeScale * Time.timeScale * TimeUtility.FramerateDeltaTime);
      this.m_Yaw = MathUtility.InverseTransformQuaternion(this.m_CharacterRotation, this.m_CharacterTransform.rotation).eulerAngles.y + this.m_YawOffset;
    }
    if (!this.m_FreeMovement && !this.m_CharacterRotate)
      verticalMovement = 0.0f;
    return base.Rotate(horizontalMovement, verticalMovement, immediatePosition);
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
    return !characterLookDirection ? base.LookDirection(lookPosition, characterLookDirection, layerMask, useRecoil) : this.m_CharacterTransform.forward;
  }

  private void OnStartFreeMovement()
  {
    if (!this.m_AllowFreeMovement)
      return;
    this.m_FreeMovement = true;
    if (!((UnityEngine.Object) this.m_Handler != (UnityEngine.Object) null) || !this.m_AllowFreeMovement)
      return;
    this.m_Handler.UnregisterAbilityInputEvent(this.m_StartFreeMovementInputEvent);
    this.m_Handler.RegisterInputEvent(this.m_StopFreeMovementInputEvent);
  }

  private void OnStopFreeMovement()
  {
    this.m_FreeMovement = false;
    if (!((UnityEngine.Object) this.m_Handler != (UnityEngine.Object) null))
      return;
    this.m_Handler.UnregisterAbilityInputEvent(this.m_StopFreeMovementInputEvent);
    this.m_Handler.RegisterInputEvent(this.m_StartFreeMovementInputEvent);
  }

  private void OnStartCharacterRotate()
  {
    this.m_CharacterRotate = true;
    this.m_YawOffset = 0.0f;
  }

  private void OnStopCharacterRotate() => this.m_CharacterRotate = false;

  private void OnAbilityActive(Ability ability, bool active)
  {
    if (!(ability is MoveTowards))
      return;
    this.m_RotateWithCharacter = active;
    if (!this.m_RotateWithCharacter)
      return;
    this.m_Yaw = 0.0f;
  }
}
