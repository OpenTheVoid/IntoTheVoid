// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Camera.AimAssistHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.StateSystem;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Camera;

[RequireComponent(typeof (AimAssist))]
public class AimAssistHandler : StateBehavior
{
  [Tooltip("Can the targets be switched?")]
  [SerializeField]
  protected bool m_CanSwitchTargets;
  [Tooltip("The name of the button mapping for switching targets.")]
  [SerializeField]
  protected string m_SwitchTargetInputName = "Horizontal";
  [Tooltip("The minimum magnitude required to switch targets.")]
  [SerializeField]
  protected float m_SwitchTargetMagnitude = 0.8f;
  private PlayerInput m_PlayerInput;

  public bool CanSwitchTargets
  {
    get => this.m_CanSwitchTargets;
    set
    {
      this.m_CanSwitchTargets = value;
      if (!Application.isPlaying)
        return;
      this.enabled = (UnityEngine.Object) this.m_PlayerInput != (UnityEngine.Object) null && this.m_CanSwitchTargets;
    }
  }

  public string SwitchTargetInputName
  {
    get => this.m_SwitchTargetInputName;
    set => this.m_SwitchTargetInputName = value;
  }

  public float SwitchTargetMagnitude
  {
    get => this.m_SwitchTargetMagnitude;
    set => this.m_SwitchTargetMagnitude = value;
  }

  protected override void Awake()
  {
    base.Awake();
    Opsive.Shared.Events.EventHandler.RegisterEvent<GameObject>((object) this.gameObject, "OnCameraAttachCharacter", new Action<GameObject>(this.OnAttachCharacter));
    this.enabled = false;
  }

  protected virtual void OnAttachCharacter(GameObject character)
  {
    this.m_PlayerInput = (UnityEngine.Object) character != (UnityEngine.Object) null ? GameObjectExtensions.GetCachedComponent<PlayerInput>(character) : (PlayerInput) null;
    this.enabled = (UnityEngine.Object) this.m_PlayerInput != (UnityEngine.Object) null && this.m_CanSwitchTargets;
  }

  private void Update()
  {
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<GameObject>((object) this.gameObject, "OnCameraAttachCharacter", new Action<GameObject>(this.OnAttachCharacter));
  }
}
