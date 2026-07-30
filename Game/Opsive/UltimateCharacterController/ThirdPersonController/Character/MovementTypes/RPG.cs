// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes.RPG
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.MovementTypes;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes;

public class RPG : MovementType
{
  [Tooltip("The name of the rotate input mapping.")]
  [SerializeField]
  protected string m_RotateInputName = "Fire3";
  [Tooltip("The name of the turn input mapping.")]
  [SerializeField]
  protected string m_TurnInputName = "Horizontal";
  [Tooltip("The amount to multiply the turn value by.")]
  [SerializeField]
  protected float m_TurnMultiplier = 1.5f;
  [Tooltip("The name of the auto move input mapping.")]
  [SerializeField]
  protected string m_AutoMoveInputName = "Action";
  private UltimateCharacterLocomotionHandler m_Handler;
  private ActiveInputEvent m_StartRotateInputEvent;
  private ActiveInputEvent m_StopRotateInputEvent;
  private ActiveInputEvent m_TurnInputEvent;
  private ActiveInputEvent m_AutoMoveInputEvent;
  private bool m_Rotate;
  private float m_TurnValue;
  private bool m_AutoMove;
  private bool m_MovementTypeActive;

  public string RotateInputName
  {
    get => this.m_RotateInputName;
    set => this.m_RotateInputName = value;
  }

  public string TurnInputName
  {
    get => this.m_TurnInputName;
    set => this.m_TurnInputName = value;
  }

  public float TurnMultiplier
  {
    get => this.m_TurnValue;
    set => this.m_TurnValue = value;
  }

  public string AutoMoveInputName
  {
    get => this.m_AutoMoveInputName;
    set => this.m_AutoMoveInputName = value;
  }

  public override bool FirstPersonPerspective => false;

  public override void Awake()
  {
    base.Awake();
    this.m_Handler = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotionHandler>(this.m_GameObject);
    if ((UnityEngine.Object) this.m_Handler != (UnityEngine.Object) null)
    {
      this.m_StartRotateInputEvent = GenericObjectPool.Get<ActiveInputEvent>();
      this.m_StartRotateInputEvent.Initialize(ActiveInputEvent.Type.ButtonDown, this.m_RotateInputName, "OnRPGMovementTypeStartRotate");
      this.m_StopRotateInputEvent = GenericObjectPool.Get<ActiveInputEvent>();
      this.m_StopRotateInputEvent.Initialize(ActiveInputEvent.Type.ButtonUp, this.m_RotateInputName, "OnRPGMovementTypeStopRotate");
      this.m_TurnInputEvent = GenericObjectPool.Get<ActiveInputEvent>();
      this.m_TurnInputEvent.Initialize(ActiveInputEvent.Type.Axis, this.m_TurnInputName, "OnRPGMovementTypeTurn");
      this.m_AutoMoveInputEvent = GenericObjectPool.Get<ActiveInputEvent>();
      this.m_AutoMoveInputEvent.Initialize(ActiveInputEvent.Type.ButtonDown, this.m_AutoMoveInputName, "OnRPGMovementTypeAutoMove");
      this.m_Handler.RegisterInputEvent(this.m_StartRotateInputEvent);
      this.m_Handler.RegisterInputEvent(this.m_TurnInputEvent);
      this.m_Handler.RegisterInputEvent(this.m_AutoMoveInputEvent);
    }
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnRPGMovementTypeStartRotate", new Action(this.OnStartRotate));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnRPGMovementTypeStopRotate", new Action(this.OnStopRotate));
    Opsive.Shared.Events.EventHandler.RegisterEvent<float>((object) this.m_GameObject, "OnRPGMovementTypeTurn", new Action<float>(this.OnTurn));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnRPGMovementTypeAutoMove", new Action(this.OnToggleAutoMove));
  }

  public override void ChangeMovementType(bool activate) => this.m_MovementTypeActive = activate;

  private void OnStartRotate()
  {
    this.m_Rotate = true;
    if (!((UnityEngine.Object) this.m_Handler != (UnityEngine.Object) null))
      return;
    this.m_Handler.UnregisterInputEvent(this.m_StartRotateInputEvent);
    this.m_Handler.RegisterInputEvent(this.m_StopRotateInputEvent);
  }

  private void OnStopRotate()
  {
    this.m_Rotate = false;
    if (!((UnityEngine.Object) this.m_Handler != (UnityEngine.Object) null))
      return;
    this.m_Handler.UnregisterInputEvent(this.m_StopRotateInputEvent);
    this.m_Handler.RegisterInputEvent(this.m_StartRotateInputEvent);
  }

  private void OnTurn(float turnValue) => this.m_TurnValue = turnValue * this.m_TurnMultiplier;

  private void OnToggleAutoMove()
  {
    if (!this.m_MovementTypeActive)
      return;
    this.m_AutoMove = !this.m_AutoMove;
  }

  public override float GetDeltaYawRotation(
    float characterHorizontalMovement,
    float characterForwardMovement,
    float cameraHorizontalMovement,
    float cameraVerticalMovement)
  {
    float turnValue = this.m_TurnValue;
    if (this.m_Rotate)
      turnValue += MathUtility.InverseTransformQuaternion(this.m_Transform.rotation, this.m_LookSource.Transform.rotation).eulerAngles.y;
    return MathUtility.ClampInnerAngle(MathUtility.InverseTransformQuaternion(this.m_Transform.rotation, Quaternion.AngleAxis(turnValue, this.m_CharacterLocomotion.Up) * this.m_Transform.rotation).eulerAngles.y);
  }

  public override Vector2 GetInputVector(Vector2 inputVector, AnimatorMonitor monitor)
  {
    if (this.m_AutoMove)
    {
      inputVector.y = 1f;
      this.m_CharacterLocomotion.RawInputVector = this.m_CharacterLocomotion.RawInputVector with
      {
        y = 1f
      };
    }
    return inputVector;
  }

  public override bool UseIndependentLook(bool characterLookDirection) => true;

  public override void OnDestroy()
  {
    base.OnDestroy();
    if ((UnityEngine.Object) this.m_Handler != (UnityEngine.Object) null)
    {
      if (this.m_Rotate)
        this.m_Handler.UnregisterInputEvent(this.m_StopRotateInputEvent);
      else
        this.m_Handler.UnregisterInputEvent(this.m_StartRotateInputEvent);
      this.m_Handler.UnregisterInputEvent(this.m_TurnInputEvent);
      this.m_Handler.UnregisterInputEvent(this.m_AutoMoveInputEvent);
      GenericObjectPool.Return<ActiveInputEvent>(this.m_StartRotateInputEvent);
      GenericObjectPool.Return<ActiveInputEvent>(this.m_StopRotateInputEvent);
      GenericObjectPool.Return<ActiveInputEvent>(this.m_TurnInputEvent);
      GenericObjectPool.Return<ActiveInputEvent>(this.m_AutoMoveInputEvent);
    }
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnRPGMovementTypeStartRotate", new Action(this.OnStartRotate));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnRPGMovementTypeStopRotate", new Action(this.OnStopRotate));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<float>((object) this.m_GameObject, "OnRPGMovementTypeTurn", new Action<float>(this.OnTurn));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnRPGMovementTypeAutoMove", new Action(this.OnToggleAutoMove));
  }
}
