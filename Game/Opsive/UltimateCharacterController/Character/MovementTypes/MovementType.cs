// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.MovementTypes.MovementType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.StateSystem;
using System;
using UnityEngine;
using UnityEngine.Scripting;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.MovementTypes;

[Preserve]
public abstract class MovementType : StateObject
{
  protected GameObject m_GameObject;
  protected Transform m_Transform;
  protected UltimateCharacterLocomotion m_CharacterLocomotion;
  protected ILookSource m_LookSource;
  private bool m_ForceIndependentLook;

  public abstract bool FirstPersonPerspective { get; }

  public virtual void Initialize(UltimateCharacterLocomotion characterLocomotion)
  {
    this.m_CharacterLocomotion = characterLocomotion;
    this.m_GameObject = characterLocomotion.gameObject;
    this.m_Transform = characterLocomotion.transform;
    this.m_LookSource = this.m_CharacterLocomotion.LookSource;
    this.Initialize(this.m_GameObject);
  }

  public virtual void Awake()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnCharacterForceIndependentLook", new Action<bool>(this.OnForceIndependentLook));
  }

  protected virtual void OnAttachLookSource(ILookSource lookSource)
  {
    this.m_LookSource = lookSource;
  }

  public virtual void ChangeMovementType(bool activate)
  {
  }

  public abstract float GetDeltaYawRotation(
    float characterHorizontalMovement,
    float characterForwardMovement,
    float cameraHorizontalMovement,
    float cameraVerticalMovement);

  public abstract Vector2 GetInputVector(Vector2 inputVector, AnimatorMonitor animatorMonitor);

  public virtual bool UseIndependentLook(bool characterLookDirection)
  {
    return this.m_ForceIndependentLook;
  }

  private void OnForceIndependentLook(bool forceIndependentLook)
  {
    this.m_ForceIndependentLook = forceIndependentLook;
  }

  public virtual void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnCharacterForceIndependentLook", new Action<bool>(this.OnForceIndependentLook));
  }
}
