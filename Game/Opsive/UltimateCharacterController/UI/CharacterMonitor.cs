// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.UI.CharacterMonitor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Camera;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.UI;

public abstract class CharacterMonitor : StateBehavior
{
  [Tooltip("The character that uses the UI represents. Can be null.")]
  [SerializeField]
  protected GameObject m_Character;
  [Tooltip("Is the UI visible?")]
  [SerializeField]
  protected bool m_Visible = true;
  protected bool m_ShowUI = true;
  protected GameObject m_CameraGameObject;

  public GameObject Character
  {
    get => this.m_Character;
    set => this.OnAttachCharacter(value);
  }

  public bool Visible
  {
    get => this.m_Visible;
    set
    {
      this.m_Visible = value;
      this.ShowUI(this.m_ShowUI);
    }
  }

  protected override void Awake()
  {
    base.Awake();
    UnityEngine.Camera camera = UnityEngineUtility.FindCamera(this.m_Character);
    if ((UnityEngine.Object) camera != (UnityEngine.Object) null)
    {
      this.m_CameraGameObject = camera.gameObject;
      if ((UnityEngine.Object) this.m_Character == (UnityEngine.Object) null)
        this.m_Character = this.m_CameraGameObject.GetCachedComponent<Opsive.UltimateCharacterController.Camera.CameraController>().Character;
      Opsive.Shared.Events.EventHandler.RegisterEvent<GameObject>((object) this.m_CameraGameObject, "OnCameraAttachCharacter", new Action<GameObject>(this.OnAttachCharacter));
    }
    this.enabled = false;
    if (!((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null))
      return;
    GameObject character = this.m_Character;
    this.m_Character = (GameObject) null;
    this.OnAttachCharacter(character);
  }

  protected virtual void OnAttachCharacter(GameObject character)
  {
    if ((UnityEngine.Object) this.m_Character == (UnityEngine.Object) character)
      return;
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
    {
      StateManager.LinkGameObjects(this.m_Character, this.gameObject, false);
      Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_Character, "OnShowUI", new Action<bool>(this.ShowUI));
    }
    this.m_Character = character;
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
    {
      StateManager.LinkGameObjects(this.m_Character, this.gameObject, true);
      Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_Character, "OnShowUI", new Action<bool>(this.ShowUI));
    }
    this.enabled = (UnityEngine.Object) this.m_Character != (UnityEngine.Object) null;
  }

  public void Start()
  {
    if (this.CanShowUI())
      return;
    this.gameObject.SetActive(false);
  }

  private void ShowUI(bool show)
  {
    this.m_ShowUI = show;
    this.gameObject.SetActive(this.CanShowUI());
  }

  protected virtual bool CanShowUI() => this.m_ShowUI && this.m_Visible;

  protected virtual void OnDestroy()
  {
    if ((UnityEngine.Object) this.m_CameraGameObject != (UnityEngine.Object) null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<GameObject>((object) this.m_CameraGameObject, "OnCameraAttachCharacter", new Action<GameObject>(this.OnAttachCharacter));
    this.OnAttachCharacter((GameObject) null);
  }
}
