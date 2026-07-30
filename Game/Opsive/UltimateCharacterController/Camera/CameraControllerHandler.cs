// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Camera.CameraControllerHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Camera;

public class CameraControllerHandler : MonoBehaviour
{
  private GameObject m_GameObject;
  private CameraController m_CameraController;
  private GameObject m_Character;
  private PlayerInput m_PlayerInput;
  private bool m_AllowGameplayInput;
  private List<ActiveInputEvent> m_ActiveInputList;
  private bool IsZoom;
  private float DoubleTouchCurrDis;
  private float DoubleTouchLastDis;

  protected virtual void Awake()
  {
    this.m_GameObject = this.gameObject;
    this.m_CameraController = this.GetComponent<CameraController>();
    Opsive.Shared.Events.EventHandler.RegisterEvent<GameObject>((object) this.gameObject, "OnCameraAttachCharacter", new Action<GameObject>(this.OnAttachCharacter));
    this.enabled = false;
  }

  private void OnAttachCharacter(GameObject character)
  {
    this.enabled = (UnityEngine.Object) character != (UnityEngine.Object) null;
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>((object) this.m_Character, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Character, "OnRespawn", new Action(this.OnRespawn));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_Character, "OnEnableGameplayInput", new Action<bool>(this.OnEnableGameplayInput));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_Character, "OnCharacterActivate", new Action<bool>(this.OnActivate));
    }
    this.m_Character = character;
    if (!((UnityEngine.Object) character != (UnityEngine.Object) null))
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3, Vector3, GameObject>((object) character, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) character, "OnRespawn", new Action(this.OnRespawn));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) character, "OnEnableGameplayInput", new Action<bool>(this.OnEnableGameplayInput));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) character, "OnCharacterActivate", new Action<bool>(this.OnActivate));
    this.m_AllowGameplayInput = true;
    this.m_PlayerInput = character.GetComponent<PlayerInput>();
    this.enabled = character.activeInHierarchy;
  }

  private void OnDisable()
  {
    if (this.m_CameraController.KinematicObjectIndex == -1)
      return;
    KinematicObjectManager.SetCameraLookVector(this.m_CameraController.KinematicObjectIndex, Vector2.zero);
  }

  private void Update()
  {
    if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InFullyBattle && (FightDataManager.HappenedState & GameState.CutPlayEnd) == GameState.Null || this.m_ActiveInputList == null)
      return;
    for (int index = 0; index < this.m_ActiveInputList.Count; ++index)
    {
      if (this.m_ActiveInputList[index].HasButtonEvent(this.m_PlayerInput))
        this.ExecuteInputEvent(this.m_ActiveInputList[index].EventName);
      else if (this.m_ActiveInputList[index].HasAxisEvent(this.m_PlayerInput))
        this.ExecuteInputEvent(this.m_ActiveInputList[index].EventName, this.m_ActiveInputList[index].GetAxisValue(this.m_PlayerInput));
    }
  }

  private void DoubleTouchZoom()
  {
    if (UnityEngine.Input.touchCount <= 1 || UnityEngine.Input.GetTouch(0).phase != TouchPhase.Moved && UnityEngine.Input.GetTouch(1).phase != TouchPhase.Moved)
      return;
    this.DoubleTouchCurrDis = Vector2.Distance(UnityEngine.Input.GetTouch(0).position, UnityEngine.Input.GetTouch(1).position);
    if (!this.IsZoom)
    {
      this.DoubleTouchLastDis = this.DoubleTouchCurrDis;
      this.IsZoom = true;
    }
    float num = this.DoubleTouchCurrDis - this.DoubleTouchLastDis;
    if (this.m_CameraController.ActiveViewType is ThirdPerson activeViewType && (double) Mathf.Abs(num) > 0.0099999997764825821)
      activeViewType.OnStepZoom(num);
    this.DoubleTouchLastDis = this.DoubleTouchCurrDis;
  }

  private void FixedUpdate()
  {
    if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InFullyBattle && (FightDataManager.HappenedState & GameState.CutPlayEnd) == GameState.Null)
      return;
    KinematicObjectManager.SetCameraLookVector(this.m_CameraController.KinematicObjectIndex, this.m_PlayerInput.GetLookVector(true));
  }

  public virtual void RegisterInputEvent(ActiveInputEvent inputEvent)
  {
    if (this.m_ActiveInputList == null)
      this.m_ActiveInputList = new List<ActiveInputEvent>();
    this.m_ActiveInputList.Add(inputEvent);
  }

  public void UnregisterAbilityInputEvent(ActiveInputEvent inputEvent)
  {
    this.m_ActiveInputList.Remove(inputEvent);
  }

  protected virtual void ExecuteInputEvent(string eventName)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_GameObject, eventName);
  }

  protected virtual void ExecuteInputEvent(string eventName, float axisValue)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<float>((object) this.m_GameObject, eventName, axisValue);
  }

  private void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
  {
    this.m_CameraController.TryZoom(false);
    this.enabled = false;
  }

  private void OnRespawn() => this.enabled = true;

  private void OnEnableGameplayInput(bool enable)
  {
    this.m_AllowGameplayInput = enable;
    this.enabled = this.m_AllowGameplayInput && (UnityEngine.Object) this.m_Character != (UnityEngine.Object) null && this.m_Character.activeInHierarchy;
    if (this.enabled)
      return;
    KinematicObjectManager.SetCameraLookVector(this.m_CameraController.KinematicObjectIndex, Vector2.zero);
  }

  private void OnActivate(bool activate)
  {
    this.enabled = ((!this.m_AllowGameplayInput ? 0 : ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null ? 1 : 0)) & (activate ? 1 : 0)) != 0;
  }

  private void OnDestroy()
  {
    this.OnAttachCharacter((GameObject) null);
    Opsive.Shared.Events.EventHandler.UnregisterEvent<GameObject>((object) this.gameObject, "OnCameraAttachCharacter", new Action<GameObject>(this.OnAttachCharacter));
  }
}
